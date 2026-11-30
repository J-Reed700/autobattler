using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Chooses which reachable act-map node the smoke run visits next. Every path through the act DAG is scored
/// by how many node types it would show for the first time, so the walk reaches as many distinct screens as the
/// generated map allows. All reads of the map layout are confined to this class.
/// </summary>
public sealed class MapRoutePlanner
{
    // An elite costs more than any new screen is worth: the driver's simple card play tends to lose elite fights,
    // and a lost run forfeits every screen further along the act. Elites show no screen a skirmish does not.
    private const int NewNodeTypeScore = 10;
    private const int EliteScorePenalty = 25;

    private static readonly ImmutableArray<MapNodeType> CoverageTypes =
    [
        MapNodeType.Skirmish,
        MapNodeType.ForgeCamp,
        MapNodeType.VoidMarket,
        MapNodeType.AnomalyShrine,
        MapNodeType.TreasureVault,
        MapNodeType.ArmoryRelay
    ];

    private static readonly ImmutableArray<MapNodeType> BattleTypesByPreference =
    [
        MapNodeType.Skirmish,
        MapNodeType.Elite,
        MapNodeType.Boss
    ];

    private int _visitedTypesMask;

    public void RecordVisit(MapNodeType nodeType) => _visitedTypesMask |= CoverageBit(nodeType);

    /// <summary>The reachable node that starts the path showing the most not-yet-visited node types.</summary>
    public MapNodeId ChooseForCoverage(RunSnapshot run)
    {
        ArgumentNullException.ThrowIfNull(run);
        SmokeContext.Require(run.Map.Route.ReachableNodeIds.Count > 0, $"act {run.Progress.ActNumber} map offers no reachable node");
        var memo = new Dictionary<(MapNodeId, int), int>();
        return run.Map.Route.ReachableNodeIds.MaxBy(id => BestPathScore(run.Map, id, _visitedTypesMask, memo));
    }

    /// <summary>A reachable battle node, easiest kind first; falls back to coverage when no battle is reachable.</summary>
    public MapNodeId ChooseBattle(RunSnapshot run)
    {
        ArgumentNullException.ThrowIfNull(run);
        foreach (MapNodeType battleType in BattleTypesByPreference)
        {
            foreach (MapNodeId id in run.Map.Route.ReachableNodeIds)
            {
                if (run.Map.GetNode(id).NodeType == battleType)
                {
                    return id;
                }
            }
        }

        return ChooseForCoverage(run);
    }

    private static int BestPathScore(ActMapSnapshot map, MapNodeId nodeId, int seenMask, Dictionary<(MapNodeId, int), int> memo)
    {
        if (memo.TryGetValue((nodeId, seenMask), out int cached))
        {
            return cached;
        }

        MapNodeSnapshot node = map.GetNode(nodeId);
        int bit = CoverageBit(node.NodeType);
        int score = bit != 0 && (seenMask & bit) == 0 ? NewNodeTypeScore : 0;
        if (node.NodeType == MapNodeType.Elite)
        {
            score -= EliteScorePenalty;
        }

        int nextMask = seenMask | bit;
        int bestTail = node.NextNodeIds.Count == 0
            ? 0
            : node.NextNodeIds.Max(next => BestPathScore(map, next, nextMask, memo));
        memo[(nodeId, seenMask)] = score + bestTail;
        return score + bestTail;
    }

    private static int CoverageBit(MapNodeType nodeType)
    {
        int index = CoverageTypes.IndexOf(nodeType);
        return index < 0 ? 0 : 1 << index;
    }
}
