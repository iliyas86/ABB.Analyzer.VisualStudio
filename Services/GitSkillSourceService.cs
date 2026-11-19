using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace ABB.Analyze.VisualStudio.Services;

/// <summary>A parsed repository link: the Git clone URL plus the "branch/path" part of a GitHub tree link.</summary>
internal sealed class GitRepositoryReference
{
    public GitRepositoryReference(string cloneUrl, string treePath)
    {
        CloneUrl = cloneUrl;
        TreePath = treePath;
    }

    public string CloneUrl { get; }

    /// <summary>Everything after /tree/ (or /blob/) in a GitHub link, e.g. "main/skills". Empty otherwise.</summary>
    public string TreePath { get; }
}

/// <summary>A local checkout of a skill repository and the folders that should be scanned for skills.</summary>
internal sealed class GitCheckout
{
    public GitCheckout(
        string path,
        string label,
        IReadOnlyList<string> skillRoots,
        string? fallbackRoot,
        string warning)
    {
        Path = path;
        Label = label;
        SkillRoots = skillRoots;
        FallbackRoot = fallbackRoot;
        Warning = warning;
    }

    public string Path { get; }

    /// <summary>Short registry name, e.g. "anthropics-skills".</summary>
    public string Label { get; }

    public IReadOnlyList<string> SkillRoots { get; }

    /// <summary>Scanned only when SkillRoots yield nothing (null when the link pointed at a folder).</summary>
    public string? FallbackRoot { get; }

    public string Warning { get; }
}

/// <summary>
/// Clones/updates a Git skill repository (GitHub repo or folder links, any Git URL, or a local folder)
/// into a local cache so its SKILL.md files can be scanned.
/// No Visual Studio SDK dependencies so it can be unit tested against local repositories.
/// </summary>
internal static class GitSkillSourceService
{
    public const string DefaultRegistryUrl = "https://github.com/ABB-AU-PCP/abb-developer-assistant/tree/main/skill-discovery-agent/skills";

    private const int DefaultTimeoutMs = 180_000;

    private static readonly Regex ScpLikeRegex = new(
        @"^[\w.-]+@[\w.-]+:[\w./~-]+$",
        RegexOptions.Compiled);

    private static readonly Regex GitHubNameRegex = new(
        @"^[A-Za-z0-9._-]+$",
        RegexOptions.Compiled);

    private static readonly Regex RefNameRegex = new(
        @"^[A-Za-z0-9._/@+~-]+$",
        RegexOptions.Compiled);

    private static readonly string[] UrlPrefixes =
    {
        "https://", "http://", "ssh://", "git://", "file://"
    };

    // Folders checked (in order) before falling back to scanning the whole repository.
    private static readonly string[] ConventionalSkillFolders =
    {
        "skills",
        ".github/skills",
        ".claude/skills",
        ".agents/skills",
        ".codex/skills"
    };

    public static string DefaultCacheRoot => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ABB.Analyze",
        "SkillRegistries");

    public static string NormalizeInput(string? input)
    {
        string value = (input ?? string.Empty).Trim();
        if (value.StartsWith("github.com/", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("www.github.com/", StringComparison.OrdinalIgnoreCase))
        {
            value = "https://" + value;
        }

        return value;
    }

    public static bool TryValidateUrl(string? url, out string error)
    {
        error = string.Empty;
        string value = NormalizeInput(url);

        if (value.Length == 0)
        {
            error = "Enter a Git repository URL.";
            return false;
        }

        if (value[0] == '-' || value.IndexOf('"') >= 0 || HasControlCharacter(value))
        {
            error = "The repository location contains invalid characters.";
            return false;
        }

        if (TryGetGitHubSegments(value, out string[] segments))
        {
            if (segments.Length < 2 ||
                !GitHubNameRegex.IsMatch(segments[0]) ||
                !GitHubNameRegex.IsMatch(StripGitSuffix(segments[1])))
            {
                error = "Enter a GitHub repository link such as https://github.com/owner/repo.";
                return false;
            }

            return true;
        }

        bool looksLikeUrl = false;
        foreach (string prefix in UrlPrefixes)
        {
            if (value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                looksLikeUrl = true;
                break;
            }
        }

        if (looksLikeUrl || ScpLikeRegex.IsMatch(value))
        {
            if (Regex.IsMatch(value, @"\s"))
            {
                error = "The repository URL must not contain spaces.";
                return false;
            }

            return true;
        }

        if (Directory.Exists(value))
        {
            return true;
        }

        error = "Use a GitHub repo/folder link, an https:// or ssh Git URL, or an existing local Git folder.";
        return false;
    }

    public static GitRepositoryReference ParseReference(string? input)
    {
        string value = NormalizeInput(input);

        if (TryGetGitHubSegments(value, out string[] segments) && segments.Length >= 2)
        {
            string cloneUrl = $"https://github.com/{segments[0]}/{StripGitSuffix(segments[1])}.git";
            bool isTreeLink = segments.Length >= 4 &&
                (string.Equals(segments[2], "tree", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(segments[2], "blob", StringComparison.OrdinalIgnoreCase));

            return new GitRepositoryReference(
                cloneUrl,
                isTreeLink ? string.Join("/", segments.Skip(3)) : string.Empty);
        }

        return new GitRepositoryReference(value, string.Empty);
    }

    public static string GetRepositoryName(string url)
    {
        string normalized = url.Trim().TrimEnd('/', '\\');
        string lastSegment = normalized;
        int separator = normalized.LastIndexOfAny(new[] { '/', '\\', ':' });
        if (separator >= 0 && separator < normalized.Length - 1)
        {
            lastSegment = normalized.Substring(separator + 1);
        }

        string safeName = Regex.Replace(StripGitSuffix(lastSegment), @"[^A-Za-z0-9._-]", "-");
        return safeName.Length == 0 ? "registry" : safeName;
    }

    /// <summary>Short registry label: "owner-repo" for GitHub links, otherwise the repository name.</summary>
    public static string GetRegistryLabel(string? input)
    {
        string cloneUrl = ParseReference(input).CloneUrl;
        if (TryGetGitHubSegments(cloneUrl, out string[] segments) && segments.Length >= 2)
        {
            return segments[0] + "-" + StripGitSuffix(segments[1]);
        }

        return GetRepositoryName(cloneUrl);
    }

    public static string GetCacheDirectory(string url, string cacheRoot, string? branch = null)
    {
        string normalized = url.Trim().TrimEnd('/', '\\');
        string safeName = GetRepositoryName(url);

        // The hash keeps different repos/branches with the same final segment in separate folders.
        string hashInput = normalized.ToLowerInvariant() + (string.IsNullOrEmpty(branch) ? string.Empty : "#" + branch);
        byte[] hash;
        using (SHA256 sha = SHA256.Create())
        {
            hash = sha.ComputeHash(Encoding.UTF8.GetBytes(hashInput));
        }

        string digest = BitConverter.ToString(hash, 0, 6).Replace("-", string.Empty).ToLowerInvariant();
        return Path.Combine(cacheRoot, safeName + "-" + digest);
    }

    /// <summary>
    /// Clones the repository on first use, otherwise pulls. Accepts repo links, GitHub /tree/ folder links,
    /// any Git URL, or a local folder, and reports where to look for skills.
    /// </summary>
    public static GitCheckout Sync(string input, string cacheRoot, int timeoutMs = DefaultTimeoutMs)
    {
        if (!TryValidateUrl(input, out string error))
        {
            throw new ArgumentException(error, nameof(input));
        }

        GitRepositoryReference reference = ParseReference(input);
        Directory.CreateDirectory(cacheRoot);

        string? branch = null;
        string subPath = string.Empty;
        if (reference.TreePath.Length > 0)
        {
            (branch, subPath) = ResolveTreePath(reference.CloneUrl, reference.TreePath, cacheRoot, timeoutMs);
        }

        string destination = GetCacheDirectory(reference.CloneUrl, cacheRoot, branch);
        string warning = UpdateCheckout(reference.CloneUrl, branch, destination, cacheRoot, timeoutMs);

        IReadOnlyList<string> roots = GetSkillRoots(destination, subPath);
        return new GitCheckout(
            destination,
            GetRegistryLabel(reference.CloneUrl),
            roots,
            subPath.Length == 0 ? destination : null,
            warning);
    }

    /// <summary>Returns the folders to scan: the given sub path, or every conventional skills folder, else the repo root.</summary>
    public static IReadOnlyList<string> GetSkillRoots(string repositoryRoot, string subPath)
    {
        if (subPath.Length > 0)
        {
            string root = Path.GetFullPath(repositoryRoot).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            string full = Path.GetFullPath(Path.Combine(repositoryRoot, subPath.Replace('/', Path.DirectorySeparatorChar)));

            if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(full + Path.DirectorySeparatorChar, root, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("The folder path points outside the repository.");
            }

            if (File.Exists(full))
            {
                full = Path.GetDirectoryName(full) ?? full;
            }

            if (!Directory.Exists(full))
            {
                throw new DirectoryNotFoundException($"Folder '{subPath}' was not found in the repository.");
            }

            return new[] { full };
        }

        var roots = new List<string>();
        foreach (string relative in ConventionalSkillFolders)
        {
            string candidate = Path.Combine(repositoryRoot, relative.Replace('/', Path.DirectorySeparatorChar));
            if (Directory.Exists(candidate))
            {
                roots.Add(candidate);
            }
        }

        if (roots.Count == 0)
        {
            roots.Add(repositoryRoot);
        }

        return roots;
    }

    private static string UpdateCheckout(
        string cloneUrl,
        string? branch,
        string destination,
        string cacheRoot,
        int timeoutMs)
    {
        if (Directory.Exists(Path.Combine(destination, ".git")))
        {
            GitResult pull = RunGit(destination, "pull --ff-only", timeoutMs);
            if (pull.Success)
            {
                return string.Empty;
            }

            GitResult fetch = RunGit(destination, "fetch --depth 1 origin", timeoutMs);
            GitResult reset = fetch.Success
                ? RunGit(destination, "reset --hard @{u}", timeoutMs)
                : fetch;

            return reset.Success
                ? string.Empty
                : "Could not update the cached repository; showing the previously downloaded copy. " + FirstLine(reset.Error);
        }

        if (Directory.Exists(destination))
        {
            DeleteDirectory(destination);
        }

        string branchArgument = branch == null ? string.Empty : $"--branch \"{branch}\" ";
        GitResult clone = RunGit(
            cacheRoot,
            $"clone --depth 1 {branchArgument}-- \"{cloneUrl.TrimEnd('\\')}\" \"{destination}\"",
            timeoutMs);

        if (!clone.Success)
        {
            throw new InvalidOperationException("git clone failed: " + clone.Error);
        }

        return string.Empty;
    }

    // "main/skills" is ambiguous when branch names contain slashes, so ask the remote which prefix is a ref.
    private static (string Branch, string SubPath) ResolveTreePath(
        string cloneUrl,
        string treePath,
        string workingDirectory,
        int timeoutMs)
    {
        string[] segments = treePath.Split('/');
        for (int count = 1; count <= segments.Length; count++)
        {
            string candidate = string.Join("/", segments.Take(count));
            if (!RefNameRegex.IsMatch(candidate) || candidate.Contains(".."))
            {
                break;
            }

            GitResult result = RunGit(
                workingDirectory,
                $"ls-remote --exit-code -- \"{cloneUrl}\" \"refs/heads/{candidate}\" \"refs/tags/{candidate}\"",
                timeoutMs);

            if (result.Success)
            {
                return (candidate, string.Join("/", segments.Skip(count)));
            }
        }

        string first = segments[0];
        if (!RefNameRegex.IsMatch(first) || first.Contains(".."))
        {
            throw new ArgumentException("The link contains an invalid branch name.");
        }

        return (first, string.Join("/", segments.Skip(1)));
    }

    private static bool TryGetGitHubSegments(string value, out string[] segments)
    {
        segments = Array.Empty<string>();

        if (!Uri.TryCreate(value, UriKind.Absolute, out Uri uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp) ||
            !(string.Equals(uri.Host, "github.com", StringComparison.OrdinalIgnoreCase) ||
              string.Equals(uri.Host, "www.github.com", StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        segments = uri.AbsolutePath
            .Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(Uri.UnescapeDataString)
            .ToArray();

        return true;
    }

    private static string StripGitSuffix(string name) =>
        name.EndsWith(".git", StringComparison.OrdinalIgnoreCase) ? name.Substring(0, name.Length - 4) : name;

    private static bool HasControlCharacter(string value)
    {
        foreach (char c in value)
        {
            if (char.IsControl(c))
            {
                return true;
            }
        }

        return false;
    }

    private static string FirstLine(string text)
    {
        int newline = text.IndexOfAny(new[] { '\r', '\n' });
        return newline >= 0 ? text.Substring(0, newline) : text;
    }

    private static void DeleteDirectory(string path)
    {
        foreach (string file in Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(file, FileAttributes.Normal);
        }

        Directory.Delete(path, recursive: true);
    }

    private static GitResult RunGit(string workingDirectory, string arguments, int timeoutMs)
    {
        var info = new ProcessStartInfo("git.exe", arguments)
        {
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        // Fail instead of hanging on a console credential prompt.
        info.EnvironmentVariables["GIT_TERMINAL_PROMPT"] = "0";

        var error = new StringBuilder();

        try
        {
            using Process process = Process.Start(info)
                ?? throw new InvalidOperationException("Unable to start git.exe.");

            process.OutputDataReceived += (_, __) => { };
            process.ErrorDataReceived += (_, e) =>
            {
                if (e.Data != null)
                {
                    lock (error)
                    {
                        error.AppendLine(e.Data);
                    }
                }
            };

            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            if (!process.WaitForExit(timeoutMs))
            {
                try
                {
                    process.Kill();
                }
                catch (InvalidOperationException)
                {
                }

                return new GitResult(false, "git timed out.");
            }

            // Second wait flushes the async output handlers.
            process.WaitForExit();

            string message;
            lock (error)
            {
                message = error.ToString().Trim();
            }

            return new GitResult(process.ExitCode == 0, message);
        }
        catch (Win32Exception ex)
        {
            return new GitResult(false, "git.exe could not be started: " + ex.Message);
        }
    }

    private readonly struct GitResult
    {
        public GitResult(bool success, string error)
        {
            Success = success;
            Error = error;
        }

        public bool Success { get; }
        public string Error { get; }
    }
}
