using System.Collections.Immutable;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// The Domain module order of docs/ARCHITECTURE.md §1.2. A namespace's module is its first segment after
/// <c>AstralBreach.Domain</c>, so <c>Combat.Abilities</c> belongs to <c>Combat</c>. A module may reference
/// only modules to its left; references inside one module are left to <see cref="CycleRules"/>.
/// </summary>
internal static class DomainModuleRules
{
    private const string DomainNamespace = "AstralBreach.Domain";

    /// <summary>Left to right. Adding a module means changing this list and §1.2 together.</summary>
    public static readonly ImmutableArray<string> Order =
        ["Primitives", "Content", "Events", "Spatial", "Deck", "Combat", "Battle", "Run", "Meta"];

    /// <summary>
    /// One violation per Domain file and module it references to its right (keyed by the file), and one per
    /// module declared in the Domain project that is not in <see cref="Order"/> (keyed by the Domain root). References to or from an unknown
    /// module are not ordered; the unknown module is already reported.
    /// </summary>
    public static IEnumerable<Violation> DomainModuleOrder(SourceTree tree)
    {
        var graph = new DomainNamespaceGraph(tree);
        IEnumerable<string> declared = tree.FilesUnder(SourceTree.DomainRoot).SelectMany(f => f.Namespaces)
            .Where(ns => NamespaceIndex.IsSameOrChild(ns, DomainNamespace)).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);
        foreach (IGrouping<string, string> unknown in declared.GroupBy(ModuleOf, StringComparer.Ordinal).Where(g => Rank(g.Key) < 0))
        {
            string namespaces = string.Join(", ", unknown.Select(DomainNamespaceGraph.ShortName));
            yield return new Violation(
                RuleNames.DomainModuleOrder,
                CycleRules.GraphPath,
                $"{unknown.Key} (unknown module)",
                $"module {unknown.Key} ({namespaces}) is not in the §1.2 order: {string.Join(" <- ", Order)}");
        }

        var backEdges = graph.References
            .Where(r => Rank(ModuleOf(r.From)) >= 0 && Rank(ModuleOf(r.To)) > Rank(ModuleOf(r.From)))
            .GroupBy(r => (r.Path, From: ModuleOf(r.From), To: ModuleOf(r.To)));
        foreach (var edge in backEdges)
        {
            yield return new Violation(
                RuleNames.DomainModuleOrder,
                edge.Key.Path,
                $"{edge.Key.From} -> {edge.Key.To}",
                $"{edge.Key.From} may not reference {edge.Key.To}, which is to its right: {edge.First().Evidence}");
        }
    }

    /// <summary>The module of a Domain namespace; the Domain root itself is <c>(Domain)</c>, which is not a module.</summary>
    public static string ModuleOf(string domainNamespace) => DomainNamespaceGraph.ShortName(domainNamespace).Split('.')[0];

    private static int Rank(string module) => Order.IndexOf(module);
}
