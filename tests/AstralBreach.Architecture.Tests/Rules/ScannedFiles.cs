using System.Collections.Frozen;
using System.Collections.Immutable;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// Every file under the scanned folders, listed once: the one walk behind the source scan and the project scan,
/// so both see the same files. Generated and frontend dependency/build folders (<c>bin/</c>, <c>obj/</c>,
/// <c>.godot/</c>, <c>node_modules/</c>, <c>dist/</c>) are never entered, and no file is skipped for being hidden
/// or a system file.
/// </summary>
internal static class ScannedFiles
{
    public static readonly ImmutableArray<string> Roots = ["src", "tools", "tests", "external/PixelForge/src", "external/PixelForge/tests"];

    public static readonly FrozenSet<string> SkippedDirectories =
        new[] { "bin", "obj", ".godot", "node_modules", "dist" }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>The absolute path of every file under each of <paramref name="roots"/>; a missing root throws.</summary>
    public static IReadOnlyList<string> Under(string repositoryRoot, IEnumerable<string> roots)
    {
        ArgumentNullException.ThrowIfNull(repositoryRoot);
        var everything = new EnumerationOptions { AttributesToSkip = 0, IgnoreInaccessible = false };
        List<string> files = [];
        foreach (string root in roots)
        {
            string directory = Path.Combine(repositoryRoot, root);
            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException($"Expected source directory '{directory}'.");
            }

            Walk(directory, everything, files);
        }

        return files;
    }

    private static void Walk(string directory, EnumerationOptions everything, List<string> files)
    {
        files.AddRange(Directory.EnumerateFiles(directory, "*", everything));
        foreach (string child in Directory.EnumerateDirectories(directory, "*", everything))
        {
            if (!SkippedDirectories.Contains(Path.GetFileName(child)))
            {
                Walk(child, everything, files);
            }
        }
    }
}
