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

        CheckNoBossBeforeItsFloor(map, violations);
        CheckStartFloor(map, violations);
        CheckSkirmishOrShrineFloor(map, violations);
        CheckNoEliteBeforeItsFloor(map, violations);
        CheckFixedFloor(map, ActMapLayout.MidActVaultFloor, MapNodeType.TreasureVault, violations);
        CheckNoForgeBeforePreBossForges(map, violations);
        CheckFixedFloor(map, ActMapLayout.PreBossForgeFloor, MapNodeType.ForgeCamp, violations);
        CheckBossFloor(map, violations);
    }

    private void CheckNoBossBeforeItsFloor(ActMap map, List<ActMapRuleViolation> violations)
    {
        for (int floor = 0; floor < ActMapLayout.BossFloor; floor++)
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

    private void CheckBossFloor(ActMap map, List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> bossNodes = map.GetFloorNodes(ActMapLayout.BossFloor);
        if (bossNodes.Count != 1)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {ActMapLayout.BossFloor} must contain a single Boss node, found {bossNodes.Count} nodes."));
        }
        else if (bossNodes[0].NodeType != MapNodeType.Boss || bossNodes[0].Id != map.BossNodeId)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {ActMapLayout.BossFloor} node {bossNodes[0].Id} must be the Boss node ({map.BossNodeId}), found {bossNodes[0].NodeType}."));
        }
    }
}
