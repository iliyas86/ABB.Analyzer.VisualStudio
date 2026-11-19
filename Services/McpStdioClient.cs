using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ABB.Analyze.VisualStudio.Services;

/// <summary>
/// Minimal MCP client over stdio (newline-delimited JSON-RPC) that launches a server
/// process and calls its tools. No Visual Studio SDK dependencies.
/// </summary>
internal sealed class McpStdioClient : IDisposable
{
    private const string ProtocolVersion = "2025-06-18";
    private const int MaxStderrChars = 8192;

    private readonly Process _process;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly StringBuilder _stderr = new();
    private StreamWriter _stdin = StreamWriter.Null;
    private int _nextId;
    private bool _disposed;

    private McpStdioClient(Process process)
    {
        _process = process;
    }

    public bool IsAlive
    {
        get
        {
            if (_disposed)
            {
                return false;
            }

            try
            {
                return !_process.HasExited;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }
    }

    public static async Task<McpStdioClient> StartAsync(
        string command,
        string arguments,
        TimeSpan startupTimeout,
        CancellationToken cancellationToken)
    {
        var utf8 = new UTF8Encoding(false);
        var info = new ProcessStartInfo(command, arguments)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = utf8,
            StandardErrorEncoding = utf8
        };

        info.EnvironmentVariables["PYTHONIOENCODING"] = "utf-8";
        info.EnvironmentVariables["PYTHONUTF8"] = "1";
        info.EnvironmentVariables["GIT_TERMINAL_PROMPT"] = "0";

        Process process;
        try
        {
            process = Process.Start(info)
                ?? throw new InvalidOperationException("The MCP server process did not start.");
        }
        catch (Win32Exception ex)
        {
            throw new InvalidOperationException(
                $"Could not start MCP server '{command}': {ex.Message}", ex);
        }

        var client = new McpStdioClient(process);
        client._stdin = new StreamWriter(process.StandardInput.BaseStream, utf8)
        {
            NewLine = "\n",
            AutoFlush = true
        };
        process.ErrorDataReceived += client.OnErrorData;
        process.BeginErrorReadLine();

        try
        {
            var initializeParams = new JObject
            {
                ["protocolVersion"] = ProtocolVersion,
                ["capabilities"] = new JObject(),
                ["clientInfo"] = new JObject
                {
                    ["name"] = "abb-analyze-visualstudio",
                    ["version"] = "1.0"
                }
            };

            await client.RequestAsync("initialize", initializeParams, startupTimeout, cancellationToken)
                .ConfigureAwait(false);

            await client.SendAsync(new JObject
            {
                ["jsonrpc"] = "2.0",
                ["method"] = "notifications/initialized"
            }).ConfigureAwait(false);
        }
        catch
        {
            client.Dispose();
            throw;
        }

        return client;
    }

    public async Task<string> CallToolAsync(
        string toolName,
        JObject arguments,
        TimeSpan timeout,
        CancellationToken cancellationToken)
    {
        var parameters = new JObject
        {
            ["name"] = toolName,
            ["arguments"] = arguments
        };

        JObject result = await RequestAsync("tools/call", parameters, timeout, cancellationToken)
            .ConfigureAwait(false);

        string text = string.Join(
            "\n",
            (result["content"] as JArray ?? new JArray())
                .OfType<JObject>()
                .Where(c => string.Equals((string?)c["type"], "text", StringComparison.Ordinal))
                .Select(c => (string?)c["text"] ?? string.Empty));

        if ((bool?)result["isError"] == true)
        {
            throw new InvalidOperationException(
                text.Length > 0 ? text : $"MCP tool '{toolName}' failed.");
        }

        return text;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        try
        {
            _stdin.Close();
            if (!_process.WaitForExit(1500))
            {
                KillProcessTree();
            }
        }
        catch
        {
            // Process already gone.
        }

        try
        {
            _process.Dispose();
        }
        catch
        {
        }
    }

    private async Task<JObject> RequestAsync(
        string method,
        JObject parameters,
        TimeSpan timeout,
        CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            int id = Interlocked.Increment(ref _nextId);
            await SendAsync(new JObject
            {
                ["jsonrpc"] = "2.0",
                ["id"] = id,
                ["method"] = method,
                ["params"] = parameters
            }).ConfigureAwait(false);

            using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutSource.CancelAfter(timeout);

            while (true)
            {
                Task<string?> read = _process.StandardOutput.ReadLineAsync();
                Task expired = Task.Delay(Timeout.Infinite, timeoutSource.Token);

                if (await Task.WhenAny(read, expired).ConfigureAwait(false) != read)
                {
                    KillProcessTree();
                    cancellationToken.ThrowIfCancellationRequested();
                    throw new TimeoutException($"MCP request '{method}' timed out after {timeout.TotalSeconds:0} seconds.");
                }

                string? line = await read.ConfigureAwait(false);
                if (line == null)
                {
                    throw new InvalidOperationException(
                        "The MCP server exited unexpectedly." + StderrSuffix());
                }

                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                JObject message;
                try
                {
                    message = JObject.Parse(line);
                }
                catch (JsonReaderException)
                {
                    continue; // Non-protocol output.
                }

                if (message["method"] != null ||
                    message["id"] == null ||
                    message["id"]!.Type != JTokenType.Integer ||
                    (int)message["id"]! != id)
                {
                    continue; // Notification, server request or unrelated response.
                }

                if (message["error"] is JObject error)
                {
                    throw new InvalidOperationException(
                        (string?)error["message"] ?? "The MCP server returned an error.");
                }

                return message["result"] as JObject ?? new JObject();
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task SendAsync(JObject message)
    {
        await _stdin.WriteLineAsync(message.ToString(Formatting.None)).ConfigureAwait(false);
        await _stdin.FlushAsync().ConfigureAwait(false);
    }

    private void OnErrorData(object sender, DataReceivedEventArgs e)
    {
        if (e.Data == null)
        {
            return;
        }

        lock (_stderr)
        {
            if (_stderr.Length < MaxStderrChars)
            {
                _stderr.AppendLine(e.Data);
            }
        }
    }

    private string StderrSuffix()
    {
        lock (_stderr)
        {
            string text = _stderr.ToString().Trim();
            return text.Length == 0 ? string.Empty : Environment.NewLine + text;
        }
    }

    private void KillProcessTree()
    {
        // The venv launcher stub spawns python.exe, so kill the whole tree.
        try
        {
            using Process killer = Process.Start(new ProcessStartInfo(
                "taskkill.exe",
                $"/PID {_process.Id} /T /F")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            });

            killer?.WaitForExit(3000);
        }
        catch
        {
            try
            {
                _process.Kill();
            }
            catch
            {
            }
        }
    }
}
