using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// Dependency graph between namespaces declared in the Domain project. Each namespace is a node
/// (<c>Battle</c>, <c>Battle.Modes</c> and <c>Combat.Abilities</c> are distinct). A Domain file in namespace
/// N gets an edge N → M for:
/// <list type="bullet">
/// <item>a using directive naming M or a type in M (static and alias usings included);</item>
/// <item>a dotted name in code that resolves to M (absolute, or partially qualified — see
/// <see cref="NamespaceIndex.ResolveInCode"/>);</item>
/// <item>same-file usage without any directive: a simple name of a type declared in an enclosing
/// namespace M of N (C# makes those visible implicitly, e.g. <c>Battle.Modes</c> code using
/// <c>BattleAggregate</c> from <c>Battle</c>), unless N itself declares a type of that name. Member
/// accesses (<c>x.Name</c>) are ignored.</item>
/// </list>
/// Heuristic limits: a using directive counts even if nothing from it is used (IDE0005 territory), and a
/// local or member that shares a parent-namespace type's name yields a conservative extra edge.
/// </summary>
internal sealed class DomainNamespaceGraph
{
    private const string DomainNamespace = "AstralBreach.Domain";

    private readonly SortedDictionary<string, SortedDictionary<string, string>> _edges = new(StringComparer.Ordinal);
    private readonly List<DomainReference> _references = [];

    public DomainNamespaceGraph(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        Nodes = [.. tree.Namespaces.Namespaces.Where(IsDomain).Order(StringComparer.Ordinal)];
        foreach (string node in Nodes)
        {
            _edges[node] = new SortedDictionary<string, string>(StringComparer.Ordinal);
        }

        foreach (ParsedSourceFile file in tree.FilesUnder(SourceTree.DomainRoot))
        {
            AddFileEdges(tree, file);
        }
    }

    public IReadOnlyList<string> Nodes { get; }

    /// <summary>Every reference behind the edges, one per occurrence, in scan order.</summary>
    public IReadOnlyList<DomainReference> References => _references;

    /// <summary>Targets of <paramref name="node"/>, each with the first file/line that created the edge.</summary>
    public IReadOnlyDictionary<string, string> EdgesFrom(string node) => _edges[node];

    public static string ShortName(string ns) =>
        ns.Length > DomainNamespace.Length ? ns[(DomainNamespace.Length + 1)..] : "(Domain)";

    private static bool IsDomain(string ns) => NamespaceIndex.IsSameOrChild(ns, DomainNamespace);

    private void AddFileEdges(SourceTree tree, ParsedSourceFile file)
    {
        foreach (string from in file.Namespaces.Where(IsDomain))
        {
            foreach (UsingDirective directive in file.Usings)
            {
                AddEdge(file, from, tree.Namespaces.ResolveAbsolute(directive.Target), $"{file.RelativePath}:{directive.Line} using {directive.Target}");
            }

            foreach (QualifiedReference reference in file.QualifiedReferences)
            {
                AddEdge(file, from, tree.Namespaces.ResolveInCode(reference.Name, from), $"{file.RelativePath}:{reference.Line} {reference.Name}");
            }

            AddImplicitParentEdges(tree, file, from);
        }
    }

    private void AddImplicitParentEdges(SourceTree tree, ParsedSourceFile file, string from)
    {
        for (int i = 0; i < file.Tokens.Count; i++)
        {
            Scanning.Token t = file.Tokens[i];
            if (!t.IsIdentifier || file.Tokens[i - 1].Is(".") || file.Tokens[i - 1].Is("?.") || tree.Namespaces.DeclaresType(from, t.Text))
            {
                continue;
            }

            for (string parent = NamespaceIndex.Parent(from); IsDomain(parent); parent = NamespaceIndex.Parent(parent))
            {
                if (tree.Namespaces.DeclaresType(parent, t.Text))
                {
                    AddEdge(file, from, parent, $"{file.RelativePath}:{t.Line} {t.Text} (enclosing namespace)");
                    break;
                }
            }
        }
    }

    private void AddEdge(ParsedSourceFile file, string from, string? to, string evidence)
    {
        if (to is null || !IsDomain(to) || string.Equals(from, to, StringComparison.Ordinal) || !_edges.ContainsKey(to))
        {
            return;
        }

        _edges[from].TryAdd(to, evidence);
        _references.Add(new DomainReference(from, to, file.RelativePath, evidence));
    }
}
