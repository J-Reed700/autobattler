using System.Collections.Immutable;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// Finds the C# projects among the scanned files. The namespace rules need each project's root namespace, so a
/// file that could change it behind the project file's back stops the scan:
/// <list type="bullet">
/// <item><c>Directory.Build.props</c>, <c>Directory.Build.targets</c>, <c>Directory.Packages.props</c> and
/// <c>*.csproj.user</c> (any case), at the repository root or under a scanned folder, if they set it or
/// import anything;</item>
/// <item>a <c>Directory.Build.rsp</c> (any case) there, whatever it holds, because command-line switches
/// can spell a global property many ways and a global property beats the project's own value.</item>
/// </list>
/// Out of scope: files above the repository root, machine- and user-level MSBuild imports, environment
/// variables, and package build props restored into <c>obj/</c>.
/// </summary>
internal static class ProjectRoots
{
    private const string UserFileSuffix = ".csproj.user";
    private const string ResponseFile = "Directory.Build.rsp";
    private static readonly ImmutableArray<string> SharedBuildFiles = ["Directory.Build.props", "Directory.Build.targets", "Directory.Packages.props"];

    public static IReadOnlyList<ProjectRoot> Load(string repositoryRoot, IEnumerable<string> scannedFiles)
    {
        ArgumentNullException.ThrowIfNull(repositoryRoot);
        List<string> projectFiles = [];
        List<string> sharedFiles = [];
        foreach (string path in Directory.EnumerateFiles(repositoryRoot).Concat(scannedFiles))
        {
            string name = Path.GetFileName(path);
            if (string.Equals(name, ResponseFile, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"{RelativeTo(repositoryRoot, path)}: is a response file; this scan does not read response files, which can set RootNamespace as a global property.");
            }

            if (SharedBuildFiles.Contains(name, StringComparer.OrdinalIgnoreCase) || name.EndsWith(UserFileSuffix, StringComparison.OrdinalIgnoreCase))
            {
                sharedFiles.Add(path);
            }
            else if (ProjectFiles.IsCSharp(path) && !IsAtRoot(repositoryRoot, path))
            {
                projectFiles.Add(path);
            }
        }

        foreach (string shared in sharedFiles)
        {
            ProjectRoot.RejectOverrides(RelativeTo(repositoryRoot, shared), File.ReadAllText(shared));
        }

        RejectSharedFolders(projectFiles.Select(p => RelativeTo(repositoryRoot, p)));
        return [.. projectFiles.Select(p => ProjectRoot.FromProjectFile(RelativeTo(repositoryRoot, p), File.ReadAllText(p)))];
    }

    private static bool IsAtRoot(string repositoryRoot, string path) => !RelativeTo(repositoryRoot, path).Contains('/', StringComparison.Ordinal);

    /// <summary>A path from the repository root, with forward slashes.</summary>
    public static string RelativeTo(string repositoryRoot, string path) => Path.GetRelativePath(repositoryRoot, path).Replace('\\', '/');

    /// <summary>Two project files in one folder cannot both own it, so which one wins would be down to the file system.</summary>
    private static void RejectSharedFolders(IEnumerable<string> projectFiles)
    {
        foreach (IGrouping<string, string> folder in projectFiles.GroupBy(ProjectRoot.FolderOf, StringComparer.Ordinal))
        {
            if (folder.Count() > 1)
            {
                throw new InvalidOperationException($"{folder.Key}: holds several project files ({string.Join(", ", folder.Order(StringComparer.Ordinal))}).");
            }
        }
    }
}
