# ABB AI Code Analyzer + QUACK v0.8

ABB Analyze is a Visual Studio extension that brings code-quality analysis, AI-assisted review, test guidance, pull-request description generation, and mutation-testing workflows directly into the IDE.

The extension uses the **QUACK** analysis engine. A tested, self-contained `quack.exe` is bundled inside the VSIX, so end users do not need to install Python, create a virtual environment, modify `PATH`, or configure `QUACK_EXE`.

> **Internal project:** Update the repository URL, support contact, publisher, license, screenshots, and release policy before publishing outside the approved private environment.

## Features

- Run a fast local repository check
- Analyze changes using an available Copilot-backed model
- Discover available models dynamically and select a preferred model
- Display repository risk, summary, reasons, and affected files
- Review structured findings with severity, source, rule, location, and message
- Generate suggested tests and execute supported test commands
- Display test output inside the tool window
- Generate pull-request descriptions
- Run Stryker.NET mutation testing and review surviving mutants
- Export mutation score summary and surviving-mutant details to CSV
- Connect to Azure DevOps Services, fetch a work item, and turn its acceptance criteria into editable checkpoints
- Preview saved staged, unstaged, and untracked Git changes alongside the checkpoints
- Evaluate checkpoints with the selected GitHub Copilot model and review cited diff evidence
- Browse, review, and install reusable Copilot skills from local, Git, or MCP sources
- Inspect and copy raw JSON returned by QUACK
- Navigate from findings and files to the relevant source location
- Follow the active Visual Studio light or dark theme
- Cancel supported long-running operations

## User documentation

- [ABB Analyze Skills: End-User Guide](docs/Skills_User_Guide.md) — browse, review, install, and troubleshoot skills.
- [Feature Presentation Guide](FEATURES_PRESENTATION_GUIDE.md) — overview and demonstration flow for ABB Analyze features.

## Skill discovery and installation

The **Skills** tab discovers reusable Copilot skills (folders containing a `SKILL.md` plus optional references) and installs them into the open solution.

| Source | What it loads |
| --- | --- |
| **Local (bundled + folder)** | Skills bundled with the extension, the solution's `.github\skills`, `.vscode\skills` and `skills` folders, and an optional local folder. |
| **Git repository** | A Git URL (HTTPS/SSH), a GitHub `/tree/<branch>/<folder>` link, or a local Git folder. The default ABB registry is preselected; choose **Custom Git repository** for another source. |
| **MCP server (abbskillregistry)** | Skills served by the bundled `abbskillregistry` MCP server, including `SKILL.md` retrieval through the registry. |

- Git sources are cloned to `%LOCALAPPDATA%\ABB.Analyze\SkillRegistries` and updated on later loads; if an update fails, the previously cached copy is shown with a warning.
- Search by name, description, ID, author, tags, or category, and review `SKILL.md` before installing.
- **Install to Solution** copies the skill to `<solution folder>\.github\skills\<skill-id>`. **Reinstall** overwrites it and **Uninstall** removes it. Installation requires an open solution.
- Skills are untrusted instructions and resources; review content from external sources before use.

See the [Skills End-User Guide](docs/Skills_User_Guide.md) for step-by-step instructions and troubleshooting.

## Architecture

```text
Visual Studio
    |
    +-- ABB Analyze VSIX
          |
          +-- WPF tool window
          +-- QUACK process runner
          +-- Model discovery and selection
          +-- Test and mutation orchestration
          |
          +-- Quack/
                +-- quack.exe
```

The extension starts the bundled executable by absolute path:

```text
<extension-install-directory>\Quack\quack.exe
```

The repository being analyzed remains the process working directory. This allows QUACK to inspect the active solution repository while avoiding machine-level environment changes.

## Requirements

### End users

- A supported Windows version
- A compatible Visual Studio installation
- Access to the provider and authentication mechanism required by QUACK
- .NET SDK and test tooling required by the repository being analyzed
- Stryker.NET only when mutation testing is used and the repository does not provide it through a local tool manifest

Python is not required when the bundled `quack.exe` is self-contained.

### Azure Boards

The Azure Boards view accepts an Azure DevOps PAT. Create an organization-scoped PAT with only **Work Items (Read)** permission and the shortest practical expiration. Enter it in the masked field; the extension clears the field immediately and holds the token in memory only for the current Visual Studio session. It does not save the token to settings, source files, or logs.

The view fetches work-item title, description, acceptance criteria, and bug repro steps. Build the checklist locally or select **Draft gates with Copilot** for concise candidate gates, then review and edit them. Select **Evaluate with Copilot** to send the story, checkpoints, and current Git diff to the selected model. The extension requests a structured result per checkpoint and verifies that every decisive verdict cites an exact added line from the diff. Unverifiable or missing evidence is downgraded to **Inconclusive**. The gate passes only when every checkpoint is **Met**; any **Not met** result fails it, and inconclusive items require review.

Evaluation requires the GitHub Copilot CLI to be installed and signed in for the current Windows user. The CLI runs without repository tools or built-in MCP tools; the extension supplies only the prompt and diff. Before each evaluation, the UI asks for confirmation because story text and changed code are sent to GitHub Copilot. Re-evaluate after changing the diff or editing checkpoints. AI results are advisory and should be reviewed against the cited code.

### Extension developers

- Visual Studio with the **Visual Studio extension development** workload
- The target .NET Framework developer pack used by the project, currently `net472`
- Git
- A tested self-contained build of `quack.exe`

Microsoft documents the Visual Studio extension development workload as the required tooling for building extensions. The VSIX project and manifest define the assets packaged for deployment.

## Repository layout


```text
ABB.Analyze.VisualStudio/
|-- Assets/
|-- Models/
|-- Services/
|   |-- QuackLocator.cs
|   +-- QuackRunner.cs
|-- ToolWindows/
|   |-- AbbAnalyzeControl.xaml
|   +-- AbbAnalyzeControl.xaml.cs
|-- Quack/
|   +-- quack.exe
|-- extension.vsixmanifest
|-- ABB.Analyze.VisualStudio.csproj
+-- README.md
```

The exact structure may vary as the project evolves. The important runtime asset is:

```text
Quack\quack.exe
```
