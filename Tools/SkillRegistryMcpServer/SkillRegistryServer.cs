using ABB.Analyze.VisualStudio.Models;
using ABB.Analyze.VisualStudio.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SkillRegistryMcpServer;

/// <summary>
/// MCP tool surface: reads skills from Git registries and installs them into a solution folder.
/// </summary>
internal sealed class SkillRegistryServer
{
    private const string DefaultProtocolVersion = "2025-06-18";

    private readonly ServerOptions _options;
    private readonly SkillRegistryService _registry = new(Array.Empty<string>());
    private readonly List<string> _warnings = new();
    private List<SkillInfo>? _skills;

    public SkillRegistryServer(ServerOptions options)
    {
        _options = options;
    }

    /// <summary>Handles one JSON-RPC line; returns the response, or null for notifications.</summary>
    public JObject? HandleMessage(string line)
    {
        JObject message;
        try
        {
            message = JObject.Parse(line);
        }
        catch (JsonReaderException)
        {
            return Error(null, -32700, "Parse error");
        }

        string? method = (string?)message["method"];
        JToken? id = message["id"];
        if (method == null || id == null || id.Type == JTokenType.Null)
        {
            return null;
        }

        try
        {
            switch (method)
            {
                case "initialize":
                    return Result(id, Initialize(message["params"] as JObject));
                case "ping":
                    return Result(id, new JObject());
                case "tools/list":
                    return Result(id, ListTools());
                case "tools/call":
                    return Result(id, CallTool(message["params"] as JObject));
                default:
                    return Error(id, -32601, "Method not found: " + method);
            }
        }
        catch (Exception ex)
        {
            return Error(id, -32603, ex.Message);
        }
    }

    private static JObject Initialize(JObject? parameters)
    {
        return new JObject
        {
            ["protocolVersion"] = (string?)parameters?["protocolVersion"] ?? DefaultProtocolVersion,
            ["capabilities"] = new JObject { ["tools"] = new JObject() },
            ["serverInfo"] = new JObject { ["name"] = "abb-skill-registry", ["version"] = "1.0" },
            ["instructions"] =
                "Reads SKILL.md skills from Git registries. Use search_skills to list skills, " +
                "get_skill to read one, and install_skill to copy one into a solution."
        };
    }

    private static JObject ListTools()
    {
        return new JObject
        {
            ["tools"] = new JArray
            {
                Tool(
                    "search_skills",
                    "Search skills in the configured Git registries. Use an empty query to list all.",
                    new JObject
                    {
                        ["query"] = Prop("string", "Words to match in name, description, tags or categories."),
                        ["category"] = Prop("string", "Only return skills in this category."),
                        ["refresh"] = Prop("boolean", "Pull the latest registry content first.")
                    }),
                Tool(
                    "get_skill",
                    "Return the SKILL.md body for one skill.",
                    new JObject { ["skill"] = Prop("string", "Skill registryId (repo/skill-id).") },
                    "skill"),
                Tool(
                    "install_skill",
                    "Copy a skill into <target_dir>\\.github\\skills\\<skill-id>.",
                    new JObject
                    {
                        ["skill"] = Prop("string", "Skill registryId (repo/skill-id)."),
                        ["target_dir"] = Prop("string", "Absolute path of the solution folder to install into."),
                        ["overwrite"] = Prop("boolean", "Replace an existing install.")
                    },
                    "skill",
                    "target_dir"),
                Tool("refresh_skills", "Pull the latest content of every configured registry.", new JObject())
            }
        };
    }

    private JObject CallTool(JObject? parameters)
    {
        string name = (string?)parameters?["name"] ?? string.Empty;
        JObject args = parameters?["arguments"] as JObject ?? new JObject();

        try
        {
            string text = name switch
            {
                "search_skills" => SearchSkills(args),
                "get_skill" => FindSkill(args).Body,
                "install_skill" => InstallSkill(args),
                "refresh_skills" => RefreshSkills(),
                _ => throw new InvalidOperationException("Unknown tool: " + name)
            };

            return TextResult(text, isError: false);
        }
        catch (Exception ex)
        {
            return TextResult(ex.Message, isError: true);
        }
    }

    private string SearchSkills(JObject args)
    {
        EnsureLoaded((bool?)args["refresh"] == true);

        SkillSearchResult result = _registry.SearchSkillList(
            _skills!,
            solutionDir: null,
            query: (string?)args["query"],
            category: (string?)args["category"]);

        return new JObject
        {
            ["skills"] = new JArray(result.Skills.Select(ToJson)),
            ["warnings"] = new JArray(_warnings)
        }.ToString(Formatting.None);
    }

    private string RefreshSkills()
    {
        EnsureLoaded(refresh: true);
        return $"Refreshed. {_skills!.Count} skill(s) available.";
    }

    private string InstallSkill(JObject args)
    {
        SkillInfo skill = FindSkill(args);

        string target = ((string?)args["target_dir"] ?? string.Empty).Trim();
        if (target.Length == 0 || !Directory.Exists(target))
        {
            throw new InvalidOperationException("target_dir must be an existing directory.");
        }

        string destination = _registry.GetTargetDirectory(skill, target);
        if (Directory.Exists(destination) && (bool?)args["overwrite"] != true)
        {
            throw new InvalidOperationException($"{destination} already exists; pass overwrite=true to replace it.");
        }

        string installed = _registry.InstallSkill(skill, target);
        return $"Installed {skill.RegistryId} to {installed}";
    }

    private SkillInfo FindSkill(JObject args)
    {
        string key = ((string?)args["skill"] ?? string.Empty).Trim();
        if (key.Length == 0)
        {
            throw new InvalidOperationException("skill is required.");
        }

        EnsureLoaded(refresh: false);

        SkillInfo? match = _skills!.FirstOrDefault(
            s => string.Equals(s.RegistryId, key, StringComparison.OrdinalIgnoreCase));

        if (match == null)
        {
            List<SkillInfo> byId = _skills!
                .Where(s => string.Equals(s.Id, key, StringComparison.OrdinalIgnoreCase))
                .ToList();

            match = byId.Count == 1 ? byId[0] : null;
        }

        return match ?? throw new InvalidOperationException("No such skill: " + key);
    }

    private void EnsureLoaded(bool refresh)
    {
        if (_skills != null && !refresh)
        {
            return;
        }

        if (_options.Remotes.Count == 0)
        {
            throw new InvalidOperationException("No registry configured. Start the server with --remote <git url>.");
        }

        _warnings.Clear();
        var all = new List<SkillInfo>();

        foreach (string remote in _options.Remotes)
        {
            try
            {
                GitCheckout checkout = GitSkillSourceService.Sync(remote, _options.CacheRoot);
                if (checkout.Warning.Length > 0)
                {
                    _warnings.Add(remote + ": " + checkout.Warning);
                }

                foreach (SkillInfo skill in _registry.LoadSkillsFromDirectories(checkout.SkillRoots, "mcp", checkout.FallbackRoot))
                {
                    skill.RegistryId = checkout.Label + "/" + skill.Id;
                    all.Add(skill);
                }
            }
            catch (Exception ex)
            {
                _warnings.Add(remote + ": " + ex.Message);
            }
        }

        if (all.Count == 0 && _warnings.Count > 0)
        {
            throw new InvalidOperationException(string.Join(Environment.NewLine, _warnings));
        }

        _skills = all
            .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static JObject ToJson(SkillInfo skill) => new()
    {
        ["registryId"] = skill.RegistryId,
        ["id"] = skill.Id,
        ["name"] = skill.Name,
        ["description"] = skill.Description,
        ["version"] = skill.Version,
        ["author"] = skill.Author,
        ["license"] = skill.License,
        ["trigger"] = skill.Trigger,
        ["categories"] = new JArray(skill.Categories),
        ["tags"] = new JArray(skill.Tags),
        ["resources"] = new JArray(skill.Resources.Select(r => new JObject
        {
            ["name"] = r.Name,
            ["relativePath"] = r.RelativePath,
            ["type"] = r.Type
        }))
    };

    private static JObject Tool(string name, string description, JObject properties, params string[] required) => new()
    {
        ["name"] = name,
        ["description"] = description,
        ["inputSchema"] = new JObject
        {
            ["type"] = "object",
            ["properties"] = properties,
            ["required"] = new JArray(required)
        }
    };

    private static JObject Prop(string type, string description) => new()
    {
        ["type"] = type,
        ["description"] = description
    };

    private static JObject TextResult(string text, bool isError) => new()
    {
        ["content"] = new JArray(new JObject { ["type"] = "text", ["text"] = text }),
        ["isError"] = isError
    };

    private static JObject Result(JToken id, JObject result) => new()
    {
        ["jsonrpc"] = "2.0",
        ["id"] = id.DeepClone(),
        ["result"] = result
    };

    private static JObject Error(JToken? id, int code, string message) => new()
    {
        ["jsonrpc"] = "2.0",
        ["id"] = id?.DeepClone() ?? JValue.CreateNull(),
        ["error"] = new JObject { ["code"] = code, ["message"] = message }
    };
}
