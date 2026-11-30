using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Gives every draft node its type, floor by floor, updating each node's pacing as it goes: skirmishes on the first
/// floor, a skirmish or now and then a shrine on the second, constrained rolls on the rolled floors around the vault
/// floor, forges before the boss, and the boss. A floor's nodes are typed in a shuffled order, so no lane is favored.
/// Any budget the rolls left short is then repaired.
/// </summary>
internal static class NodeTypeAssigner
{
    private const double SecondFloorShrineChance = 0.28;

    public static void Assign(MapDraft draft, DeterministicRng rng)
    {
        var tally = new SpecialNodeTally();
        AssignFixedFloor(draft, FloorRoleConstraintRule.StartFloor, MapNodeType.Skirmish);
        foreach (MapDraftNode node in Shuffled(draft.Floor(FloorRoleConstraintRule.SkirmishOrShrineFloor), rng))
        {
            Apply(node, SecondFloorType(node, tally, rng), tally);
        }

        for (int floor = RolledFloors.First; floor <= RolledFloors.Last; floor++)
        {
            AssignRolledFloor(draft, floor, tally, rng);
        }

        AssignFixedFloor(draft, ActMapLayout.PreBossForgeFloor, MapNodeType.ForgeCamp);
        AssignFixedFloor(draft, ActMapLayout.BossFloor, MapNodeType.Boss);
        BudgetRepair.Repair(draft, tally, rng);
    }

    /// <summary>The vault floor is fixed; any other is rolled.</summary>
    private static void AssignRolledFloor(MapDraft draft, int floor, SpecialNodeTally tally, DeterministicRng rng)
    {
        if (floor == ActMapLayout.MidActVaultFloor)
        {
            AssignFixedFloor(draft, floor, MapNodeType.TreasureVault);
            return;
        }

        foreach (MapDraftNode node in Shuffled(draft.Floor(floor), rng))
        {
            Apply(node, ConstrainedTypeRoll.Roll(node, tally, rng), tally);
        }
    }

    /// <summary>A fixed floor's rooms are no rolled rooms, so the budgets do not count them.</summary>
    private static void AssignFixedFloor(MapDraft draft, int floor, MapNodeType type)
    {
        foreach (MapDraftNode node in draft.Floor(floor))
        {
            node.Assign(type);
            node.UpdatePacing();
        }
    }

    /// <summary>The draw is taken only when a shrine may stand on the node.</summary>
    private static MapNodeType SecondFloorType(MapDraftNode node, SpecialNodeTally tally, DeterministicRng rng)
    {
        bool shrineFits = tally.HasRoomFor(MapNodeType.AnomalyShrine) && !node.WouldMirrorSiblings(MapNodeType.AnomalyShrine);
        return shrineFits && rng.NextDouble() < SecondFloorShrineChance ? MapNodeType.AnomalyShrine : MapNodeType.Skirmish;
    }

    private static void Apply(MapDraftNode node, MapNodeType type, SpecialNodeTally tally)
    {
        node.Assign(type);
        tally.Add(type);
        node.UpdatePacing();
    }

    private static List<MapDraftNode> Shuffled(IReadOnlyList<MapDraftNode> nodes, DeterministicRng rng)
    {
        List<MapDraftNode> order = [.. nodes];
        rng.Shuffle(order);
        return order;
    }
}
