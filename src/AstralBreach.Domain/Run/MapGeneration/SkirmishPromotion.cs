using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Turns one skirmish in a span of floors into a special room, trying the skirmishes that could take it in a shuffled
/// order and keeping the first that leaves every path to the boss within its limits. The vault floor holds no
/// skirmish to promote. A promotion that no skirmish can take changes nothing.
/// </summary>
internal static class SkirmishPromotion
{
    public static void PromoteOne(MapDraft draft, MapNodeType specialType, FloorSpan span, SpecialNodeTally tally, DeterministicRng rng)
    {
        List<MapDraftNode> candidates = [.. Candidates(draft, specialType, span)];
        rng.Shuffle(candidates);
        foreach (MapDraftNode candidate in candidates)
        {
            candidate.Assign(specialType);
            draft.RecomputePacing();
            if (draft.Boss.Pacing.KeepsPathLimits)
            {
                tally.Add(specialType);
                return;
            }

            candidate.Assign(MapNodeType.Skirmish);
        }

        draft.RecomputePacing();
    }

    /// <summary>A skirmish that neither follows nor leads to the type, and would not leave a parent offering only it.</summary>
    private static IEnumerable<MapDraftNode> Candidates(MapDraft draft, MapNodeType specialType, FloorSpan span) =>
        draft.NodesOn(span).Where(node => node.Type == MapNodeType.Skirmish
            && !node.HasParentOfType(specialType)
            && !node.HasChildOfType(specialType)
            && !node.WouldMirrorSiblings(specialType));
}
