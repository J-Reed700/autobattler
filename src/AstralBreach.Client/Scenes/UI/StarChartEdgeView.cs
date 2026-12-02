using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Pure presentation DTO for a single Act Star-Chart star-lane connection.
/// </summary>
internal sealed class StarChartEdgeView
{
    public required MapNodeId FromId { get; init; }
    public required MapNodeId ToId { get; init; }
    public required bool IsTraversed { get; init; }
    public required bool IsImmediateReachable { get; init; }
    public required bool IsInLiveSubgraph { get; init; }
}
