using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record ActMapRuleViolation(string RuleName, string Message);

public sealed record ActMapValidationResult(bool IsValid, IReadOnlyList<ActMapRuleViolation> Violations);

public interface IActMapRule
{
    string Name { get; }
    void Validate(ActMap map, List<ActMapRuleViolation> violations);
}

internal static class ActMapNodeClassification
{
    public static bool IsSpecial(MapNodeType nodeType) =>
        nodeType is MapNodeType.VoidMarket
            or MapNodeType.ForgeCamp
            or MapNodeType.Elite
            or MapNodeType.AnomalyShrine
            or MapNodeType.ArmoryRelay;

    public static bool IsCombatEncounter(MapNodeType nodeType) =>
        nodeType is MapNodeType.Skirmish or MapNodeType.Elite;
}

/// <summary>
/// Enforces that the map is a crossing-free, floor-monotone, fully connected 12-floor DAG converging on the Boss.
/// </summary>
public sealed class TopologicalIntegrityRule : IActMapRule
{
    public string Name => "TopologicalIntegrity";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        if (map.TotalFloors != ActMapGenerator.DefaultTotalFloors)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Act map must have {ActMapGenerator.DefaultTotalFloors} floors, found {map.TotalFloors}."));
        }

        int bossFloor = ActMapGenerator.BossFloor;
        int preBossFloor = ActMapGenerator.PreBossForgeFloor;

        var parentCounts = new Dictionary<MapNodeId, int>(map.Nodes.Count);
        for (int i = 0; i < map.Nodes.Count; i++)
        {
            parentCounts[map.Nodes[i].Id] = 0;
        }

        for (int i = 0; i < map.Nodes.Count; i++)
        {
            MapNode node = map.Nodes[i];

            if (node.Id == map.BossNodeId)
            {
                if (node.NextNodeIds.Count > 0)
                {
                    violations.Add(new ActMapRuleViolation(
                        Name,
                        $"Boss node {node.Id} must not have outgoing edges."));
                }
            }
            else if (node.NextNodeIds.Count == 0)
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Non-Boss node {node.Id} on floor {node.Floor} has no outgoing edges."));
            }

            for (int c = 0; c < node.NextNodeIds.Count; c++)
            {
                MapNodeId childId = node.NextNodeIds[c];
                MapNode? child = map.TryGetNode(childId);
                if (child is null)
                {
                    violations.Add(new ActMapRuleViolation(
                        Name,
                        $"Node {node.Id} on floor {node.Floor} references missing child {childId}."));
                    continue;
                }

                if (child.Floor != node.Floor + 1)
                {
                    violations.Add(new ActMapRuleViolation(
                        Name,
                        $"Edge {node.Id} (floor {node.Floor}) -> {child.Id} (floor {child.Floor}) must advance exactly one floor."));
                }

                parentCounts[childId]++;
            }
        }

        for (int i = 0; i < map.Nodes.Count; i++)
        {
            MapNode node = map.Nodes[i];
            if (node.Floor > 0 && parentCounts[node.Id] == 0)
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Non-Floor-0 node {node.Id} on floor {node.Floor} has no incoming parent edges."));
            }
        }

        MapNode bossNode = map.GetNode(map.BossNodeId);
        if (bossNode.Floor != bossFloor)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Boss node {bossNode.Id} must reside on floor {bossFloor}, found floor {bossNode.Floor}."));
        }

        IReadOnlyList<MapNode> preBossNodes = map.GetFloorNodes(preBossFloor);
        for (int i = 0; i < preBossNodes.Count; i++)
        {
            MapNode preNode = preBossNodes[i];
            bool connectsToBoss = false;
            for (int c = 0; c < preNode.NextNodeIds.Count; c++)
            {
                if (preNode.NextNodeIds[c] == map.BossNodeId)
                {
                    connectsToBoss = true;
                    break;
                }
            }

            if (!connectsToBoss)
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Floor {preBossFloor} node {preNode.Id} does not connect to Boss node {map.BossNodeId}."));
            }
        }

        for (int f = 0; f < map.TotalFloors - 1; f++)
        {
            IReadOnlyList<MapNode> floorNodes = map.GetFloorNodes(f);
            for (int i = 0; i < floorNodes.Count; i++)
            {
                for (int j = i + 1; j < floorNodes.Count; j++)
                {
                    MapNode u1 = floorNodes[i];
                    MapNode u2 = floorNodes[j];

                    if (u1.Lane == u2.Lane)
                    {
                        violations.Add(new ActMapRuleViolation(
                            Name,
                            $"Duplicate lane {u1.Lane} on floor {f} ({u1.Id} and {u2.Id})."));
                        continue;
                    }

                    if (!TryGetMaxChildLane(map, u1, f + 1, out int maxLane1) ||
                        !TryGetMinChildLane(map, u2, f + 1, out int minLane2))
                    {
                        continue;
                    }

                    if (maxLane1 > minLane2)
                    {
                        violations.Add(new ActMapRuleViolation(
                            Name,
                            $"Crossing edges on floor {f}: lane {u1.Lane} ({u1.Id}) connects to lane {maxLane1} while lane {u2.Lane} ({u2.Id}) connects to lane {minLane2}."));
                    }
                }
            }
        }
    }

    private static bool TryGetMaxChildLane(ActMap map, MapNode node, int expectedChildFloor, out int maxLane)
    {
        maxLane = int.MinValue;
        bool found = false;
        for (int i = 0; i < node.NextNodeIds.Count; i++)
        {
            MapNode? child = map.TryGetNode(node.NextNodeIds[i]);
            if (child is not null && child.Floor == expectedChildFloor)
            {
                maxLane = Math.Max(maxLane, child.Lane);
                found = true;
            }
        }

        return found;
    }

    private static bool TryGetMinChildLane(ActMap map, MapNode node, int expectedChildFloor, out int minLane)
    {
        minLane = int.MaxValue;
        bool found = false;
        for (int i = 0; i < node.NextNodeIds.Count; i++)
        {
            MapNode? child = map.TryGetNode(node.NextNodeIds[i]);
            if (child is not null && child.Floor == expectedChildFloor)
            {
                minLane = Math.Min(minLane, child.Lane);
                found = true;
            }
        }

        return found;
    }
}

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

/// <summary>
/// Prevents two identical special node types (VoidMarket, ForgeCamp, Elite, AnomalyShrine, ArmoryRelay) along any edge.
/// </summary>
public sealed class NoConsecutiveSpecialNodesRule : IActMapRule
{
    public string Name => "NoConsecutiveSpecialNodes";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        for (int i = 0; i < map.Nodes.Count; i++)
        {
            MapNode parent = map.Nodes[i];
            if (!ActMapNodeClassification.IsSpecial(parent.NodeType))
            {
                continue;
            }

            for (int c = 0; c < parent.NextNodeIds.Count; c++)
            {
                MapNode? child = map.TryGetNode(parent.NextNodeIds[c]);
                if (child is not null && child.NodeType == parent.NodeType)
                {
                    violations.Add(new ActMapRuleViolation(
                        Name,
                        $"Consecutive {parent.NodeType} nodes along edge {parent.Id} (floor {parent.Floor}) -> {child.Id} (floor {child.Floor})."));
                }
            }
        }
    }
}

/// <summary>
/// Prevents any branching node with >=2 children from offering only identical special-node choices
/// (excluding fixed milestone floors such as Pre-Boss ForgeCamp).
/// </summary>
public sealed class SiblingBranchDiversityRule : IActMapRule
{
    public string Name => "SiblingBranchDiversity";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        for (int i = 0; i < map.Nodes.Count; i++)
        {
            MapNode parent = map.Nodes[i];
            if (parent.NextNodeIds.Count < 2 || parent.Floor >= ActMapGenerator.PreBossForgeFloor - 1)
            {
                continue;
            }

            MapNodeType? firstSpecialType = null;
            bool allSameSpecial = true;
            int resolvedCount = 0;

            for (int c = 0; c < parent.NextNodeIds.Count; c++)
            {
                MapNode? child = map.TryGetNode(parent.NextNodeIds[c]);
                if (child is null)
                {
                    continue;
                }

                resolvedCount++;
                if (!firstSpecialType.HasValue)
                {
                    if (!ActMapNodeClassification.IsSpecial(child.NodeType))
                    {
                        allSameSpecial = false;
                        break;
                    }

                    firstSpecialType = child.NodeType;
                }
                else if (child.NodeType != firstSpecialType.Value)
                {
                    allSameSpecial = false;
                    break;
                }
            }

            if (resolvedCount >= 2 && allSameSpecial && firstSpecialType.HasValue)
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Node {parent.Id} on floor {parent.Floor} branches into {resolvedCount} identical {firstSpecialType.Value} nodes."));
            }
        }
    }
}

/// <summary>
/// Enforces global Act-level density budgets for special nodes and Apex Elites across the 12-floor map.
/// </summary>
public sealed class ActDensityBudgetRule : IActMapRule
{
    public const int MinVoidMarkets = 2;
    public const int MaxVoidMarkets = 4;
    public const int MinForgeCamps = 2;
    public const int MaxForgeCamps = 4;
    public const int MinElites = 4;
    public const int MaxElites = 8;
    public const int MinAnomalyShrines = 3;
    public const int MaxAnomalyShrines = 6;
    public const int MinArmoryRelays = 2;
    public const int MaxArmoryRelays = 4;

    public string Name => "ActDensityBudget";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        int marketCount = 0;
        int forgeCount = 0;
        int eliteCount = 0;
        int shrineCount = 0;
        int armoryCount = 0;
        int apexEliteCount = 0;

        for (int i = 0; i < map.Nodes.Count; i++)
        {
            MapNode node = map.Nodes[i];
            if (node.Floor == ActMapGenerator.BossFloor)
            {
                continue;
            }

            switch (node.NodeType)
            {
                case MapNodeType.VoidMarket:
                    marketCount++;
                    break;
                case MapNodeType.ForgeCamp when node.Floor != ActMapGenerator.PreBossForgeFloor:
                    forgeCount++;
                    break;
                case MapNodeType.Elite:
                    eliteCount++;
                    if (node.Modifier == SectorModifier.Overclocked)
                    {
                        apexEliteCount++;
                    }
                    break;
                case MapNodeType.AnomalyShrine:
                    shrineCount++;
                    break;
                case MapNodeType.ArmoryRelay:
                    armoryCount++;
                    break;
            }
        }

        ValidateBudget(violations, "VoidMarket", marketCount, MinVoidMarkets, MaxVoidMarkets);
        ValidateBudget(violations, "Non-PreBoss ForgeCamp", forgeCount, MinForgeCamps, MaxForgeCamps);
        ValidateBudget(violations, "Elite", eliteCount, MinElites, MaxElites);
        ValidateBudget(violations, "AnomalyShrine", shrineCount, MinAnomalyShrines, MaxAnomalyShrines);
        ValidateBudget(violations, "ArmoryRelay", armoryCount, MinArmoryRelays, MaxArmoryRelays);

        if (apexEliteCount < 1)
        {
            violations.Add(new ActMapRuleViolation(Name, "Act must contain at least 1 Overclocked Apex Elite."));
        }
    }

    private void ValidateBudget(
        List<ActMapRuleViolation> violations,
        string label,
        int actual,
        int min,
        int max)
    {
        if (actual < min || actual > max)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"{label} count must be in [{min}..{max}], found {actual}."));
        }
    }
}

/// <summary>
/// Enforces per-path pacing guarantees across all Floor-0 to Boss paths using O(V+E) DAG DP.
/// </summary>
public sealed class PathPacingConstraintRule : IActMapRule
{
    public const int MinCombatsPerPath = 4;
    public const int MaxVoidMarketsPerPath = 3;
    public const int MaxAnomalyShrinesPerPath = 3;

    private struct PathAggregate
    {
        public bool Reachable;
        public int MinCombats;
        public int MaxMarkets;
        public int MaxShrines;
    }

    public string Name => "PathPacingConstraint";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        var orderedNodes = new List<MapNode>(map.Nodes);
        orderedNodes.Sort(static (a, b) =>
        {
            int floorCmp = a.Floor.CompareTo(b.Floor);
            return floorCmp != 0 ? floorCmp : a.Lane.CompareTo(b.Lane);
        });

        var dp = new Dictionary<MapNodeId, PathAggregate>(orderedNodes.Count);
        for (int i = 0; i < orderedNodes.Count; i++)
        {
            MapNode node = orderedNodes[i];
            if (node.Floor == 0)
            {
                dp[node.Id] = new PathAggregate
                {
                    Reachable = true,
                    MinCombats = ActMapNodeClassification.IsCombatEncounter(node.NodeType) ? 1 : 0,
                    MaxMarkets = node.NodeType == MapNodeType.VoidMarket ? 1 : 0,
                    MaxShrines = node.NodeType == MapNodeType.AnomalyShrine ? 1 : 0
                };
            }
            else
            {
                dp[node.Id] = default;
            }
        }

        for (int i = 0; i < orderedNodes.Count; i++)
        {
            MapNode u = orderedNodes[i];
            PathAggregate uState = dp[u.Id];
            if (!uState.Reachable)
            {
                continue;
            }

            for (int c = 0; c < u.NextNodeIds.Count; c++)
            {
                MapNode? v = map.TryGetNode(u.NextNodeIds[c]);
                if (v is null || v.Floor <= u.Floor)
                {
                    continue;
                }

                int nextCombats = uState.MinCombats + (ActMapNodeClassification.IsCombatEncounter(v.NodeType) ? 1 : 0);
                int nextMarkets = uState.MaxMarkets + (v.NodeType == MapNodeType.VoidMarket ? 1 : 0);
                int nextShrines = uState.MaxShrines + (v.NodeType == MapNodeType.AnomalyShrine ? 1 : 0);

                PathAggregate vState = dp[v.Id];
                if (!vState.Reachable)
                {
                    dp[v.Id] = new PathAggregate
                    {
                        Reachable = true,
                        MinCombats = nextCombats,
                        MaxMarkets = nextMarkets,
                        MaxShrines = nextShrines
                    };
                }
                else
                {
                    dp[v.Id] = new PathAggregate
                    {
                        Reachable = true,
                        MinCombats = Math.Min(vState.MinCombats, nextCombats),
                        MaxMarkets = Math.Max(vState.MaxMarkets, nextMarkets),
                        MaxShrines = Math.Max(vState.MaxShrines, nextShrines)
                    };
                }
            }
        }

        PathAggregate bossState = dp[map.BossNodeId];
        if (!bossState.Reachable)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Boss node {map.BossNodeId} is not reachable from Floor 0."));
            return;
        }

        if (bossState.MinCombats < MinCombatsPerPath)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Path to Boss exists with only {bossState.MinCombats} combat encounters (Skirmish/Elite); minimum required is {MinCombatsPerPath}."));
        }

        if (bossState.MaxMarkets > MaxVoidMarketsPerPath)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Path to Boss exists with {bossState.MaxMarkets} VoidMarkets; maximum allowed is {MaxVoidMarketsPerPath}."));
        }

        if (bossState.MaxShrines > MaxAnomalyShrinesPerPath)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Path to Boss exists with {bossState.MaxShrines} AnomalyShrines; maximum allowed is {MaxAnomalyShrinesPerPath}."));
        }
    }
}

/// <summary>
/// Validates an <see cref="ActMap"/> against a configured set of <see cref="IActMapRule"/> invariants.
/// </summary>
public sealed class ActMapRuleValidator
{
    private readonly IReadOnlyList<IActMapRule> _rules;

    public ActMapRuleValidator(IReadOnlyList<IActMapRule>? rules = null)
    {
        _rules = rules ?? CreateDefaultRules();
    }

    public static IReadOnlyList<IActMapRule> CreateDefaultRules() =>
    [
        new TopologicalIntegrityRule(),
        new FloorRoleConstraintRule(),
        new NoConsecutiveSpecialNodesRule(),
        new SiblingBranchDiversityRule(),
        new ActDensityBudgetRule(),
        new PathPacingConstraintRule()
    ];

    public ActMapValidationResult Validate(ActMap map)
    {
        ArgumentNullException.ThrowIfNull(map);

        var violations = new List<ActMapRuleViolation>();
        for (int i = 0; i < _rules.Count; i++)
        {
            _rules[i].Validate(map, violations);
        }

        return new ActMapValidationResult(violations.Count == 0, violations);
    }
}
