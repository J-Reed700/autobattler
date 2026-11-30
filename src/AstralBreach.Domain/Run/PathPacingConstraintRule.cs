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
