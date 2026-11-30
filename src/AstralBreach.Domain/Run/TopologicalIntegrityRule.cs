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
