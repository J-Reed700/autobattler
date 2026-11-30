namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>The Domain namespace graph must be acyclic. Every elementary cycle is reported with its full path.</summary>
internal static class CycleRules
{
    /// <summary>Guards against a pathological graph exploding the enumeration; far above any real Domain.</summary>
    private const int MaxCycles = 20_000;

    public const string GraphPath = "src/AstralBreach.Domain";

    public static IEnumerable<Violation> DomainNamespaceCycles(SourceTree tree)
    {
        var graph = new DomainNamespaceGraph(tree);
        foreach (IReadOnlyList<string> cycle in FindElementaryCycles(graph))
        {
            string path = string.Join(" -> ", cycle.Append(cycle[0]).Select(DomainNamespaceGraph.ShortName));
            string evidence = string.Join("; ", cycle.Select((node, i) => graph.EdgesFrom(node)[cycle[(i + 1) % cycle.Count]]));
            yield return new Violation(RuleNames.DomainNamespaceCycle, GraphPath, path, evidence);
        }
    }

    /// <summary>
    /// Enumerates elementary cycles: for each start node s (in ordinal order) a DFS over nodes ordered
    /// after s finds every simple path back to s. Each cycle is therefore found exactly once, rotated to
    /// begin at its ordinal-smallest node, which also makes its baseline key canonical.
    /// </summary>
    internal static List<IReadOnlyList<string>> FindElementaryCycles(DomainNamespaceGraph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        var order = graph.Nodes.Select((n, i) => (n, i)).ToDictionary(p => p.n, p => p.i, StringComparer.Ordinal);
        var cycles = new List<IReadOnlyList<string>>();
        foreach (string start in graph.Nodes)
        {
            var path = new List<string> { start };
            var onPath = new HashSet<string>(StringComparer.Ordinal) { start };
            Extend(graph, order, start, path, onPath, cycles);
        }

        return cycles;
    }

    private static void Extend(
        DomainNamespaceGraph graph,
        Dictionary<string, int> order,
        string start,
        List<string> path,
        HashSet<string> onPath,
        List<IReadOnlyList<string>> cycles)
    {
        foreach (string next in graph.EdgesFrom(path[^1]).Keys)
        {
            if (string.Equals(next, start, StringComparison.Ordinal))
            {
                cycles.Add([.. path]);
                if (cycles.Count > MaxCycles)
                {
                    throw new InvalidOperationException($"More than {MaxCycles} Domain namespace cycles; enumeration aborted.");
                }
            }
            else if (order[next] > order[start] && onPath.Add(next))
            {
                path.Add(next);
                Extend(graph, order, start, path, onPath, cycles);
                path.RemoveAt(path.Count - 1);
                onPath.Remove(next);
            }
        }
    }
}
