using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Enforces per-floor node role restrictions across the 12-floor Act structure.
/// </summary>
public sealed class FloorRoleConstraintRule : IActMapRule
{
    public string Name => "FloorRoleConstraint";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        int vaultFloor = ActMapGenerator.MidActVaultFloor;
        int preBossFloor = ActMapGenerator.PreBossForgeFloor;
        int bossFloor = ActMapGenerator.BossFloor;

        for (int f = 0; f < bossFloor; f++)
        {
            IReadOnlyList<MapNode> nodes = map.GetFloorNodes(f);
            for (int i = 0; i < nodes.Count; i++)
            {
                if (nodes[i].NodeType == MapNodeType.Boss)
                {
                    violations.Add(new ActMapRuleViolation(
                        Name,
                        $"Boss node {nodes[i].Id} cannot appear on floor {f}."));
                }
            }
        }

        IReadOnlyList<MapNode> floor0 = map.GetFloorNodes(0);
        if (floor0.Count < 3)
        {
            violations.Add(new ActMapRuleViolation(Name, $"Floor 0 must contain at least 3 Skirmish nodes, found {floor0.Count}."));
        }

        for (int i = 0; i < floor0.Count; i++)
        {
            if (floor0[i].NodeType != MapNodeType.Skirmish)
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Floor 0 node {floor0[i].Id} must be Skirmish, found {floor0[i].NodeType}."));
            }
        }

        IReadOnlyList<MapNode> floor1 = map.GetFloorNodes(1);
        for (int i = 0; i < floor1.Count; i++)
        {
            if (floor1[i].NodeType is not (MapNodeType.Skirmish or MapNodeType.AnomalyShrine))
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Floor 1 node {floor1[i].Id} must be Skirmish or AnomalyShrine, found {floor1[i].NodeType}."));
            }
        }

        IReadOnlyList<MapNode> floor2 = map.GetFloorNodes(2);
        for (int i = 0; i < floor2.Count; i++)
        {
            if (floor2[i].NodeType == MapNodeType.Elite)
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Floor 2 node {floor2[i].Id} cannot be Elite."));
            }
        }

        IReadOnlyList<MapNode> vaultNodes = map.GetFloorNodes(vaultFloor);
        if (vaultNodes.Count == 0)
        {
            violations.Add(new ActMapRuleViolation(Name, $"Floor {vaultFloor} must contain at least one TreasureVault node."));
        }
        else
        {
            for (int i = 0; i < vaultNodes.Count; i++)
            {
                if (vaultNodes[i].NodeType != MapNodeType.TreasureVault)
                {
                    violations.Add(new ActMapRuleViolation(
                        Name,
                        $"Floor {vaultFloor} node {vaultNodes[i].Id} must be TreasureVault, found {vaultNodes[i].NodeType}."));
                }
            }
        }

        IReadOnlyList<MapNode> floorBeforePreBoss = map.GetFloorNodes(preBossFloor - 1);
        for (int i = 0; i < floorBeforePreBoss.Count; i++)
        {
            if (floorBeforePreBoss[i].NodeType == MapNodeType.ForgeCamp)
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Floor {preBossFloor - 1} node {floorBeforePreBoss[i].Id} cannot be ForgeCamp before Floor {preBossFloor} pre-boss ForgeCamps."));
            }
        }

        IReadOnlyList<MapNode> preBossNodes = map.GetFloorNodes(preBossFloor);
        if (preBossNodes.Count == 0)
        {
            violations.Add(new ActMapRuleViolation(Name, $"Floor {preBossFloor} must contain at least one ForgeCamp node."));
        }
        else
        {
            for (int i = 0; i < preBossNodes.Count; i++)
            {
                if (preBossNodes[i].NodeType != MapNodeType.ForgeCamp)
                {
                    violations.Add(new ActMapRuleViolation(
                        Name,
                        $"Floor {preBossFloor} node {preBossNodes[i].Id} must be ForgeCamp, found {preBossNodes[i].NodeType}."));
                }
            }
        }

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
