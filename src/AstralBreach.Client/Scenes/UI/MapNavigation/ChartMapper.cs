using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// Turns the run's act map into the star chart: each node with its standing on the commander's route, its dossier and its
/// squad, the lanes between the nodes, the floors the folio marks, and where the commander's pin stands.
/// </summary>
internal static class ChartMapper
{
    /// <summary>The star chart of the run <paramref name="source"/> holds.</summary>
    public static ChartModel Map(ActMapSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        RunSnapshot run = source.Run;
        var route = new RouteStandings(run.Map);
        return new ChartModel(
            run.Map,
            run.Progress.ActNumber,
            [.. run.Map.Nodes.Select(node => Node(node, route.Of(node.Id), source))],
            [.. run.Map.Nodes.SelectMany(node => node.NextNodeIds.Select(next => route.Lane(node.Id, next)))],
            Floors(run.Map),
            unchecked((int)(run.Settings.Seed & 0x7FFFFFFFUL)),
            new ChartPin(run.Commander.Definition.UnitDefId, run.Map.Route.CurrentNodeId));
    }

    private static ChartNodeModel Node(MapNodeSnapshot node, ChartNodeStanding standing, ActMapSource source)
    {
        ChartNodeStatus status = Status(standing);
        return new ChartNodeModel(
            node,
            standing,
            SectorPreviewMapper.Map(node, source),
            status,
            StatusText(status),
            SquadMapper.Map(node, source.Catalog));
    }

    private static ChartNodeStatus Status(ChartNodeStanding standing) =>
        standing.IsReachable ? ChartNodeStatus.Enterable
        : standing.IsCurrent ? ChartNodeStatus.Current
        : standing.IsVisited ? ChartNodeStatus.Cleared
        : ChartNodeStatus.Locked;

    private static string StatusText(ChartNodeStatus status) => status switch
    {
        ChartNodeStatus.Enterable => "ENTER SECTOR →",
        ChartNodeStatus.Current => "CURRENT POSITION",
        ChartNodeStatus.Cleared => "CLEARED ✓",
        ChartNodeStatus.Locked => "LOCKED",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Not a node status."),
    };

    private static ChartFloors Floors(ActMapSnapshot map)
    {
        int current = map.Route.CurrentNodeId.HasValue && map.TryGetNode(map.Route.CurrentNodeId.Value) is { } node ? node.Placement.Floor : -1;
        HashSet<int> reachable = [];
        foreach (MapNodeId id in map.Route.ReachableNodeIds)
        {
            if (map.TryGetNode(id) is { } next)
            {
                reachable.Add(next.Placement.Floor);
            }
        }

        return new ChartFloors(current, reachable);
    }
}
