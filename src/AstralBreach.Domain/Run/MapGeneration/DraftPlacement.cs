using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Turns carved routes into draft nodes: one for each lane a walk passed, numbered floor by floor and lane by lane, each
/// strayed a little from its grid point, and the boss centered on the last floor without stray. The walks' steps become
/// the links, and every pre-boss forge links to the boss.
/// </summary>
internal static class DraftPlacement
{
    private const int BossLane = 2;
    private const int FirstNodeId = 1;

    public static MapDraft Place(CarvedRoutes routes, DeterministicRng rng)
    {
        ImmutableArray<ImmutableArray<MapDraftNode>>.Builder floors =
            ImmutableArray.CreateBuilder<ImmutableArray<MapDraftNode>>(ActMapLayout.TotalFloors);
        int nextId = FirstNodeId;
        for (int floor = 0; floor <= ActMapLayout.PreBossForgeFloor; floor++)
        {
            ImmutableArray<MapDraftNode> placed = PlaceFloor(routes, floor, nextId, rng);
            floors.Add(placed);
            nextId += placed.Length;
        }

        floors.Add([new MapDraftNode(new MapNodeId(nextId), ActMapLayout.BossFloor, BossLane, jitterX: 0.0f, jitterY: 0.0f)]);
        var draft = new MapDraft(floors.MoveToImmutable());
        Link(draft, routes);
        return draft;
    }

    private static ImmutableArray<MapDraftNode> PlaceFloor(CarvedRoutes routes, int floor, int firstId, DeterministicRng rng)
    {
        ImmutableArray<MapDraftNode>.Builder nodes = ImmutableArray.CreateBuilder<MapDraftNode>();
        for (int lane = 0; lane < ActMapLayout.LanesPerFloor; lane++)
        {
            if (routes.Visits(floor, lane))
            {
                float jitterX = Stray(MapNodeJitter.MaxX, rng);
                float jitterY = Stray(MapNodeJitter.MaxY, rng);
                nodes.Add(new MapDraftNode(new MapNodeId(firstId + nodes.Count), floor, lane, jitterX, jitterY));
            }
        }

        return nodes.ToImmutable();
    }

    /// <summary>A stray drawn evenly from <c>-max</c> up to <c>max</c>.</summary>
    private static float Stray(double max, DeterministicRng rng) => (float)(((rng.NextDouble() * 2.0) - 1.0) * max);

    private static void Link(MapDraft draft, CarvedRoutes routes)
    {
        for (int floor = 0; floor < ActMapLayout.PreBossForgeFloor; floor++)
        {
            foreach (LaneStep step in routes.StepsFrom(floor))
            {
                draft.At(floor, step.From).LinkTo(draft.At(floor + 1, step.To));
            }
        }

        foreach (MapDraftNode forge in draft.Floor(ActMapLayout.PreBossForgeFloor))
        {
            forge.LinkTo(draft.Boss);
        }
    }
}
