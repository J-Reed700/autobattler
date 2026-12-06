using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Enforces per-path pacing guarantees across all Floor-0 to Boss paths using O(V+E) DAG DP.
/// </summary>
public sealed class PathPacingConstraintRule : IActMapRule
{
    public const int MinCombatsPerPath = 4;
    public const int MaxVoidMarketsPerPath = 3;
    public const int MaxAnomalyShrinesPerPath = 3;

    public string Name => "PathPacingConstraint";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        if (RunActs.IsMythicBreach(map.ActNumber))
        {
            // Mythic Breach is a fixed 3-floor gauntlet whose floor roles are pinned by FloorRoleConstraintRule.
            return;
        }

        if (!TallyPaths(map).TryGetValue(map.BossNodeId, out PathTally boss))
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Boss node {map.BossNodeId} is not reachable from Floor 0."));
            return;
        }

        CheckBossPaths(boss, violations);
    }

    /// <summary>
    /// The tally of every node a path from floor 0 reaches, following only links that climb. A node's tally is final
    /// before its links are followed, because every link into it starts on a lower floor, which comes first.
    /// </summary>
    private static Dictionary<MapNodeId, PathTally> TallyPaths(ActMap map)
    {
        var reached = new Dictionary<MapNodeId, PathTally>(map.Nodes.Count);
        foreach (MapNode start in map.Nodes.Where(static node => node.Placement.Floor == 0))
        {
            reached[start.Id] = default(PathTally).Counting(start.NodeType);
        }

        foreach (MapNode from in InFloorOrder(map))
        {
            if (reached.TryGetValue(from.Id, out PathTally pathsToFrom))
            {
                FollowLinks(map, from, pathsToFrom, reached);
            }
        }

        return reached;
    }

    private static void FollowLinks(ActMap map, MapNode from, PathTally pathsToFrom, Dictionary<MapNodeId, PathTally> reached)
    {
        foreach (MapNodeId childId in from.NextNodeIds)
        {
            MapNode? to = map.TryGetNode(childId);
            if (to is null || to.Placement.Floor <= from.Placement.Floor)
            {
                continue;
            }

            PathTally through = pathsToFrom.Counting(to.NodeType);
            reached[to.Id] = reached.TryGetValue(to.Id, out PathTally earlier) ? earlier.Or(through) : through;
        }
    }

    /// <summary>The nodes floor by floor. Within a floor any order gives the same tallies, as joining two is order-free.</summary>
    private static IEnumerable<MapNode> InFloorOrder(ActMap map) => map.Nodes.OrderBy(static node => node.Placement.Floor);

    private void CheckBossPaths(PathTally boss, List<ActMapRuleViolation> violations)
    {
        if (boss.HasTooFewCombats)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Path to Boss exists with only {boss.MinCombats} combat encounters (Skirmish/Elite); minimum required is {MinCombatsPerPath}."));
        }

        if (boss.HasTooManyMarkets)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Path to Boss exists with {boss.MaxMarkets} VoidMarkets; maximum allowed is {MaxVoidMarketsPerPath}."));
        }

        if (boss.HasTooManyShrines)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Path to Boss exists with {boss.MaxShrines} AnomalyShrines; maximum allowed is {MaxAnomalyShrinesPerPath}."));
        }
    }
}
