namespace AstralBreach.Architecture.Tests;

/// <summary>
/// The MSBuild project files under a folder, found by file name alone: every file whose extension ends in
/// <c>proj</c> (<c>.csproj</c>, <c>.vbproj</c>, <c>.fsproj</c>, <c>.proj</c> and the rest), hidden folders included.
/// None of them is read.
/// </summary>
internal static class ProjectFiles
{
    private const string Pattern = "*.*proj";
    private const string CSharpExtension = ".csproj";

    public static IEnumerable<string> Under(string folder)
    {
        var everywhere = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            MatchCasing = MatchCasing.CaseInsensitive,
            AttributesToSkip = 0,
            IgnoreInaccessible = false,
        };
        return Directory.EnumerateFiles(folder, Pattern, everywhere);
    }

    /// <summary>Whether <paramref name="path"/> is a C# project, the only kind the source rules and this list cover.</summary>
    public static bool IsCSharp(string path) => string.Equals(Path.GetExtension(path), CSharpExtension, StringComparison.OrdinalIgnoreCase);
}
