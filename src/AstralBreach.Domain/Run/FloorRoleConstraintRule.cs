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

    /// <summary>Opening floors that draw from the early skirmish pool when the act splits one out.</summary>
    public const int EarlySkirmishLastFloor = FirstEliteFloor - 1;

    private const string MythicRealm = "Mythic Breach";
    private const string VoidRealm = "Void Dimension";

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
        CheckDistinctFloorRoles(map, ActMapLayout.MythicPrepFloor, MythicRealm, [MapNodeType.ForgeCamp, MapNodeType.VoidMarket], violations);
        CheckVanguardFloor(map, ActMapLayout.MythicVanguardFloor, MythicRealm, violations);
        CheckBossFloor(map, ActMapLayout.MythicBossFloor, violations);
    }

    private void ValidateVoidDimension(ActMap map, List<ActMapRuleViolation> violations)
    {
        CheckNoBossBeforeItsFloor(map, ActMapLayout.VoidBossFloor, violations);
        CheckDistinctFloorRoles(map, ActMapLayout.VoidPrepFloor, VoidRealm, [MapNodeType.ForgeCamp, MapNodeType.VoidMarket], violations);
        CheckVoidSkirmishFloor(map, violations);
        CheckDistinctFloorRoles(map, ActMapLayout.VoidRiftFloor, VoidRealm, [MapNodeType.Skirmish, MapNodeType.Elite, MapNodeType.AnomalyShrine], violations);
        CheckDistinctFloorRoles(map, ActMapLayout.VoidVaultFloor, VoidRealm, [MapNodeType.TreasureVault, MapNodeType.VoidMarket, MapNodeType.ForgeCamp], violations);
        CheckVanguardFloor(map, ActMapLayout.VoidVanguardFloor, VoidRealm, violations);
        CheckBossFloor(map, ActMapLayout.VoidBossFloor, violations);
    }

    private void CheckVanguardFloor(ActMap map, int floor, string realm, List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> vanguard = map.GetFloorNodes(floor);
        if (vanguard.Count != 1 || vanguard[0].NodeType != MapNodeType.Elite)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {floor} of the {realm} must hold a single Elite node."));
        }
    }

    private void CheckDistinctFloorRoles(
        ActMap map,
        int floor,
        string realm,
        ReadOnlySpan<MapNodeType> expectedRoles,
        List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> nodes = map.GetFloorNodes(floor);
        bool matches = nodes.Count == expectedRoles.Length;
        for (int i = 0; matches && i < expectedRoles.Length; i++)
        {
            MapNodeType expected = expectedRoles[i];
            matches = nodes.Count(node => node.NodeType == expected) == 1;
        }

        if (!matches)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {floor} of the {realm} must hold {FormatDistinctRoles(expectedRoles)}."));
        }
    }

    private static string FormatDistinctRoles(ReadOnlySpan<MapNodeType> roles) => roles.Length switch
    {
        2 => $"one {roles[0]} and one {roles[1]}",
        3 => $"one {roles[0]}, one {roles[1]}, and one {roles[2]}",
        _ => throw new ArgumentOutOfRangeException(nameof(roles), roles.Length, "Distinct floor role check supports 2 or 3 roles.")
    };

    private void CheckVoidSkirmishFloor(ActMap map, List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> nodes = map.GetFloorNodes(ActMapLayout.VoidSkirmishFloor);
        if (nodes.Count != 2 || nodes.Any(static node => node.NodeType != MapNodeType.Skirmish))
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Floor {ActMapLayout.VoidSkirmishFloor} of the {VoidRealm} must hold two Skirmish nodes."));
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
