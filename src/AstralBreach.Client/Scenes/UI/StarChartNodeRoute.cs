using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>Traversal status and outgoing edges for a star-chart node.</summary>
internal sealed record StarChartNodeRoute(
    bool IsVisited,
    bool IsCurrent,
    bool IsReachable,
    bool IsInLiveSubgraph,
    IReadOnlyList<MapNodeId> NextNodeIds);
