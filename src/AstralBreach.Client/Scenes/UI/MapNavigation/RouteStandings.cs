using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// Where the nodes and lanes of an act map stand on the commander's route: visited, the commander's own, enterable next,
/// and still reached by a path from the commander.
/// </summary>
internal sealed class RouteStandings
{
    private readonly MapNodeId? _current;
    private readonly HashSet<MapNodeId> _visited;
    private readonly HashSet<MapNodeId> _reachable;
    private readonly HashSet<MapNodeId> _live;

    /// <summary>The standings on <paramref name="map"/>'s route.</summary>
    public RouteStandings(ActMapSnapshot map)
    {
        ArgumentNullException.ThrowIfNull(map);
        _current = map.Route.CurrentNodeId;
        _visited = [.. map.Route.VisitedNodeIds];
        _reachable = [.. map.Route.ReachableNodeIds];
        _live = LiveSubgraph.Of(map, _current, _reachable);
    }

    /// <summary>Where <paramref name="node"/> stands.</summary>
    public ChartNodeStanding Of(MapNodeId node) =>
        new(_visited.Contains(node), _current == node, _reachable.Contains(node), _live.Contains(node));

    /// <summary>The lane from <paramref name="from"/> to <paramref name="to"/>, and where it stands.</summary>
    public StarChartEdgeView Lane(MapNodeId from, MapNodeId to) => new()
    {
        FromId = from,
        ToId = to,
        IsTraversed = _visited.Contains(from) && _visited.Contains(to),
        IsImmediateReachable = _current == from && _reachable.Contains(to),
        IsInLiveSubgraph = _live.Contains(from) && _live.Contains(to),
    };
}
