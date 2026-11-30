using System.Collections.Immutable;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>A map being generated: its nodes floor by floor, each floor in lane order, the boss alone on the last.</summary>
internal sealed class MapDraft(ImmutableArray<ImmutableArray<MapDraftNode>> floors)
{
    public MapDraftNode Boss => floors[ActMapLayout.BossFloor][0];

    /// <summary>Every node, floor by floor.</summary>
    public IEnumerable<MapDraftNode> Nodes => floors.SelectMany(static floor => floor);

    public IReadOnlyList<MapDraftNode> Floor(int floor) => floors[floor];

    public IEnumerable<MapDraftNode> NodesOn(FloorSpan span) => span.Floors().SelectMany(Floor);

    public MapDraftNode At(int floor, int lane) => floors[floor].Single(node => node.Lane == lane);

    /// <summary>Brings every node's pacing up to date with the types as they now stand.</summary>
    public void RecomputePacing()
    {
        foreach (MapDraftNode node in Nodes)
        {
            node.UpdatePacing();
        }
    }

    /// <summary>Every node above the first floor is reached, and every node below the boss leads on.</summary>
    public void VerifyLinked()
    {
        foreach (MapDraftNode node in Nodes)
        {
            if (node.Floor > 0 && node.Parents.Count == 0)
            {
                throw new InvalidOperationException($"Map node {node.Id} on floor {node.Floor} has no incoming edges.");
            }

            if (node.Floor < ActMapLayout.BossFloor && node.Children.Count == 0)
            {
                throw new InvalidOperationException($"Map node {node.Id} on floor {node.Floor} has no outgoing edges.");
            }
        }
    }
}
