using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>
/// Copies the run's act map and route into a snapshot, with the enemy scaling each node's sector applies to the
/// encounter it holds, the enemy that encounter features, and the act's boss pact.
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
        ActMapSpec spec = ActMapLayout.ForAct(map.ActNumber);
        var layout = new ActMapLayoutSnapshot(
            map.TotalFloors,
            map.LanesPerFloor,
            spec.BossFloor,
            spec.Milestones.MidActVaultFloor,
            spec.Milestones.PreBossForgeFloor,
            [.. spec.SectorSpans.Select(static span => new MapSectorSpanSnapshot(span.StartFloor, span.EndFloor))]);
        return new ActMapSnapshot(
            map.ActNumber,
            layout,
            [.. map.Nodes.Select(node => ToSnapshot(node, run, catalog))],
            map.BossNodeId,
            route,
            new BossPactSnapshot(run.CanAwakenActBoss(), BossPact.IsAwakened(map.GetNode(map.BossNodeId)), BossPactTermsSnapshot.OfThePact));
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
    /// The scaling, the waves and the featured enemy the battle at <paramref name="node"/> brings, which its encounter's
    /// tier and spawns decide as the battle's do; a room with no encounter holds no elite or boss, no wave and no
    /// featured enemy.
    /// </summary>
    private static SectorThreatSnapshot Threat(MapNode node, RunAggregate run, IContentCatalog catalog)
    {
        EncounterDefinition? encounter = node.EncounterId is EncounterDefId encounterId ? catalog.GetEncounter(encounterId) : null;
        SectorCombatScaling scaling = SectorScalingPolicy.Compute(
            run.ActNumber, node.Placement.Floor, encounter?.IsEliteOrBoss ?? false, node.Modifier, run.BreachDepth);
        int totalWaves = encounter is null
            ? 0
            : ReinforcementWaves.Total(encounter.Spawns, BreachDepthModifiers.ForDepth(run.BreachDepth).Enemies);
        FeaturedEnemy? featured = encounter is null
            ? null
            : EncounterTierRules.FeaturedEnemyOf(encounter, catalog.Units, run.ActNumber, run.BreachDepth, node.Modifier);
        return new SectorThreatSnapshot(
            SectorModifierRules.For(node.Modifier),
            scaling.EnemyStats.HpMultiplier,
            scaling.EnemyStats.DamageMultiplier,
            totalWaves,
            featured);
    }
}
