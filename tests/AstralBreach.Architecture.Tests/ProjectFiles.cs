using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests;

/// <summary>
/// The MSBuild project files under a folder, found by file name alone: every file whose extension ends in
/// <c>proj</c> (<c>.csproj</c>, <c>.vbproj</c>, <c>.fsproj</c>, <c>.proj</c> and the rest), hidden folders included,
/// skipping generated/dependency folders (<see cref="ScannedFiles.SkippedDirectories"/>). None of them is read.
/// </summary>
internal static class ProjectFiles
{
    private const string Pattern = "*.*proj";
    private const string CSharpExtension = ".csproj";

    public static IEnumerable<string> Under(string folder)
    {
        var entries = new EnumerationOptions
        {
            MatchCasing = MatchCasing.CaseInsensitive,
            AttributesToSkip = 0,
            IgnoreInaccessible = false,
        };
        var results = new List<string>();
        Walk(folder, entries, results);
        return results;
    }

    /// <summary>Whether <paramref name="path"/> is a C# project, the only kind the source rules and this list cover.</summary>
    public static bool IsCSharp(string path) => string.Equals(Path.GetExtension(path), CSharpExtension, StringComparison.OrdinalIgnoreCase);

    private static void Walk(string directory, EnumerationOptions entries, List<string> results)
    {
        results.AddRange(Directory.EnumerateFiles(directory, Pattern, entries));
        foreach (string child in Directory.EnumerateDirectories(directory, "*", entries))
        {
            if (!ScannedFiles.SkippedDirectories.Contains(Path.GetFileName(child)))
            {
                Walk(child, entries, results);
            }
        }
    }
}
