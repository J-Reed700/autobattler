using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>Copies the run's act map and route into a snapshot, with the enemy scaling each node's sector applies.</summary>
internal static class ActMapSnapshotBuilder
{
    public static ActMapSnapshot Build(RunAggregate run)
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
            [.. map.Nodes.Select(node => ToSnapshot(node, run))],
            map.BossNodeId,
            route);
    }

    private static MapNodeSnapshot ToSnapshot(MapNode node, RunAggregate run) => new(
        node.Id,
        node.NodeType,
        new MapNodePlacementSnapshot(node.Floor, node.Lane, node.JitterX, node.JitterY),
        [.. node.NextNodeIds],
        node.EncounterId,
        node.EventId,
        Threat(node, run));

    private static SectorThreatSnapshot Threat(MapNode node, RunAggregate run)
    {
        bool isEliteOrBoss = node.NodeType is MapNodeType.Elite or MapNodeType.Boss;
        SectorCombatScaling scaling = SectorScalingPolicy.Compute(run.ActNumber, node.Floor, isEliteOrBoss, node.Modifier, run.BreachDepth);
        return new SectorThreatSnapshot(node.Modifier, scaling.EnemyHpMultiplier, scaling.EnemyDamageMultiplier);
    }
}
