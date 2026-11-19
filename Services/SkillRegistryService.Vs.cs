using EnvDTE;
using Microsoft.VisualStudio.Shell;
using System.IO;

namespace ABB.Analyze.VisualStudio.Services;

internal sealed partial class SkillRegistryService
{
    public static string? TryGetSolutionDirectory()
    {
        ThreadHelper.ThrowIfNotOnUIThread();

        var dte = Package.GetGlobalService(typeof(DTE)) as DTE;
        string? solutionFile = dte?.Solution?.FullName;
        if (string.IsNullOrWhiteSpace(solutionFile))
        {
            return null;
        }

        return Path.GetDirectoryName(solutionFile);
    }
}
