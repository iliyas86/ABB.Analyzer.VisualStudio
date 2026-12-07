# ABB Analyze Skills: End-User Guide

This guide explains how to browse, review, install, update, and remove skills in the ABB Analyze **Skills** tab in Visual Studio.

A skill is a folder containing a `SKILL.md` file and, optionally, supporting references or other resources. It provides reusable instructions that an AI assistant can use for a particular task. Installing a skill copies it into the current solution; it does not run the skill automatically.

## Before you begin

- Install and open ABB Analyze in Visual Studio.
- Open the solution where you want to install a skill. Browsing is possible without a solution, but installation requires one.
- To load a remote Git source, have Git available to ABB Analyze and network access to the repository. Private repositories also require Git credentials with access.
- Review a skill's instructions and any included resources before using it, especially when it comes from a source you do not control.

## 1. Open the Skills tab

1. In Visual Studio, choose **Tools > Open ABB Analyze Window**.
2. Select the **Skills** tab in the ABB Analyze window.
3. The subtitle shows the number of listed skills, how many are installed, and the solution's install location when a solution is open.

The Skills tab opens in **Local (bundled + folder)** mode. It can show skills bundled with ABB Analyze, skills already in the current solution, and skills found in an optional local folder.

## 2. Choose where to browse

Use the **Source** list to select a source.

| Source | What it loads | When to use it |
| --- | --- | --- |
| **Local (bundled + folder)** | Skills bundled with ABB Analyze, in the open solution, and in the optional local folder. | Browse skills already available on this computer or in this solution. |
| **Git repository** | Skills in a Git repository or a GitHub repository/folder link. | Browse the ABB catalog or another Git-based skill collection. |
| **MCP server (abbskillregistry)** | Skills exposed by the registry through the bundled MCP server. | Use a compatible skill registry and its registry operations. |

### Load local skills

1. Select **Local (bundled + folder)**.
2. To include another folder, enter its path in **Local folder**. The folder should contain skill directories with `SKILL.md` files, possibly nested below it.
3. Select **Load** to rescan. Leave the path blank to rescan the bundled and solution skills only.
4. Select **Refresh** to rescan the currently selected source.

Local discovery searches the open solution's `.github\skills`, `.vscode\skills`, and `skills` directories, in addition to the bundled skills and any optional folder.

### Load the default ABB Git skills

1. Select **Git repository** from **Source**.
2. Leave **Registry** set to **Default ABB registry**. The URL points to:
   `https://github.com/ABB-AU-PCP/abb-developer-assistant/tree/main/skill-discovery-agent/skills`
3. Select **Load**. The first load clones the repository to the local registry cache; later loads update that checkout.
4. Check the status message at the bottom of the window. It reports whether skills were loaded or explains a load failure.

### Load a custom Git source

1. Select **Git repository** from **Source**.
2. Change **Registry** to **Custom Git repository**.
3. Paste a Git repository URL or a GitHub folder link in **Git URL**. For example:
   - `https://github.com/owner/repository.git`
   - `https://github.com/owner/repository/tree/main/path/to/skills`
   - An SSH Git URL or an existing local Git folder
4. Select **Load**.

When a GitHub `/tree/<branch>/<folder>` link is used, ABB Analyze checks out the repository and scans the specified folder. For a repository URL without a folder path, it looks in these conventional skill folders in order (`skills`, `.github/skills`, `.claude/skills`, `.agents/skills`, `.codex/skills`) and then scans the repository root if needed. Only folders containing a valid `SKILL.md` are listed.

Git sources are cached under `%LOCALAPPDATA%\ABB.Analyze\SkillRegistries`. If a later update cannot reach the repository, ABB Analyze shows the previously downloaded copy with a warning.

### Load through the MCP registry

1. Select **MCP server (abbskillregistry)** from **Source**.
2. Leave **Registry** on **Default ABB registry**, or select **Custom Git repository** and enter a compatible registry location.
3. Select **Load** and wait for the results. The first request may take longer while the registry initializes or retrieves its source.

The MCP source requires the bundled registry server to be present in the ABB Analyze installation and the selected registry to be reachable. Its status or error message appears at the bottom of the window.

## 3. Find and review a skill

- Type in the search box to match a skill's name, description, ID, author, tags, or category.
- Select **Clear** to remove the search and category filter.
- Select a category chip to filter the results; select **All** to remove the category filter.
- Select a tag on a skill card to search for that tag.
- Read the card's description and check its category, version, author, tags, and resource count where available.
- If a **Trigger** is shown, use **Copy** to copy it to the clipboard.
- Select **View SKILL.md** to inspect the skill instructions before installing or using it. For remote MCP skills, ABB Analyze retrieves the content through the registry.

If no cards appear, first check whether the selected remote source has been loaded. Then clear the search and category filters or refresh the source.

## 4. Install a skill into the open solution

1. Open the solution that should receive the skill.
2. Find and review the skill.
3. Select **Install to Solution** on its card.
4. ABB Analyze copies the skill folder, including its `SKILL.md` and available resources, into the solution's `.github\skills` directory. The card displays **Installed** and the installed path.

The usual destination is:

```text
<solution folder>\.github\skills\<skill-id>
```

If the skill is already installed, its card offers **Reinstall**. Confirm the overwrite prompt only if you want to replace the installed copy with the selected source's files. Reinstalling can overwrite local edits in that skill folder, so preserve any changes first.

### Use the installed skill

1. Select **View SKILL.md** or **Open Folder** to review the installed files and instructions.
2. In your Copilot chat, use the copied trigger if the skill provides one, or describe the task in terms of the skill's purpose. Skill discovery and activation can depend on the Copilot client and workspace context.
3. Review the assistant's response and any suggested commands or code before accepting or running them.

Installing a skill makes its instructions available in the solution; it does not guarantee that every AI client will automatically activate it for every prompt.

## 5. Remove an installed skill

1. Find the skill marked **Installed**.
2. Select **Uninstall**.
3. Confirm the removal.

Uninstall removes the skill folder from the solution's `.github\skills` directory. Copy out any custom edits you want to keep before confirming.

## 6. Common issues

| Problem | What to check |
| --- | --- |
| **No skills match your search** | Select **Clear**, select **All**, and check the status message. For remote sources, load or refresh the registry first. |
| **Git source fails to load** | Check network access, Git availability, the URL spelling, and repository permissions. Try opening the URL in a browser or checking that Git can access the repository. |
| **The custom folder is not found** | Confirm the folder path exists. Use the directory that contains the skills or their parent directory, and check that skill folders contain `SKILL.md`. |
| **Install asks for a solution** | Open the target solution in Visual Studio, then retry. |
| **Install or reinstall fails** | Check that the solution folder is writable. If reinstalling, close programs that may be locking files and preserve any local edits before retrying. |
| **MCP registry does not respond** | Verify that ABB Analyze is installed correctly and that the selected registry is reachable. Read the status message; a first registry request may take several minutes. |
| **Installed skill is not used by Copilot** | Confirm the folder is under the open solution's `.github\skills` directory, inspect `SKILL.md`, and provide its trigger or describe its purpose explicitly in Copilot chat. Client support and discovery behavior can vary. |

## Notes and limitations

- Remote registries are loaded on request; the Skills tab does not continually synchronize in the background. Use **Refresh** to update a source or rescan local skills.
- Git sources are cached locally so they can be updated on later loads. A remote load still needs access to its repository.
- The default destination is `.github\skills`; this is not a machine-wide installation.
- Skills are instructions and supporting files, not a security boundary. Inspect content from external sources and treat commands, scripts, and recommendations as untrusted until reviewed.
- ABB Analyze does not promise that a skill will be automatically selected by every Copilot client. Use the provided trigger or describe the task clearly.
