using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>
/// Copies the run's act map and route into a snapshot, with the enemy scaling each node's sector applies to the
/// encounter it holds.
/// </summary>
internal static class ActMapSnapshotBuilder
{
    public static ActMapSnapshot Build(RunAggregate run, IContentCatalog catalog)
    {
        ActMap map = run.Map;
        List<MapNodeId> reachable = run.Phase == RunPhase.MapNavigation
            ? [.. map.GetReachableNodes(run.CurrentNodeId).Select(n => n.Id)]
            : [];
        var route = new MapRouteSnapshot(run.CurrentNodeId, [.. run.VisitedNodeIds.Order()], reachable);
        return new ActMapSnapshot(
            map.ActNumber,
            map.TotalFloors,
            map.LanesPerFloor,
            [.. map.Nodes.Select(node => ToSnapshot(node, run, catalog))],
            map.BossNodeId,
            route);
    }

    private static MapNodeSnapshot ToSnapshot(MapNode node, RunAggregate run, IContentCatalog catalog) => new(
        node.Id,
        node.NodeType,
        new MapNodePlacementSnapshot(node.Placement.Floor, node.Placement.Lane, node.Placement.JitterX, node.Placement.JitterY),
        [.. node.NextNodeIds],
        node.EncounterId,
        node.EventId,
        Threat(node, run, catalog));

    /// <summary>
    /// The scaling the battle at <paramref name="node"/> applies, which its encounter's tier decides as the battle's
    /// does; a room with no encounter holds no elite or boss.
    /// </summary>
    private static SectorThreatSnapshot Threat(MapNode node, RunAggregate run, IContentCatalog catalog)
    {
        bool isEliteOrBoss = node.EncounterId is EncounterDefId encounterId && catalog.GetEncounter(encounterId).IsEliteOrBoss;
        SectorCombatScaling scaling = SectorScalingPolicy.Compute(run.ActNumber, node.Placement.Floor, isEliteOrBoss, node.Modifier, run.BreachDepth);
        return new SectorThreatSnapshot(node.Modifier, scaling.EnemyStats.HpMultiplier, scaling.EnemyStats.DamageMultiplier);
    }
}
