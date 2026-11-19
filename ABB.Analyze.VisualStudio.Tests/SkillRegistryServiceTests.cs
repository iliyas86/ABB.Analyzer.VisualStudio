using System;
using System.IO;
using ABB.Analyze.VisualStudio.Models;
using ABB.Analyze.VisualStudio.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ABB.Analyze.VisualStudio.Tests;

[TestClass]
public sealed class SkillRegistryServiceTests
{
    private string _tempRoot = string.Empty;
    private string _bundledDir = string.Empty;
    private string _solutionDir = string.Empty;

    [TestInitialize]
    public void Setup()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), "SkillRegistryTests_" + Guid.NewGuid().ToString("N"));
        _bundledDir = Path.Combine(_tempRoot, "BundledSkills");
        _solutionDir = Path.Combine(_tempRoot, "Solution");

        Directory.CreateDirectory(_bundledDir);
        Directory.CreateDirectory(_solutionDir);

        CreateSampleSkill(
            Path.Combine(_bundledDir, "ui", "apux-screen-generator"),
            "apux-screen-generator",
            "Generate APUX UI screens",
            "1.0.0",
            "ABB UI Team",
            "ui",
            "react, apux",
            "Create an APUX screen",
            withReference: true);

        CreateSampleSkill(
            Path.Combine(_bundledDir, "edgenius", "dsl-query"),
            "dsl-query",
            "Build Edgenius information model DSL queries",
            "1.2.0",
            "Edgenius Team",
            "edgenius",
            "dsl, gremlin",
            "Write a DSL query",
            withReference: false);
    }

    [TestCleanup]
    public void Cleanup()
    {
        try
        {
            if (Directory.Exists(_tempRoot))
            {
                Directory.Delete(_tempRoot, recursive: true);
            }
        }
        catch
        {
            // Best-effort cleanup
        }
    }

    [TestMethod]
    public void SearchSkills_FindsBundledSkillsAndFiltersByQueryAndCategory()
    {
        var service = new SkillRegistryService(new[] { _bundledDir });

        SkillSearchResult all = service.SearchSkills(_solutionDir);
        Assert.AreEqual(2, all.TotalCount);
        Assert.AreEqual(2, all.Skills.Count);
        Assert.AreEqual(2, all.Categories.Count);

        SkillSearchResult byQuery = service.SearchSkills(_solutionDir, query: "gremlin");
        Assert.AreEqual(1, byQuery.Skills.Count);
        Assert.AreEqual("dsl-query", byQuery.Skills[0].Id);

        SkillSearchResult byCategory = service.SearchSkills(_solutionDir, category: "ui");
        Assert.AreEqual(1, byCategory.Skills.Count);
        Assert.AreEqual("apux-screen-generator", byCategory.Skills[0].Id);
        Assert.AreEqual(1, byCategory.Skills[0].Resources.Count);
    }

    [TestMethod]
    public void InstallAndUninstallSkill_CreatesAndRemovesSolutionFolder()
    {
        var service = new SkillRegistryService(new[] { _bundledDir });
        SkillSearchResult result = service.SearchSkills(_solutionDir, query: "apux");
        Assert.AreEqual(1, result.Skills.Count);

        SkillInfo skill = result.Skills[0];
        Assert.IsFalse(skill.IsInstalled);

        string installedPath = service.InstallSkill(skill, _solutionDir);
        string expectedPath = Path.Combine(_solutionDir, ".github", "skills", "apux-screen-generator");

        Assert.AreEqual(expectedPath, installedPath);
        Assert.IsTrue(skill.IsInstalled);
        Assert.IsTrue(File.Exists(Path.Combine(expectedPath, "SKILL.md")));
        Assert.IsTrue(File.Exists(Path.Combine(expectedPath, "references", "guide.md")));

        bool removed = service.UninstallSkill(skill, _solutionDir);
        Assert.IsTrue(removed);
        Assert.IsFalse(skill.IsInstalled);
        Assert.IsFalse(Directory.Exists(expectedPath));
    }

    private static void CreateSampleSkill(
        string dir,
        string name,
        string description,
        string version,
        string author,
        string category,
        string tags,
        string trigger,
        bool withReference)
    {
        Directory.CreateDirectory(dir);
        string content =
            "---\n" +
            $"name: {name}\n" +
            $"description: \"{description}\"\n" +
            $"version: \"{version}\"\n" +
            $"author: \"{author}\"\n" +
            $"trigger: \"{trigger}\"\n" +
            $"categories: [{category}]\n" +
            $"tags: [{tags}]\n" +
            "---\n\n" +
            $"# {name}\n\nInstructions here.\n";

        File.WriteAllText(Path.Combine(dir, "SKILL.md"), content);

        if (withReference)
        {
            string refDir = Path.Combine(dir, "references");
            Directory.CreateDirectory(refDir);
            File.WriteAllText(Path.Combine(refDir, "guide.md"), "# Guide");
        }
    }
}
