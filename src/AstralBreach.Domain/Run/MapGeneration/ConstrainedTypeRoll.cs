using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Rolls a rolled floor's node among the types it may take: a skirmish always, an elite from the first elite floor, and
/// a room only while every path through the node can still reach its battles. Each special type must keep within the
/// act's budget, never follow a parent of its own type and never leave a parent offering only that type; shrines and
/// markets also keep within the per-path limits, and forges stay off the floor before the pre-boss forges.
/// </summary>
internal static class ConstrainedTypeRoll
{
    public static MapNodeType Roll(MapDraftNode node, SpecialNodeTally tally, DeterministicRng rng) =>
        WeightedDraw.PickByFraction(
            [.. Candidates(node, tally).Select(type => new Weighted<MapNodeType>(type, MapNodeWeights.For(type, node.Floor)))],
            rng);

    private static IEnumerable<MapNodeType> Candidates(MapDraftNode node, SpecialNodeTally tally)
    {
        yield return MapNodeType.Skirmish;
        if (node.Floor >= FloorRoleConstraintRule.FirstEliteFloor && Fits(node, MapNodeType.Elite, tally))
        {
            yield return MapNodeType.Elite;
        }

        if (MustBeBattle(node))
        {
            yield break;
        }

        if (Fits(node, MapNodeType.AnomalyShrine, tally) && !node.PathsIn.Counting(MapNodeType.AnomalyShrine).HasTooManyShrines)
        {
            yield return MapNodeType.AnomalyShrine;
        }

        if (Fits(node, MapNodeType.VoidMarket, tally) && !node.PathsIn.Counting(MapNodeType.VoidMarket).HasTooManyMarkets)
        {
            yield return MapNodeType.VoidMarket;
        }

        if (node.Floor != RolledFloors.Last && Fits(node, MapNodeType.ForgeCamp, tally))
        {
            yield return MapNodeType.ForgeCamp;
        }

        if (Fits(node, MapNodeType.ArmoryRelay, tally))
        {
            yield return MapNodeType.ArmoryRelay;
        }
    }

    /// <summary>Whether the paths into the node, with a battle on each late floor still ahead, would fall short of their battles without one here.</summary>
    private static bool MustBeBattle(MapDraftNode node) =>
        node.PathsIn.MinCombats + RolledFloors.LateFloorsAfter(node.Floor) < PathPacingConstraintRule.MinCombatsPerPath;

    private static bool Fits(MapDraftNode node, MapNodeType specialType, SpecialNodeTally tally) =>
        tally.HasRoomFor(specialType) && !node.HasParentOfType(specialType) && !node.WouldMirrorSiblings(specialType);
}
