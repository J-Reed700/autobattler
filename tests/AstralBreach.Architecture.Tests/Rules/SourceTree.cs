using System.Collections.Frozen;
using AstralBreach.Architecture.Tests.Scanning;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// The parsed sources: every <c>*.cs</c> under <c>src/</c>, <c>tools/</c>, <c>tests/</c>, <c>external/PixelForge/src/</c>
/// and <c>external/PixelForge/tests/</c>, skipping <c>bin/</c>, <c>obj/</c> and <c>.godot/</c> (generated). The generic size
/// and state rules apply to all of them; the layer rules select their own layer with <see cref="FilesUnder"/>.
/// </summary>
internal sealed class SourceTree
{
    public const string DomainRoot = "src/AstralBreach.Domain/";
    public const string ApplicationRoot = "src/AstralBreach.Application/";
    public const string InfrastructureRoot = "src/AstralBreach.Infrastructure/";
    public const string AudioRoot = "src/AstralBreach.Audio/";
    public const string ClientRoot = "src/AstralBreach.Client/";
    public const string ArtRoot = "src/AstralBreach.Art/";
    public const string TestsRoot = "tests/";
    public const string ArchitectureTestsRoot = "tests/AstralBreach.Architecture.Tests/";
    public const string PixelForgeRoot = "external/PixelForge/src/";
    public const string PixelForgeTestsRoot = "external/PixelForge/tests/";

    /// <summary>
    /// The client's composition roots, the only client files that may reference Infrastructure: the game's, the
    /// content loader it shares with the client goldens, so a golden scene drives its view with the game's own content,
    /// and the goldens' in-memory run store, so no golden names Infrastructure or calls a port's members.
    /// </summary>
    public static readonly FrozenSet<string> CompositionRoots = new[]
    {
        "src/AstralBreach.Client/Scenes/UI/GameApp.cs",
        "src/AstralBreach.Client/Startup/GameContent.cs",
        "src/AstralBreach.Client/Startup/GoldenRunStore.cs",
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>Matched without regard to case, as MSBuild compiles a <c>.CS</c> file too.</summary>
    private const string SourceExtension = ".cs";

    private readonly Dictionary<ParsedSourceFile, ProjectRoot> _projectOf = [];

    /// <summary>
    /// Ties each file to the project in its nearest enclosing folder. A file no project encloses is a
    /// repository-structure error and throws here, naming the file, instead of escaping the rules.
    /// </summary>
    public SourceTree(IReadOnlyList<ParsedSourceFile> files, IReadOnlyList<ProjectRoot> projects)
    {
        Files = files;
        Namespaces = new NamespaceIndex(files);
        foreach (ParsedSourceFile file in files)
        {
            _projectOf[file] = projects.Where(p => p.Contains(file.RelativePath)).MaxBy(p => p.Directory.Length)
                ?? throw new InvalidOperationException($"{file.RelativePath}: no project file in any enclosing folder.");
        }
    }

    public IReadOnlyList<ParsedSourceFile> Files { get; }

    public NamespaceIndex Namespaces { get; }

    /// <summary>The project owning <paramref name="file"/>: the one in its nearest enclosing folder.</summary>
    public ProjectRoot ProjectOf(ParsedSourceFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        return _projectOf[file];
    }

    public IEnumerable<ParsedSourceFile> FilesUnder(string root) =>
        Files.Where(f => f.RelativePath.StartsWith(root, StringComparison.Ordinal));

    public static SourceTree Load(string repositoryRoot)
    {
        IReadOnlyList<string> scanned = ScannedFiles.Under(repositoryRoot, ScannedFiles.Roots);
        List<ParsedSourceFile> files = [.. scanned
            .Where(path => string.Equals(Path.GetExtension(path), SourceExtension, StringComparison.OrdinalIgnoreCase))
            .Select(path => CSharpFileParser.Parse(ProjectRoots.RelativeTo(repositoryRoot, path), File.ReadAllText(path)))];
        files.Sort((a, b) => string.CompareOrdinal(a.RelativePath, b.RelativePath));
        return new SourceTree(files, ProjectRoots.Load(repositoryRoot, scanned));
    }

    /// <summary>Builds a tree from in-memory files and the projects they belong to (used by the rule unit tests).</summary>
    public static SourceTree FromSources(IEnumerable<(string Path, string Text)> sources, IReadOnlyList<ProjectRoot> projects) =>
        new([.. sources.Select(s => CSharpFileParser.Parse(s.Path, s.Text))], projects);
}
