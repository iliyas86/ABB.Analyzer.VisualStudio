using ABB.Analyze.VisualStudio.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SkillRegistryMcpServer;

internal sealed class ServerOptions
{
    public List<string> Remotes { get; } = new();
    public string CacheRoot { get; private set; } = GitSkillSourceService.DefaultCacheRoot;

    public static ServerOptions Parse(string[] args)
    {
        var options = new ServerOptions();
        for (int i = 0; i < args.Length; i++)
        {
            if (string.Equals(args[i], "--remote", StringComparison.Ordinal) && i + 1 < args.Length)
            {
                options.Remotes.Add(args[++i]);
            }
            else if (string.Equals(args[i], "--cache", StringComparison.Ordinal) && i + 1 < args.Length)
            {
                options.CacheRoot = args[++i];
            }
        }

        return options;
    }
}

internal static class Program
{
    // MCP stdio transport: one JSON-RPC message per line. Never write logs to stdout.
    private static int Main(string[] args)
    {
        var utf8 = new UTF8Encoding(false);
        var server = new SkillRegistryServer(ServerOptions.Parse(args));

        using var input = new StreamReader(Console.OpenStandardInput(), utf8);
        using var output = new StreamWriter(Console.OpenStandardOutput(), utf8)
        {
            AutoFlush = true,
            NewLine = "\n"
        };

        string? line;
        while ((line = input.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var response = server.HandleMessage(line);
            if (response != null)
            {
                output.WriteLine(response.ToString(Formatting.None));
            }
        }

        return 0;
    }
}
