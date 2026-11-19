using System.Collections.Generic;

namespace ABB.Analyze.VisualStudio.Models;

public sealed class SkillResourceInfo
{
    public string Name { get; set; } = string.Empty;
    public string RelativePath { get; set; } = string.Empty;
    public string FullPath { get; set; } = string.Empty;
    public string Type { get; set; } = "reference";
}

public sealed class SkillInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string License { get; set; } = string.Empty;
    public string Trigger { get; set; } = string.Empty;
    public List<string> Categories { get; set; } = new();
    public List<string> Tags { get; set; } = new();
    public string DirPath { get; set; } = string.Empty;
    public string SkillFilePath { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public List<SkillResourceInfo> Resources { get; set; } = new();
    public bool IsInstalled { get; set; }
    public string InstalledPath { get; set; } = string.Empty;

    /// <summary>Where the skill was discovered: "local", "git" or "mcp".</summary>
    public string Source { get; set; } = "local";

    /// <summary>MCP registry identifier (owner/name); empty for non-MCP skills.</summary>
    public string RegistryId { get; set; } = string.Empty;

    public string PrimaryCategory => Categories.Count > 0 ? Categories[0] : "General";
    public string VersionBadge => string.IsNullOrWhiteSpace(Version) ? string.Empty : "v" + Version;
    public string AuthorDisplay => string.IsNullOrWhiteSpace(Author) ? string.Empty : "by " + Author;
    public string ResourceCountDisplay => Resources.Count == 0
        ? string.Empty
        : Resources.Count == 1 ? "1 ref" : $"{Resources.Count} refs";
    public string InstallButtonText => IsInstalled ? "Reinstall" : "Install to Solution";
    public bool HasVersion => !string.IsNullOrWhiteSpace(Version);
    public bool HasAuthor => !string.IsNullOrWhiteSpace(Author);
    public bool HasTrigger => !string.IsNullOrWhiteSpace(Trigger);
    public bool HasResources => Resources.Count > 0;
    public bool HasTags => Tags.Count > 0;
}

public sealed class SkillCategoryCount
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
    public bool IsSelected { get; set; }
    public string DisplayLabel => $"{Name} ({Count})";
}

public sealed class SkillSearchResult
{
    public List<SkillInfo> Skills { get; set; } = new();
    public List<SkillCategoryCount> Categories { get; set; } = new();
    public int TotalCount { get; set; }
}
