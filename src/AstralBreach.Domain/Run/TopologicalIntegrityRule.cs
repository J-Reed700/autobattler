using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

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

        if (!RunActs.IsAct(map.ActNumber))
        {
            violations.Add(new ActMapRuleViolation(Name, $"Act map is for Act {map.ActNumber}; {RunActs.PlayedRange}."));
            return;
        }

        ActMapSpec spec = ActMapLayout.ForAct(map.ActNumber);
        CheckFloorCount(map, spec, violations);
        foreach (MapNode node in map.Nodes)
        {
            CheckLinksOut(map, node, violations);
        }

        CheckLinksIn(map, violations);
        CheckBossFloor(map, spec, violations);
        CheckPreBossLinks(map, spec, violations);
        for (int floor = 0; floor < map.TotalFloors - 1; floor++)
        {
            CheckFloorLanes(map, floor, violations);
        }
    }

    private void CheckFloorCount(ActMap map, ActMapSpec spec, List<ActMapRuleViolation> violations)
    {
        if (map.TotalFloors != spec.TotalFloors)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Act map must have {spec.TotalFloors} floors, found {map.TotalFloors}."));
        }
    }

    /// <summary>The boss leads nowhere, every other node leads somewhere, and each link climbs one floor to a node of the map.</summary>
    private void CheckLinksOut(ActMap map, MapNode node, List<ActMapRuleViolation> violations)
    {
        if (node.Id == map.BossNodeId && node.NextNodeIds.Count > 0)
        {
            violations.Add(new ActMapRuleViolation(Name, $"Boss node {node.Id} must not have outgoing edges."));
        }
        else if (node.Id != map.BossNodeId && node.NextNodeIds.Count == 0)
        {
            violations.Add(new ActMapRuleViolation(Name, $"Non-Boss node {node.Id} on floor {node.Placement.Floor} has no outgoing edges."));
        }

        var seenChildren = new HashSet<MapNodeId>();
        foreach (MapNodeId childId in node.NextNodeIds)
        {
            if (!seenChildren.Add(childId))
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Node {node.Id} on floor {node.Placement.Floor} lists child {childId} more than once."));
                continue;
            }

            MapNode? child = map.TryGetNode(childId);
            if (child is null)
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Node {node.Id} on floor {node.Placement.Floor} references missing child {childId}."));
            }
            else if (child.Placement.Floor != node.Placement.Floor + 1)
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Edge {node.Id} (floor {node.Placement.Floor}) -> {child.Id} (floor {child.Placement.Floor}) must advance exactly one floor."));
            }
        }
    }

    private void CheckLinksIn(ActMap map, List<ActMapRuleViolation> violations)
    {
        var linked = map.Nodes.SelectMany(static node => node.NextNodeIds).ToHashSet();
        foreach (MapNode node in map.Nodes)
        {
            if (node.Placement.Floor > 0 && !linked.Contains(node.Id))
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Non-Floor-0 node {node.Id} on floor {node.Placement.Floor} has no incoming parent edges."));
            }
        }
    }

    private void CheckBossFloor(ActMap map, ActMapSpec spec, List<ActMapRuleViolation> violations)
    {
        MapNode bossNode = map.GetNode(map.BossNodeId);
        if (bossNode.Placement.Floor != spec.BossFloor)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Boss node {bossNode.Id} must reside on floor {spec.BossFloor}, found floor {bossNode.Placement.Floor}."));
        }
    }

    private void CheckPreBossLinks(ActMap map, ActMapSpec spec, List<ActMapRuleViolation> violations)
    {
        int preBossFloor = spec.BossFloor - 1;
        foreach (MapNode preNode in map.GetFloorNodes(preBossFloor))
        {
            if (!preNode.NextNodeIds.Contains(map.BossNodeId))
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Floor {preBossFloor} node {preNode.Id} does not connect to Boss node {map.BossNodeId}."));
            }
        }
    }

    /// <summary>No two nodes of a floor share a lane, and the links of a node never pass under those of a node to its right.</summary>
    private void CheckFloorLanes(ActMap map, int floor, List<ActMapRuleViolation> violations)
    {
        IReadOnlyList<MapNode> floorNodes = map.GetFloorNodes(floor);
        for (int i = 0; i < floorNodes.Count; i++)
        {
            for (int j = i + 1; j < floorNodes.Count; j++)
            {
                CheckPair(map, floor, floorNodes[i], floorNodes[j], violations);
            }
        }
    }

    private void CheckPair(ActMap map, int floor, MapNode left, MapNode right, List<ActMapRuleViolation> violations)
    {
        if (left.Placement.Lane == right.Placement.Lane)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Duplicate lane {left.Placement.Lane} on floor {floor} ({left.Id} and {right.Id})."));
            return;
        }

        List<int> leftLanes = ChildLanes(map, left, floor + 1);
        List<int> rightLanes = ChildLanes(map, right, floor + 1);
        if (leftLanes.Count > 0 && rightLanes.Count > 0 && leftLanes.Max() > rightLanes.Min())
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Crossing edges on floor {floor}: lane {left.Placement.Lane} ({left.Id}) connects to lane {leftLanes.Max()} while lane {right.Placement.Lane} ({right.Id}) connects to lane {rightLanes.Min()}."));
        }
    }

    /// <summary>The lanes of <paramref name="node"/>'s links that land on <paramref name="childFloor"/>.</summary>
    private static List<int> ChildLanes(ActMap map, MapNode node, int childFloor) =>
    [
        .. node.NextNodeIds
            .Select(map.TryGetNode)
            .OfType<MapNode>()
            .Where(child => child.Placement.Floor == childFloor)
            .Select(static child => child.Placement.Lane)
    ];
}
