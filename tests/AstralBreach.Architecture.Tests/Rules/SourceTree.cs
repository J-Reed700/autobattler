using System.Collections.Frozen;
using System.Collections.Immutable;
using AstralBreach.Architecture.Tests.Scanning;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// The parsed sources: every <c>*.cs</c> under <c>src/</c>, <c>tools/</c> and <c>tests/</c>, skipping
/// <c>bin/</c>, <c>obj/</c> and <c>.godot/</c> (generated). The generic size and state rules apply to all
/// of them; the layer rules select their own layer with <see cref="FilesUnder"/>.
/// </summary>
internal sealed class SourceTree
{
    public const string DomainRoot = "src/AstralBreach.Domain/";
    public const string ApplicationRoot = "src/AstralBreach.Application/";
    public const string ClientRoot = "src/AstralBreach.Client/";
    public const string CompositionRoot = "src/AstralBreach.Client/Scenes/UI/GameApp.cs";
    public const string TestsRoot = "tests/";
    public const string ArchitectureTestsRoot = "tests/AstralBreach.Architecture.Tests/";

    private static readonly ImmutableArray<string> ScannedRoots = ["src", "tools", "tests"];
    private static readonly FrozenSet<string> SkippedDirectories = new[] { "bin", "obj", ".godot" }.ToFrozenSet(StringComparer.Ordinal);

    public SourceTree(IReadOnlyList<ParsedSourceFile> files)
    {
        Files = files;
        Namespaces = new NamespaceIndex(files);
    }

    public IReadOnlyList<ParsedSourceFile> Files { get; }

    public NamespaceIndex Namespaces { get; }

    public IEnumerable<ParsedSourceFile> FilesUnder(string root) =>
        Files.Where(f => f.RelativePath.StartsWith(root, StringComparison.Ordinal));

    public static SourceTree Load(string repositoryRoot)
    {
        var files = new List<ParsedSourceFile>();
        foreach (string root in ScannedRoots)
        {
            string directory = Path.Combine(repositoryRoot, root);
            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException($"Expected source directory '{directory}'.");
            }

            foreach (string path in EnumerateSources(directory))
            {
                string relative = Path.GetRelativePath(repositoryRoot, path).Replace('\\', '/');
                files.Add(CSharpFileParser.Parse(relative, File.ReadAllText(path)));
            }
        }

        files.Sort((a, b) => string.CompareOrdinal(a.RelativePath, b.RelativePath));
        return new SourceTree(files);
    }

    /// <summary>Builds a tree from in-memory files (used by the rule unit tests).</summary>
    public static SourceTree FromSources(IEnumerable<(string Path, string Text)> sources) =>
        new([.. sources.Select(s => CSharpFileParser.Parse(s.Path, s.Text))]);

    /// <summary>The repository root: the nearest ancestor of the test binaries that contains AstralBreach.slnx.</summary>
    public static string FindRepositoryRoot()
    {
        for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "AstralBreach.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException($"No AstralBreach.slnx above '{AppContext.BaseDirectory}'.");
    }

    private static IEnumerable<string> EnumerateSources(string directory)
    {
        foreach (string file in Directory.EnumerateFiles(directory, "*.cs"))
        {
            yield return file;
        }

        foreach (string child in Directory.EnumerateDirectories(directory))
        {
            if (SkippedDirectories.Contains(Path.GetFileName(child)))
            {
                continue;
            }

            foreach (string file in EnumerateSources(child))
            {
                yield return file;
            }
        }
    }
}
