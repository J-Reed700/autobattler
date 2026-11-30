using System.Collections.Immutable;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>Layer boundaries checked from source text: Domain/Application purity and Client references.</summary>
internal static class LayerRules
{
    private static readonly ImmutableArray<string> ClientAllowed =
    [
        "AstralBreach.Application",
        "AstralBreach.Domain.Primitives",
        "AstralBreach.Domain.Content",
        "AstralBreach.Domain.Events",
        "AstralBreach.Client",
    ];

    private const string Infrastructure = "AstralBreach.Infrastructure";

    /// <summary>
    /// Domain and Application must not reference Godot or System.IO through using directives or qualified
    /// names. Unqualified System.IO types are not looked for: both projects remove the implicit
    /// <c>System.IO</c> (and <c>System.Net.Http</c>) global using in their csproj, so such a name only
    /// compiles with a using directive, which this rule sees.
    /// </summary>
    public static IEnumerable<Violation> LayerIo(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        IEnumerable<ParsedSourceFile> files = tree.FilesUnder(SourceTree.DomainRoot).Concat(tree.FilesUnder(SourceTree.ApplicationRoot));
        foreach (ParsedSourceFile file in files)
        {
            var found = new SortedDictionary<string, int>(StringComparer.Ordinal);
            foreach ((string name, int line) in ReferencedNames(file))
            {
                string? forbidden = ForbiddenIoNamespace(name);
                if (forbidden is not null)
                {
                    found.TryAdd(forbidden, line);
                }
            }

            foreach ((string what, int line) in found)
            {
                yield return new Violation(RuleNames.LayerIo, file.RelativePath, what, $"{what} referenced from a pure layer", line);
            }
        }
    }

    /// <summary>
    /// The Client may reference the Application layer, the published-language Domain namespaces and itself;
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
            string fileNamespace = file.Namespaces.FirstOrDefault() ?? string.Empty;
            var found = new SortedDictionary<string, int>(StringComparer.Ordinal);
            foreach (UsingDirective directive in file.Usings)
            {
                string target = tree.Namespaces.ResolveAbsolute(directive.Target) ?? directive.Target;
                AddIfForbidden(found, target, directive.Line, isCompositionRoot);
            }

            foreach (QualifiedReference reference in file.QualifiedReferences)
            {
                string? target = tree.Namespaces.ResolveInCode(reference.Name, fileNamespace) ??
                                 UndeclaredAstralBreachNamespace(reference.Name);
                if (target is not null)
                {
                    AddIfForbidden(found, target, reference.Line, isCompositionRoot);
                }
            }

            foreach ((string ns, int line) in found)
            {
                yield return new Violation(RuleNames.ClientDependency, file.RelativePath, ns, $"Client references {ns}", line);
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

    private static IEnumerable<(string Name, int Line)> ReferencedNames(ParsedSourceFile file) =>
        file.Usings.Select(u => (u.Target, u.Line)).Concat(file.QualifiedReferences.Select(r => (r.Name, r.Line)));

    private static string? ForbiddenIoNamespace(string name)
    {
        if (NamespaceIndex.IsSameOrChild(name, "Godot"))
        {
            return "Godot";
        }

        return NamespaceIndex.IsSameOrChild(name, "System.IO") ? "System.IO" : null;
    }
}
