using System.Collections.Immutable;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// The Client's references, checked from source text: only the composition root may reference Infrastructure, and a
/// built assembly does not record which file a reference came from. The pure layers are checked in their built
/// assemblies instead (<see cref="PureLayerAssemblyTests"/>).
/// </summary>
internal static class LayerRules
{
    private static readonly ImmutableArray<string> ClientAllowed =
    [
        "AstralBreach.Application",
        "AstralBreach.Domain.Primitives",
        "AstralBreach.Domain.Content",
        "AstralBreach.Domain.Events",
        "AstralBreach.Audio",
        "AstralBreach.Client",
    ];

    private const string Infrastructure = "AstralBreach.Infrastructure";

    /// <summary>
    /// The Client may reference the Application layer, the published-language Domain namespaces, Audio and itself;
    /// <c>AstralBreach.Infrastructure</c> only from the composition root. Using directives (including
    /// <c>global</c>, <c>static</c> and aliases) and dotted names in code (absolute, <c>global::</c>, or
    /// partially qualified such as <c>Domain.Run.RunAggregate</c>) are checked. One violation per file and
    /// referenced namespace.
    /// </summary>
    public static IEnumerable<Violation> ClientDependency(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        foreach (ParsedSourceFile file in tree.FilesUnder(SourceTree.ClientRoot))
        {
            bool isCompositionRoot = string.Equals(file.RelativePath, SourceTree.CompositionRoot, StringComparison.Ordinal);
            var found = new SortedDictionary<string, int>(StringComparer.Ordinal);
            foreach ((string target, int line) in ResolvedReferences(tree, file))
            {
                AddIfForbidden(found, target, line, isCompositionRoot);
            }

            foreach ((string ns, int line) in found)
            {
                yield return new Violation(RuleNames.ClientDependency, file.RelativePath, ns, $"Client references {ns}", line);
            }
        }
    }

    /// <summary>
    /// The namespaces <paramref name="file"/> names: each using directive's target (resolved to the longest
    /// declared namespace it starts with) and each dotted name in code that resolves to a namespace.
    /// </summary>
    private static IEnumerable<(string Target, int Line)> ResolvedReferences(SourceTree tree, ParsedSourceFile file)
    {
        string fileNamespace = file.Namespaces.FirstOrDefault() ?? string.Empty;
        foreach (UsingDirective directive in file.Usings)
        {
            yield return (tree.Namespaces.ResolveAbsolute(directive.Target) ?? directive.Target, directive.Line);
        }

        foreach (QualifiedReference reference in file.QualifiedReferences)
        {
            string? target = tree.Namespaces.ResolveInCode(reference.Name, fileNamespace) ??
                             UndeclaredAstralBreachNamespace(reference.Name);
            if (target is not null)
            {
                yield return (target, reference.Line);
            }
        }
    }

    private static void AddIfForbidden(SortedDictionary<string, int> found, string target, int line, bool isCompositionRoot)
    {
        if (!target.StartsWith("AstralBreach.", StringComparison.Ordinal) ||
            ClientAllowed.Any(allowed => NamespaceIndex.IsSameOrChild(target, allowed)) ||
            (isCompositionRoot && NamespaceIndex.IsSameOrChild(target, Infrastructure)))
        {
            return;
        }

        found.TryAdd(target, line);
    }

    /// <summary>An absolute <c>AstralBreach.X.Y...</c> name that matches no declared namespace keeps its first three segments.</summary>
    private static string? UndeclaredAstralBreachNamespace(string name)
    {
        if (!name.StartsWith("AstralBreach.", StringComparison.Ordinal))
        {
            return null;
        }

        string[] segments = name.Split('.');
        return string.Join('.', segments.Take(Math.Min(3, segments.Length)));
    }
}
