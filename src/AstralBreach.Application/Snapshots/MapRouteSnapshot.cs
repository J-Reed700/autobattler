using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// Where the run is on the act map: the node it is on (none before the first pick), the nodes it has visited,
/// and the nodes it may travel to next (empty unless the run is choosing its next node).
/// </summary>
public sealed record MapRouteSnapshot(
    MapNodeId? CurrentNodeId,
    IReadOnlyList<MapNodeId> VisitedNodeIds,
    IReadOnlyList<MapNodeId> ReachableNodeIds);
