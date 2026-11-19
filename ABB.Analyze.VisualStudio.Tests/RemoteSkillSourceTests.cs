using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ABB.Analyze.VisualStudio.Models;
using ABB.Analyze.VisualStudio.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;

namespace ABB.Analyze.VisualStudio.Tests;

[TestClass]
public sealed class RemoteSkillSourceTests
{
    private const string FakeServerScript = @"
$ErrorActionPreference = 'Stop'
while (($line = [Console]::In.ReadLine()) -ne $null) {
  if ([string]::IsNullOrWhiteSpace($line)) { continue }
  $msg = $line | ConvertFrom-Json
  if ($msg.method -eq 'initialize') {
    $resp = @{ jsonrpc = '2.0'; id = $msg.id; result = @{ protocolVersion = '2025-06-18'; capabilities = @{}; serverInfo = @{ name = 'fake'; version = '1' } } }
  } elseif ($msg.method -eq 'tools/call') {
    $note = @{ jsonrpc = '2.0'; method = 'notifications/message'; params = @{ level = 'info'; data = 'noise' } }
    [Console]::Out.WriteLine(($note | ConvertTo-Json -Depth 10 -Compress))
    $text = 'echo:' + $msg.params.name + ':' + $msg.params.arguments.query
    $resp = @{ jsonrpc = '2.0'; id = $msg.id; result = @{ content = @(@{ type = 'text'; text = $text }); isError = $false } }
  } else { continue }
  [Console]::Out.WriteLine(($resp | ConvertTo-Json -Depth 10 -Compress))
  [Console]::Out.Flush()
}
";

    private string _tempRoot = string.Empty;

    [TestInitialize]
    public void Setup()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), "RemoteSkillTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempRoot);
    }

    [TestCleanup]
    public void Cleanup()
    {
        try
        {
            foreach (string file in Directory.EnumerateFiles(_tempRoot, "*", SearchOption.AllDirectories))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }

            Directory.Delete(_tempRoot, recursive: true);
        }
        catch
        {
            // Best-effort cleanup.
        }
    }

    [DataTestMethod]
    [DataRow("https://github.com/ABB-AU-PCP/abb-developer-assistant/tree/main/skill-discovery-agent/skills", true)]
    [DataRow("ssh://git@host/team/skills.git", true)]
    [DataRow("git@github.com:team/skills.git", true)]
    [DataRow("https://github.com/anthropics/skills", true)]
    [DataRow("github.com/anthropics/skills", true)]
    [DataRow("https://github.com/mattpocock/skills/tree/main/skills", true)]
    [DataRow("https://github.com/affaan-m/ECC/tree/main/skills", true)]
    [DataRow("https://github.com/anthropics", false)]
    [DataRow("", false)]
    [DataRow("--upload-pack=calc", false)]
    [DataRow("https://host/a b.git", false)]
    [DataRow("https://host/\"quoted\".git", false)]
    [DataRow("not a repo", false)]
    public void TryValidateUrl_ChecksSupportedFormats(string url, bool expected)
    {
        Assert.AreEqual(expected, GitSkillSourceService.TryValidateUrl(url, out _));
    }

    [TestMethod]
    public void GetCacheDirectory_SeparatesReposWithSameName()
    {
        string a = GitSkillSourceService.GetCacheDirectory("https://host/team-a/skills.git", _tempRoot);
        string b = GitSkillSourceService.GetCacheDirectory("https://host/team-b/skills.git", _tempRoot);

        Assert.AreNotEqual(a, b);
        Assert.IsTrue(Path.GetFileName(a).StartsWith("skills-", StringComparison.Ordinal));
    }

    [TestMethod]
    public void ParseReference_SplitsGitHubFolderLinks()
    {
        GitRepositoryReference defaultRegistry = GitSkillSourceService.ParseReference(GitSkillSourceService.DefaultRegistryUrl);
        Assert.AreEqual("https://github.com/ABB-AU-PCP/abb-developer-assistant.git", defaultRegistry.CloneUrl);
        Assert.AreEqual("main/skill-discovery-agent/skills", defaultRegistry.TreePath);

        GitRepositoryReference repo = GitSkillSourceService.ParseReference("https://github.com/anthropics/skills");
        Assert.AreEqual("https://github.com/anthropics/skills.git", repo.CloneUrl);
        Assert.AreEqual(string.Empty, repo.TreePath);

        GitRepositoryReference folder = GitSkillSourceService.ParseReference(
            "https://github.com/mattpocock/skills/tree/main/skills?tab=readme#top");
        Assert.AreEqual("https://github.com/mattpocock/skills.git", folder.CloneUrl);
        Assert.AreEqual("main/skills", folder.TreePath);

        GitRepositoryReference bare = GitSkillSourceService.ParseReference("github.com/affaan-m/ECC/");
        Assert.AreEqual("https://github.com/affaan-m/ECC.git", bare.CloneUrl);

        Assert.AreEqual("affaan-m-ECC", GitSkillSourceService.GetRegistryLabel("https://github.com/affaan-m/ECC/tree/main/skills"));
    }

    [TestMethod]
    public void GetSkillRoots_FindsConventionalFoldersOrHonoursSubPath()
    {
        string repo = Path.Combine(_tempRoot, "repo");
        Directory.CreateDirectory(Path.Combine(repo, "skills", "a"));
        Directory.CreateDirectory(Path.Combine(repo, ".claude", "skills", "b"));
        Directory.CreateDirectory(Path.Combine(repo, "docs"));

        var roots = GitSkillSourceService.GetSkillRoots(repo, string.Empty);
        Assert.AreEqual(2, roots.Count);

        var sub = GitSkillSourceService.GetSkillRoots(repo, "docs");
        Assert.AreEqual(Path.Combine(repo, "docs"), sub[0]);

        Assert.ThrowsException<DirectoryNotFoundException>(() => GitSkillSourceService.GetSkillRoots(repo, "missing"));
        Assert.ThrowsException<InvalidOperationException>(() => GitSkillSourceService.GetSkillRoots(repo, "../outside"));

        string bare = Path.Combine(_tempRoot, "bare");
        Directory.CreateDirectory(bare);
        CollectionAssert.AreEqual(new[] { bare }, GitSkillSourceService.GetSkillRoots(bare, string.Empty).ToArray());
    }

    [TestMethod]
    public void Sync_ClonesThenPullsNewSkills()
    {
        using var source = new TempGitRepository();
        WriteSkill(source, "skills/first", "first");
        source.AddAll();
        source.Commit("add first");

        string cacheRoot = Path.Combine(_tempRoot, "cache");
        var registry = new SkillRegistryService(Array.Empty<string>());

        GitCheckout checkout = GitSkillSourceService.Sync(source.Path, cacheRoot);
        Assert.AreEqual(string.Empty, checkout.Warning);
        Assert.IsTrue(checkout.SkillRoots[0].EndsWith("skills", StringComparison.OrdinalIgnoreCase));
        Assert.AreEqual(1, registry.LoadSkillsFromDirectories(checkout.SkillRoots, "git", checkout.FallbackRoot).Count);

        WriteSkill(source, "skills/second", "second");
        source.AddAll();
        source.Commit("add second");

        checkout = GitSkillSourceService.Sync(source.Path, cacheRoot);
        Assert.AreEqual(string.Empty, checkout.Warning);

        var skills = registry.LoadSkillsFromDirectories(checkout.SkillRoots, "git", checkout.FallbackRoot);
        CollectionAssert.AreEqual(new[] { "first", "second" }, skills.Select(s => s.Id).ToArray());
        Assert.IsTrue(skills.All(s => s.Source == "git"));
    }

    [TestMethod]
    public void LoadSkillsFromDirectories_FallsBackToRepoRootWhenConventionalFolderIsEmpty()
    {
        using var source = new TempGitRepository();
        source.WriteFile("skills/README.md", "no skills here");
        WriteSkill(source, "tools/hidden", "hidden");
        source.AddAll();
        source.Commit("layout");

        GitCheckout checkout = GitSkillSourceService.Sync(source.Path, Path.Combine(_tempRoot, "cache"));
        var registry = new SkillRegistryService(Array.Empty<string>());

        var skills = registry.LoadSkillsFromDirectories(checkout.SkillRoots, "git", checkout.FallbackRoot);
        Assert.AreEqual(1, skills.Count);
        Assert.AreEqual("hidden", skills[0].Id);
    }

    [TestMethod]
    public void ParseSkillFile_ReadsFoldedDescriptionAndEscapedQuotes()
    {
        string folder = Path.Combine(_tempRoot, "yaml-skill");
        Directory.CreateDirectory(folder);
        string file = Path.Combine(folder, "SKILL.md");
        File.WriteAllText(
            file,
            "---\nname: yaml-skill\ndescription: >\n  First line\n  second line\nlicense: \"MIT \\\"quoted\\\"\"\n---\n\nBody\n");

        SkillInfo skill = SkillRegistryService.ParseSkillFile(file);

        Assert.IsNotNull(skill);
        Assert.AreEqual("First line second line", skill.Description);
        Assert.AreEqual("MIT \"quoted\"", skill.License);
    }

    [TestMethod]
    public void Sync_RejectsInvalidUrl()
    {
        Assert.ThrowsException<ArgumentException>(
            () => GitSkillSourceService.Sync("--bad", _tempRoot));
    }

    [TestMethod]
    public void ParseSkills_ReadsServerJsonAndDefaultsCategory()
    {
        string json = new JObject
        {
            ["skills"] = new JArray(
                new JObject
                {
                    ["registryId"] = "repo/ui-apux",
                    ["id"] = "ui-apux",
                    ["name"] = "ui-apux",
                    ["description"] = "Full description",
                    ["version"] = "1.2.0",
                    ["categories"] = new JArray("ui", "design"),
                    ["tags"] = new JArray("react"),
                    ["resources"] = new JArray(new JObject { ["name"] = "button.md", ["relativePath"] = "references/button.md", ["type"] = "reference" })
                },
                new JObject { ["registryId"] = "repo/bare", ["id"] = "bare", ["name"] = "bare" })
        }.ToString();

        var skills = McpSkillRegistryService.ParseSkills(json);

        Assert.AreEqual(2, skills.Count);
        SkillInfo ui = skills.Single(s => s.Id == "ui-apux");
        Assert.AreEqual("repo/ui-apux", ui.RegistryId);
        Assert.AreEqual("mcp", ui.Source);
        CollectionAssert.AreEqual(new[] { "ui", "design" }, ui.Categories);
        Assert.AreEqual("references/button.md", ui.Resources[0].RelativePath);
        CollectionAssert.AreEqual(new[] { "General" }, skills.Single(s => s.Id == "bare").Categories);
    }

    [TestMethod]
    public void ParseSkills_ThrowsRegistryWarningsWhenNothingLoaded()
    {
        string json = new JObject
        {
            ["skills"] = new JArray(),
            ["warnings"] = new JArray("https://host/x.git: git clone failed")
        }.ToString();

        var ex = Assert.ThrowsException<InvalidOperationException>(() => McpSkillRegistryService.ParseSkills(json));
        StringAssert.Contains(ex.Message, "git clone failed");
    }

    [TestMethod]
    public async Task BundledServer_ListsReadsAndInstallsSkillsFromGitRepo()
    {
        string serverPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SkillRegistryMcpServer.exe");
        Assert.IsTrue(File.Exists(serverPath), "SkillRegistryMcpServer.exe was not copied to the test output.");

        using var source = new TempGitRepository();
        WriteSkill(source, "skills/alpha", "alpha");
        source.AddAll();
        source.Commit("add alpha");

        string solutionDir = Path.Combine(_tempRoot, "solution");
        Directory.CreateDirectory(solutionDir);

        using var service = new McpSkillRegistryService(serverPath);

        var skills = await service.ListSkillsAsync(source.Path, CancellationToken.None);
        Assert.AreEqual(1, skills.Count);
        SkillInfo alpha = skills[0];
        Assert.AreEqual("alpha", alpha.Id);
        Assert.IsTrue(alpha.RegistryId.EndsWith("/alpha", StringComparison.Ordinal));

        string body = await service.GetSkillBodyAsync(alpha, CancellationToken.None);
        StringAssert.Contains(body, "# alpha");

        await service.InstallSkillAsync(alpha, solutionDir, CancellationToken.None);
        Assert.IsTrue(File.Exists(Path.Combine(solutionDir, ".github", "skills", "alpha", "SKILL.md")));

        // Re-installing with overwrite must succeed; unknown skills must fail cleanly.
        await service.InstallSkillAsync(alpha, solutionDir, CancellationToken.None);
        alpha.RegistryId = "repo/missing";
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(
            () => service.GetSkillBodyAsync(alpha, CancellationToken.None));
    }

    [TestMethod]
    public async Task McpStdioClient_InitializesAndCallsToolSkippingNotifications()
    {
        string script = Path.Combine(_tempRoot, "fake-mcp.ps1");
        File.WriteAllText(script, FakeServerScript);

        using McpStdioClient client = await McpStdioClient.StartAsync(
            "powershell.exe",
            $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"{script}\"",
            TimeSpan.FromSeconds(60),
            CancellationToken.None);

        Assert.IsTrue(client.IsAlive);

        string result = await client.CallToolAsync(
            "search_skills",
            new JObject { ["query"] = "*" },
            TimeSpan.FromSeconds(30),
            CancellationToken.None);

        Assert.AreEqual("echo:search_skills:*", result);
    }

    private static void WriteSkill(TempGitRepository repo, string folder, string name)
    {
        repo.WriteFile(
            folder + "/SKILL.md",
            $"---\nname: {name}\ndescription: \"{name} skill\"\ncategories: [test]\n---\n\n# {name}\n");
    }
}
