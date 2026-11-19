using ABB.Analyze.VisualStudio.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace ABB.Analyze.VisualStudio.Services;

/// <summary>
/// Reads and installs skills through the bundled SkillRegistryMcpServer
/// (search_skills, get_skill, install_skill tools over MCP stdio).
/// </summary>
internal sealed class McpSkillRegistryService : IDisposable
{
    public static readonly TimeSpan CallTimeout = TimeSpan.FromMinutes(3); // first call clones the registry

    private readonly string _serverPath;
    private readonly SemaphoreSlim _startLock = new(1, 1);
    private McpStdioClient? _client;
    private string _clientKey = string.Empty;
    private string _registryUrl = string.Empty;

    public McpSkillRegistryService(string? serverPath = null)
    {
        _serverPath = serverPath ?? GetBundledServerPath();
    }

    public static string GetBundledServerPath()
    {
        string extensionFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
        return Path.Combine(extensionFolder, "SkillRegistryMcpServer", "SkillRegistryMcpServer.exe");
    }

    public async Task<List<SkillInfo>> ListSkillsAsync(string registryUrl, CancellationToken cancellationToken)
    {
        _registryUrl = registryUrl.Trim();

        McpStdioClient client = await GetClientAsync(cancellationToken).ConfigureAwait(false);
        string json = await client
            .CallToolAsync("search_skills", new JObject { ["refresh"] = true }, CallTimeout, cancellationToken)
            .ConfigureAwait(false);

        return ParseSkills(json);
    }

    public async Task<string> InstallSkillAsync(
        SkillInfo skill,
        string solutionDir,
        CancellationToken cancellationToken)
    {
        McpStdioClient client = await GetClientAsync(cancellationToken).ConfigureAwait(false);

        return await client.CallToolAsync(
            "install_skill",
            new JObject
            {
                ["skill"] = skill.RegistryId,
                ["target_dir"] = solutionDir,
                ["overwrite"] = true
            },
            CallTimeout,
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<string> GetSkillBodyAsync(SkillInfo skill, CancellationToken cancellationToken)
    {
        McpStdioClient client = await GetClientAsync(cancellationToken).ConfigureAwait(false);

        return await client.CallToolAsync(
            "get_skill",
            new JObject { ["skill"] = skill.RegistryId },
            CallTimeout,
            cancellationToken).ConfigureAwait(false);
    }

    public void Dispose()
    {
        _client?.Dispose();
        _client = null;
        _clientKey = string.Empty;
    }

    internal static List<SkillInfo> ParseSkills(string json)
    {
        JObject root = JObject.Parse(json);
        var skills = new List<SkillInfo>();

        foreach (JObject item in (root["skills"] as JArray ?? new JArray()).OfType<JObject>())
        {
            List<string> categories = StringList(item["categories"]);
            if (categories.Count == 0)
            {
                categories.Add("General");
            }

            skills.Add(new SkillInfo
            {
                Id = (string?)item["id"] ?? string.Empty,
                Name = (string?)item["name"] ?? string.Empty,
                RegistryId = (string?)item["registryId"] ?? string.Empty,
                Description = (string?)item["description"] ?? string.Empty,
                Version = (string?)item["version"] ?? string.Empty,
                Author = (string?)item["author"] ?? string.Empty,
                License = (string?)item["license"] ?? string.Empty,
                Trigger = (string?)item["trigger"] ?? string.Empty,
                Categories = categories,
                Tags = StringList(item["tags"]),
                Source = "mcp",
                Resources = (item["resources"] as JArray ?? new JArray())
                    .OfType<JObject>()
                    .Select(r => new SkillResourceInfo
                    {
                        Name = (string?)r["name"] ?? string.Empty,
                        RelativePath = (string?)r["relativePath"] ?? string.Empty,
                        Type = (string?)r["type"] ?? "reference"
                    })
                    .ToList()
            });
        }

        if (skills.Count == 0 && root["warnings"] is JArray warnings && warnings.Count > 0)
        {
            throw new InvalidOperationException(
                string.Join(Environment.NewLine, warnings.Select(w => (string?)w)));
        }

        return skills.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static List<string> StringList(JToken? token) =>
        (token as JArray ?? new JArray())
            .Select(t => (string?)t ?? string.Empty)
            .Where(t => t.Length > 0)
            .ToList();

    private async Task<McpStdioClient> GetClientAsync(CancellationToken cancellationToken)
    {
        if (_registryUrl.Length == 0)
        {
            throw new InvalidOperationException("Load the registry before using it.");
        }

        await _startLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_client != null && _client.IsAlive && string.Equals(_registryUrl, _clientKey, StringComparison.Ordinal))
            {
                return _client;
            }

            _client?.Dispose();
            _client = null;

            if (!File.Exists(_serverPath))
            {
                throw new FileNotFoundException("The bundled skill registry MCP server was not found: " + _serverPath);
            }

            string arguments = $"--remote \"{_registryUrl.TrimEnd('\\')}\"";
            _client = await McpStdioClient
                .StartAsync(_serverPath, arguments, TimeSpan.FromSeconds(30), cancellationToken)
                .ConfigureAwait(false);
            _clientKey = _registryUrl;
            return _client;
        }
        finally
        {
            _startLock.Release();
        }
    }
}
