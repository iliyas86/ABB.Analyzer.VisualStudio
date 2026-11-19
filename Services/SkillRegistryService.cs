using ABB.Analyze.VisualStudio.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace ABB.Analyze.VisualStudio.Services;

internal sealed partial class SkillRegistryService
{
    public const string DefaultInstallSubpath = @".github\skills";

    private static readonly Regex FrontmatterRegex = new(
        @"^---\r?\n([\s\S]*?)\r?\n---([\s\S]*)$",
        RegexOptions.Compiled);

    private static readonly Regex InvalidIdCharsRegex = new(
        @"[^a-z0-9_-]",
        RegexOptions.Compiled);

    private readonly IReadOnlyList<string> _bundledRoots;
    private List<SkillInfo> _cachedSkills = new();

    public SkillRegistryService()
        : this(GetDefaultBundledRoots())
    {
    }

    internal SkillRegistryService(IEnumerable<string> bundledRoots)
    {
        _bundledRoots = bundledRoots
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public List<SkillInfo> LoadSkills(
        string? solutionDir,
        string? customSkillsFolder = null,
        string installSubpath = DefaultInstallSubpath,
        bool forceRefresh = false)
    {
        if (_cachedSkills.Count > 0 && !forceRefresh)
        {
            RefreshInstalledStatus(_cachedSkills, solutionDir, installSubpath);
            return _cachedSkills;
        }

        var discovered = new Dictionary<string, SkillInfo>(StringComparer.OrdinalIgnoreCase);

        // 1. Bundled skills from extension directory
        foreach (string root in _bundledRoots)
        {
            if (Directory.Exists(root))
            {
                ScanDirectoryForSkills(root, discovered);
            }
        }

        // 2. Optional custom local folder
        if (!string.IsNullOrWhiteSpace(customSkillsFolder) && Directory.Exists(customSkillsFolder!.Trim()))
        {
            ScanDirectoryForSkills(customSkillsFolder.Trim(), discovered);
        }

        // 3. Solution-installed skills
        if (!string.IsNullOrWhiteSpace(solutionDir) && Directory.Exists(solutionDir))
        {
            string[] candidates =
            {
                Path.Combine(solutionDir!, ".github", "skills"),
                Path.Combine(solutionDir!, ".vscode", "skills"),
                Path.Combine(solutionDir!, "skills")
            };

            foreach (string dir in candidates)
            {
                if (Directory.Exists(dir))
                {
                    ScanDirectoryForSkills(dir, discovered);
                }
            }
        }

        _cachedSkills = discovered.Values
            .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        RefreshInstalledStatus(_cachedSkills, solutionDir, installSubpath);
        return _cachedSkills;
    }

    public SkillSearchResult SearchSkills(
        string? solutionDir,
        string? query = null,
        string? category = null,
        string? customSkillsFolder = null,
        string installSubpath = DefaultInstallSubpath,
        bool forceRefresh = false)
    {
        List<SkillInfo> allSkills = LoadSkills(solutionDir, customSkillsFolder, installSubpath, forceRefresh);
        return FilterSkills(allSkills, query, category);
    }

    /// <summary>Filters an already-loaded list (git/MCP sources) and refreshes its installed status.</summary>
    public SkillSearchResult SearchSkillList(
        IReadOnlyList<SkillInfo> skills,
        string? solutionDir,
        string? query = null,
        string? category = null,
        string installSubpath = DefaultInstallSubpath)
    {
        RefreshInstalledStatus(skills, solutionDir, installSubpath);
        return FilterSkills(skills, query, category);
    }

    /// <summary>Scans one directory tree (e.g. a cloned git registry) for SKILL.md files.</summary>
    public List<SkillInfo> LoadSkillsFromDirectory(string directory, string source) =>
        LoadSkillsFromDirectories(new[] { directory }, source, null);

    /// <summary>Scans several roots; <paramref name="fallbackRoot"/> is scanned only if they contain no skills.</summary>
    public List<SkillInfo> LoadSkillsFromDirectories(
        IEnumerable<string> roots,
        string source,
        string? fallbackRoot)
    {
        var discovered = new Dictionary<string, SkillInfo>(StringComparer.OrdinalIgnoreCase);

        foreach (string root in roots)
        {
            if (Directory.Exists(root))
            {
                ScanDirectoryForSkills(root, discovered);
            }
        }

        if (discovered.Count == 0 && !string.IsNullOrEmpty(fallbackRoot) && Directory.Exists(fallbackRoot))
        {
            ScanDirectoryForSkills(fallbackRoot!, discovered);
        }

        foreach (SkillInfo skill in discovered.Values)
        {
            skill.Source = source;
        }

        return discovered.Values
            .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static SkillSearchResult FilterSkills(
        IReadOnlyList<SkillInfo> allSkills,
        string? query,
        string? category)
    {
        string q = (query ?? string.Empty).Trim();
        string catFilter = (category ?? string.Empty).Trim();

        List<SkillInfo> filtered = allSkills.Where(s =>
        {
            if (!string.IsNullOrEmpty(catFilter) &&
                !s.Categories.Any(c => string.Equals(c, catFilter, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(q) && q != "*")
            {
                bool matches =
                    s.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    s.Description.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    s.Id.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    s.Author.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    s.Tags.Any(t => t.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    s.Categories.Any(c => c.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);

                if (!matches)
                {
                    return false;
                }
            }

            return true;
        }).ToList();

        var categoryCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (SkillInfo skill in allSkills)
        {
            foreach (string cat in skill.Categories)
            {
                categoryCounts[cat] = categoryCounts.TryGetValue(cat, out int count) ? count + 1 : 1;
            }
        }

        List<SkillCategoryCount> categories = categoryCounts
            .OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
            .Select(kv => new SkillCategoryCount
            {
                Name = kv.Key,
                Count = kv.Value,
                IsSelected = string.Equals(kv.Key, catFilter, StringComparison.OrdinalIgnoreCase)
            })
            .ToList();

        return new SkillSearchResult
        {
            Skills = filtered,
            Categories = categories,
            TotalCount = allSkills.Count
        };
    }

    public string GetTargetDirectory(
        SkillInfo skill,
        string solutionDir,
        string installSubpath = DefaultInstallSubpath)
    {
        string normalizedSubpath = string.IsNullOrWhiteSpace(installSubpath)
            ? DefaultInstallSubpath
            : installSubpath.Trim().Replace('/', Path.DirectorySeparatorChar);

        return Path.Combine(solutionDir, normalizedSubpath, skill.Id);
    }

    public string InstallSkill(
        SkillInfo skill,
        string solutionDir,
        string installSubpath = DefaultInstallSubpath)
    {
        if (skill == null) throw new ArgumentNullException(nameof(skill));
        if (string.IsNullOrWhiteSpace(solutionDir))
        {
            throw new InvalidOperationException("Open a solution before installing a skill.");
        }

        if (!Directory.Exists(skill.DirPath))
        {
            throw new DirectoryNotFoundException($"Source skill directory not found: {skill.DirPath}");
        }

        string targetDir = GetTargetDirectory(skill, solutionDir, installSubpath);
        CopyDirectoryRecursive(skill.DirPath, targetDir);

        skill.IsInstalled = true;
        skill.InstalledPath = targetDir;
        return targetDir;
    }

    public bool UninstallSkill(
        SkillInfo skill,
        string solutionDir,
        string installSubpath = DefaultInstallSubpath)
    {
        if (skill == null || string.IsNullOrWhiteSpace(solutionDir))
        {
            return false;
        }

        string targetDir = GetTargetDirectory(skill, solutionDir, installSubpath);
        if (!Directory.Exists(targetDir))
        {
            skill.IsInstalled = false;
            skill.InstalledPath = string.Empty;
            return false;
        }

        Directory.Delete(targetDir, recursive: true);
        skill.IsInstalled = false;
        skill.InstalledPath = string.Empty;
        return true;
    }

    internal static SkillInfo? ParseSkillFile(string filePath)
    {
        try
        {
            string content = File.ReadAllText(filePath);
            Match match = FrontmatterRegex.Match(content);
            if (!match.Success)
            {
                return null;
            }

            string frontmatter = match.Groups[1].Value;
            string body = match.Groups[2].Value.Trim();
            string dirPath = Path.GetDirectoryName(filePath) ?? string.Empty;

            string name = ExtractYamlString(frontmatter, "name");
            if (string.IsNullOrWhiteSpace(name))
            {
                name = Path.GetFileName(dirPath);
            }

            string description = ExtractYamlString(frontmatter, "description");
            string version = ExtractYamlString(frontmatter, "version");
            string author = ExtractYamlString(frontmatter, "author");
            string license = ExtractYamlString(frontmatter, "license");
            string trigger = ExtractYamlString(frontmatter, "trigger");
            List<string> categories = ExtractYamlList(frontmatter, "categories");
            List<string> tags = ExtractYamlList(frontmatter, "tags");

            if (categories.Count == 0)
            {
                categories.Add("General");
            }

            string id = InvalidIdCharsRegex.Replace(name.ToLowerInvariant(), "-");
            List<SkillResourceInfo> resources = DiscoverResources(dirPath);

            return new SkillInfo
            {
                Id = id,
                Name = name,
                Description = description,
                Version = version,
                Author = author,
                License = license,
                Trigger = trigger,
                Categories = categories,
                Tags = tags,
                DirPath = dirPath,
                SkillFilePath = filePath,
                Body = body,
                Resources = resources
            };
        }
        catch
        {
            return null;
        }
    }

    private static IReadOnlyList<string> GetDefaultBundledRoots()
    {
        string extensionDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;

        return new[]
        {
            Path.Combine(extensionDir, "BundledSkills")
        };
    }

    private static void ScanDirectoryForSkills(string dir, Dictionary<string, SkillInfo> discovered)
    {
        try
        {
            foreach (string subDir in Directory.EnumerateDirectories(dir))
            {
                string folderName = Path.GetFileName(subDir);
                if (folderName.StartsWith(".", StringComparison.Ordinal) ||
                    string.Equals(folderName, "node_modules", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(folderName, "__pycache__", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                ScanDirectoryForSkills(subDir, discovered);
            }

            foreach (string file in Directory.EnumerateFiles(dir))
            {
                if (string.Equals(Path.GetFileName(file), "SKILL.md", StringComparison.OrdinalIgnoreCase))
                {
                    SkillInfo? parsed = ParseSkillFile(file);
                    if (parsed != null && !discovered.ContainsKey(parsed.Id))
                    {
                        discovered[parsed.Id] = parsed;
                    }
                }
            }
        }
        catch
        {
            // Skip unreadable directories
        }
    }

    private static List<SkillResourceInfo> DiscoverResources(string skillDir)
    {
        var resources = new List<SkillResourceInfo>();
        (string Folder, string Type)[] resourceFolders =
        {
            ("references", "reference"),
            ("assets", "asset"),
            ("scripts", "script")
        };

        foreach ((string folder, string type) in resourceFolders)
        {
            string folderPath = Path.Combine(skillDir, folder);
            if (!Directory.Exists(folderPath))
            {
                continue;
            }

            try
            {
                foreach (string file in Directory.EnumerateFiles(folderPath))
                {
                    string fileName = Path.GetFileName(file);
                    resources.Add(new SkillResourceInfo
                    {
                        Name = fileName,
                        RelativePath = $"{folder}/{fileName}",
                        FullPath = file,
                        Type = type
                    });
                }
            }
            catch
            {
                // Ignore unreadable resource directory
            }
        }

        return resources;
    }

    private static void RefreshInstalledStatus(
        IEnumerable<SkillInfo> skills,
        string? solutionDir,
        string installSubpath)
    {
        if (string.IsNullOrWhiteSpace(solutionDir) || !Directory.Exists(solutionDir))
        {
            foreach (SkillInfo s in skills)
            {
                s.IsInstalled = false;
                s.InstalledPath = string.Empty;
            }

            return;
        }

        string normalizedSubpath = string.IsNullOrWhiteSpace(installSubpath)
            ? DefaultInstallSubpath
            : installSubpath.Trim().Replace('/', Path.DirectorySeparatorChar);

        foreach (SkillInfo s in skills)
        {
            string targetDir = Path.Combine(solutionDir!, normalizedSubpath, s.Id);
            bool installed = Directory.Exists(targetDir) &&
                             File.Exists(Path.Combine(targetDir, "SKILL.md"));
            s.IsInstalled = installed;
            s.InstalledPath = installed ? targetDir : string.Empty;
        }
    }

    private static string ExtractYamlString(string yamlText, string key)
    {
        var regex = new Regex(
            $@"^{Regex.Escape(key)}:[ \t]*(?<value>[^\r\n]*)",
            RegexOptions.Multiline);

        Match match = regex.Match(yamlText);
        if (!match.Success)
        {
            return string.Empty;
        }

        string value = match.Groups["value"].Value.Trim();

        // Block scalar (">" folded or "|" literal): the text is on the following indented lines.
        if (Regex.IsMatch(value, @"^[>|][+-]?$"))
        {
            bool folded = value[0] == '>';
            var lines = new List<string>();
            string rest = yamlText.Substring(match.Index + match.Length);

            foreach (string raw in rest.Split('\n').Skip(1))
            {
                string line = raw.TrimEnd('\r');
                if (line.Trim().Length == 0)
                {
                    lines.Add(string.Empty);
                    continue;
                }

                if (!char.IsWhiteSpace(line[0]))
                {
                    break;
                }

                lines.Add(line.Trim());
            }

            return folded
                ? Regex.Replace(string.Join(" ", lines), @"\s+", " ").Trim()
                : string.Join("\n", lines).Trim();
        }

        if (value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"')
        {
            return value.Substring(1, value.Length - 2).Replace("\\\"", "\"").Trim();
        }

        if (value.Length >= 2 && value[0] == '\'' && value[value.Length - 1] == '\'')
        {
            return value.Substring(1, value.Length - 2).Replace("''", "'").Trim();
        }

        return value;
    }

    private static List<string> ExtractYamlList(string yamlText, string key)
    {
        var inlineRegex = new Regex(
            $@"^{Regex.Escape(key)}:\s*\[(.*?)\]",
            RegexOptions.Multiline);
        Match inlineMatch = inlineRegex.Match(yamlText);
        if (inlineMatch.Success)
        {
            return inlineMatch.Groups[1].Value
                .Split(',')
                .Select(item => item.Trim().Trim('\'', '"'))
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .ToList();
        }

        var multilineRegex = new Regex(
            $@"^{Regex.Escape(key)}:\s*\r?\n((?:[ \t]*-[ \t]*[^\r\n]+(?:\r?\n|$))+)",
            RegexOptions.Multiline);
        Match multilineMatch = multilineRegex.Match(yamlText);
        if (multilineMatch.Success)
        {
            return multilineMatch.Groups[1].Value
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(line => Regex.Replace(line, @"^\s*-\s*", string.Empty).Trim().Trim('\'', '"'))
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .ToList();
        }

        return new List<string>();
    }

    private static void CopyDirectoryRecursive(string sourceDir, string destinationDir)
    {
        Directory.CreateDirectory(destinationDir);

        foreach (string file in Directory.EnumerateFiles(sourceDir))
        {
            string destFile = Path.Combine(destinationDir, Path.GetFileName(file));
            File.Copy(file, destFile, overwrite: true);
        }

        foreach (string subDir in Directory.EnumerateDirectories(sourceDir))
        {
            string subName = Path.GetFileName(subDir);
            if (string.Equals(subName, ".git", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(subName, "node_modules", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string destSubDir = Path.Combine(destinationDir, subName);
            CopyDirectoryRecursive(subDir, destSubDir);
        }
    }
}
