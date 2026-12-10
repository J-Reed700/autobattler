using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Enforces per-floor node role restrictions across the 12-floor Act structure.
/// </summary>
public sealed class FloorRoleConstraintRule : IActMapRule
{
    /// <summary>The floor every path starts on, which holds only skirmishes.</summary>
    public const int StartFloor = 0;

    public const int MinStartSkirmishes = 3;

    /// <summary>The floor after the start, which holds only skirmishes and shrines.</summary>
    public const int SkirmishOrShrineFloor = 1;

    /// <summary>The first floor an elite may stand on.</summary>
    public const int FirstEliteFloor = 3;

    public string Name => "FloorRoleConstraint";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        ActMapShape shape = ActMapLayout.ForAct(map.ActNumber).Shape;
        switch (shape)
        {
            case ActMapShape.RolledStarChart:
                ValidateStarChart(map, violations);
                break;
            case ActMapShape.MythicGauntlet:
                ValidateMythicBreach(map, violations);
                break;
            case ActMapShape.VoidAscent:
                ValidateVoidDimension(map, violations);
                break;
            default:
                throw new InvalidOperationException($"Undefined act map shape {shape}.");
        }
    }

    private void ValidateStarChart(ActMap map, List<ActMapRuleViolation> violations)
    {
        CheckNoBossBeforeItsFloor(map, ActMapLayout.BossFloor, violations);
        CheckStartFloor(map, violations);
        CheckSkirmishOrShrineFloor(map, violations);
        CheckNoEliteBeforeItsFloor(map, violations);
        CheckFixedFloor(map, ActMapLayout.MidActVaultFloor, MapNodeType.TreasureVault, violations);
        CheckNoForgeBeforePreBossForges(map, violations);
        CheckFixedFloor(map, ActMapLayout.PreBossForgeFloor, MapNodeType.ForgeCamp, violations);
        CheckBossFloor(map, ActMapLayout.BossFloor, violations);
    }

    private void ValidateMythicBreach(ActMap map, List<ActMapRuleViolation> violations)
    {
        CheckNoBossBeforeItsFloor(map, ActMapLayout.MythicBossFloor, violations);
        CheckMythicPrepFloor(map, violations);
        CheckMythicVanguardFloor(map, violations);
        CheckBossFloor(map, ActMapLayout.MythicBossFloor, violations);
    }

    private void CheckMythicPrepFloor(ActMap map, List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> prepNodes = map.GetFloorNodes(ActMapLayout.MythicPrepFloor);
        bool hasForge = prepNodes.Count(static node => node.NodeType == MapNodeType.ForgeCamp) == 1;
        bool hasMarket = prepNodes.Count(static node => node.NodeType == MapNodeType.VoidMarket) == 1;
        if (prepNodes.Count != 2 || !hasForge || !hasMarket)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {ActMapLayout.MythicPrepFloor} of the Mythic Breach must hold one ForgeCamp and one VoidMarket."));
        }
    }

    private void CheckMythicVanguardFloor(ActMap map, List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> vanguard = map.GetFloorNodes(ActMapLayout.MythicVanguardFloor);
        if (vanguard.Count != 1 || vanguard[0].NodeType != MapNodeType.Elite)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {ActMapLayout.MythicVanguardFloor} of the Mythic Breach must hold a single Elite node."));
        }
    }

    private void ValidateVoidDimension(ActMap map, List<ActMapRuleViolation> violations)
    {
        CheckNoBossBeforeItsFloor(map, ActMapLayout.VoidBossFloor, violations);
        CheckVoidPairFloor(map, ActMapLayout.VoidPrepFloor, MapNodeType.ForgeCamp, MapNodeType.VoidMarket, violations);
        CheckVoidSkirmishFloor(map, violations);
        CheckVoidTripleFloor(map, ActMapLayout.VoidRiftFloor, MapNodeType.Skirmish, MapNodeType.Elite, MapNodeType.AnomalyShrine, violations);
        CheckVoidTripleFloor(map, ActMapLayout.VoidVaultFloor, MapNodeType.TreasureVault, MapNodeType.VoidMarket, MapNodeType.ForgeCamp, violations);
        CheckVoidVanguardFloor(map, violations);
        CheckBossFloor(map, ActMapLayout.VoidBossFloor, violations);
    }

    private void CheckVoidPairFloor(ActMap map, int floor, MapNodeType first, MapNodeType second, List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> nodes = map.GetFloorNodes(floor);
        bool hasFirst = nodes.Count(node => node.NodeType == first) == 1;
        bool hasSecond = nodes.Count(node => node.NodeType == second) == 1;
        if (nodes.Count != 2 || !hasFirst || !hasSecond)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {floor} of the Void Dimension must hold one {first} and one {second}."));
        }
    }

    private void CheckVoidSkirmishFloor(ActMap map, List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> nodes = map.GetFloorNodes(ActMapLayout.VoidSkirmishFloor);
        if (nodes.Count != 2 || nodes.Any(static node => node.NodeType != MapNodeType.Skirmish))
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {ActMapLayout.VoidSkirmishFloor} of the Void Dimension must hold two Skirmish nodes."));
        }
    }

    private void CheckVoidTripleFloor(
        ActMap map,
        int floor,
        MapNodeType first,
        MapNodeType second,
        MapNodeType third,
        List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> nodes = map.GetFloorNodes(floor);
        bool hasFirst = nodes.Count(node => node.NodeType == first) == 1;
        bool hasSecond = nodes.Count(node => node.NodeType == second) == 1;
        bool hasThird = nodes.Count(node => node.NodeType == third) == 1;
        if (nodes.Count != 3 || !hasFirst || !hasSecond || !hasThird)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {floor} of the Void Dimension must hold one {first}, one {second}, and one {third}."));
        }
    }

    private void CheckVoidVanguardFloor(ActMap map, List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> vanguard = map.GetFloorNodes(ActMapLayout.VoidVanguardFloor);
        if (vanguard.Count != 1 || vanguard[0].NodeType != MapNodeType.Elite)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {ActMapLayout.VoidVanguardFloor} of the Void Dimension must hold a single Elite node."));
        }
    }

    private void CheckNoBossBeforeItsFloor(ActMap map, int bossFloor, List<ActMapRuleViolation> violations)
    {
        for (int floor = 0; floor < bossFloor; floor++)
        {
            foreach (MapNode node in map.GetFloorNodes(floor).Where(static node => node.NodeType == MapNodeType.Boss))
            {
                violations.Add(new ActMapRuleViolation(Name, $"Boss node {node.Id} cannot appear on floor {floor}."));
            }
        }
    }

    private void CheckStartFloor(ActMap map, List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> starts = map.GetFloorNodes(StartFloor);
        if (starts.Count < MinStartSkirmishes)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {StartFloor} must contain at least {MinStartSkirmishes} Skirmish nodes, found {starts.Count}."));
        }

        foreach (MapNode node in starts.Where(static node => node.NodeType != MapNodeType.Skirmish))
        {
            violations.Add(new ActMapRuleViolation(Name, $"Floor {StartFloor} node {node.Id} must be Skirmish, found {node.NodeType}."));
        }
    }

    private void CheckSkirmishOrShrineFloor(ActMap map, List<ActMapRuleViolation> violations)
    {
        IEnumerable<MapNode> misplaced = map.GetFloorNodes(SkirmishOrShrineFloor)
            .Where(static node => node.NodeType is not (MapNodeType.Skirmish or MapNodeType.AnomalyShrine));
        foreach (MapNode node in misplaced)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {SkirmishOrShrineFloor} node {node.Id} must be Skirmish or AnomalyShrine, found {node.NodeType}."));
        }
    }

    /// <summary>
    /// Only the floor just before <see cref="FirstEliteFloor"/> is checked here: the two before it already allow no
    /// elite.
    /// </summary>
    private void CheckNoEliteBeforeItsFloor(ActMap map, List<ActMapRuleViolation> violations)
    {
        const int floor = FirstEliteFloor - 1;
        foreach (MapNode node in map.GetFloorNodes(floor).Where(static node => node.NodeType == MapNodeType.Elite))
        {
            violations.Add(new ActMapRuleViolation(Name, $"Floor {floor} node {node.Id} cannot be Elite."));
        }
    }

    private void CheckNoForgeBeforePreBossForges(ActMap map, List<ActMapRuleViolation> violations)
    {
        const int floor = ActMapLayout.PreBossForgeFloor - 1;
        foreach (MapNode node in map.GetFloorNodes(floor).Where(static node => node.NodeType == MapNodeType.ForgeCamp))
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {floor} node {node.Id} cannot be ForgeCamp before Floor {ActMapLayout.PreBossForgeFloor} pre-boss ForgeCamps."));
        }
    }

    /// <summary>A floor given over to one type holds at least one node, and only nodes of that type.</summary>
    private void CheckFixedFloor(ActMap map, int floor, MapNodeType type, List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> nodes = map.GetFloorNodes(floor);
        if (nodes.Count == 0)
        {
            violations.Add(new ActMapRuleViolation(Name, $"Floor {floor} must contain at least one {type} node."));
        }

        foreach (MapNode node in nodes.Where(node => node.NodeType != type))
        {
            violations.Add(new ActMapRuleViolation(Name, $"Floor {floor} node {node.Id} must be {type}, found {node.NodeType}."));
        }
    }

    private void CheckBossFloor(ActMap map, int bossFloor, List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> bossNodes = map.GetFloorNodes(bossFloor);
        if (bossNodes.Count != 1)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {bossFloor} must contain a single Boss node, found {bossNodes.Count} nodes."));
        }
        else if (bossNodes[0].NodeType != MapNodeType.Boss || bossNodes[0].Id != map.BossNodeId)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {bossFloor} node {bossNodes[0].Id} must be the Boss node ({map.BossNodeId}), found {bossNodes[0].NodeType}."));
        }
    }
}
