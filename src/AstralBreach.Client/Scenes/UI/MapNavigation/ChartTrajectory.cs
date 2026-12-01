using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The paths a hovered node opens, which the lanes and medallions preview.</summary>
/// <param name="Nodes">The hovered node and every node a lane leads to from it.</param>
/// <param name="Lanes">The lanes between those nodes, and the commander's lane to the hovered node when it can enter it next.</param>
internal sealed record ChartTrajectory(HashSet<MapNodeId> Nodes, HashSet<(MapNodeId From, MapNodeId To)> Lanes);
