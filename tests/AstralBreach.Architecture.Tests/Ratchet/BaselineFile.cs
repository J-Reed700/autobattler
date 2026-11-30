using System.Collections.Immutable;
using AstralBreach.TestSupport;

namespace AstralBreach.Architecture.Tests.Ratchet;

/// <summary>
/// The ratchet baseline: one entry per line (<c>rule | path | member</c>, plus <c>| measure</c> for size
/// rules; see <see cref="BaselineEntry"/>), sorted ordinally, with <c>#</c> comment lines at the top. Lives
/// in the source tree, not the build output, so regenerating it (<c>ASTRAL_UPDATE_ARCH_BASELINE=1</c>)
/// produces a reviewable diff.
/// </summary>
internal static class BaselineFile
{
    public const string UpdateVariable = "ASTRAL_UPDATE_ARCH_BASELINE";
    public const string RelativePath = "tests/AstralBreach.Architecture.Tests/Baseline/known-violations.txt";

    private static readonly ImmutableArray<string> Header =
    [
        "# Architecture ratchet baseline: pre-existing violations of docs/ARCHITECTURE.md.",
        "# One entry per line: rule | path | member. Sorted ordinally. Entries may only be removed.",
        "# Size rules (FileLength, MethodLength, Complexity, ParameterCount) add | measure: the exact current",
        "# value. It may not grow, and a shrink must be locked in by regenerating.",
        "# Regenerate after fixing violations: ASTRAL_UPDATE_ARCH_BASELINE=1 dotnet test tests/AstralBreach.Architecture.Tests",
    ];

    /// <summary>Whether to judge by the baseline or rewrite it, by the same rule as the golden files.</summary>
    public static GoldenMode Mode => GoldenFolder.ModeFrom(Environment.GetEnvironmentVariable(UpdateVariable));

    public static string FullPath(string repositoryRoot) => Path.Combine(repositoryRoot, RelativePath);

    /// <summary>Raw entries in file order (comments and blank lines removed), so format checks can see duplicates and ordering.</summary>
    public static IReadOnlyList<string> ReadEntries(string repositoryRoot)
    {
        string path = FullPath(repositoryRoot);
        if (!File.Exists(path))
        {
            return [];
        }

        return [.. File.ReadAllLines(path).Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith('#'))];
    }

    public static void Write(string repositoryRoot, IEnumerable<string> entries)
    {
        string path = FullPath(repositoryRoot);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        IEnumerable<string> lines = Header.Concat(entries.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
        File.WriteAllText(path, string.Join('\n', lines) + "\n");
    }
}
