using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Builds the deterministic 3-floor Act 4 Mythic Breach star-chart: Floor 0 offers a parallel Forge Camp and Void Market
/// fork, both converging on Floor 1's Overclocked Breach Vanguard Elite, which leads to Floor 2's Mythic Boss.
/// </summary>
internal static class MythicBreachMapBuilder
{
    private const int ForgeLane = 1;
    private const int MarketLane = 4;
    private const int CenterLane = 2;

    private static readonly MapNodeId ForgeNodeId = new(1);
    private static readonly MapNodeId MarketNodeId = new(2);
    private static readonly MapNodeId VanguardNodeId = new(3);
    private static readonly MapNodeId BossNodeId = new(4);

    public static ActMap Build(int actNumber, EncounterPools pools, DeterministicRng rng)
    {
        ActMapSpec spec = ActMapLayout.ForAct(actNumber);
        EncounterDefId eliteEncounter = pools.Elites[rng.NextInt(pools.Elites.Length)];
        EncounterDefId bossEncounter = pools.Bosses[rng.NextInt(pools.Bosses.Length)];

        MapNode[] nodes =
        [
            new MapNode(
                ForgeNodeId,
                new MapNodePlacement(ActMapLayout.MythicPrepFloor, ForgeLane),
                MapNodeType.ForgeCamp,
                EncounterId: null,
                EventId: null,
                NextNodeIds: [VanguardNodeId]),
            new MapNode(
                MarketNodeId,
                new MapNodePlacement(ActMapLayout.MythicPrepFloor, MarketLane),
                MapNodeType.VoidMarket,
                EncounterId: null,
                EventId: null,
                NextNodeIds: [VanguardNodeId]),
            new MapNode(
                VanguardNodeId,
                new MapNodePlacement(ActMapLayout.MythicVanguardFloor, CenterLane),
                MapNodeType.Elite,
                EncounterId: eliteEncounter,
                EventId: null,
                NextNodeIds: [BossNodeId],
                Modifier: SectorModifier.Overclocked),
            new MapNode(
                BossNodeId,
                new MapNodePlacement(ActMapLayout.MythicBossFloor, CenterLane),
                MapNodeType.Boss,
                EncounterId: bossEncounter,
                EventId: null,
                NextNodeIds: [])
        ];

        return new ActMap(actNumber, spec.TotalFloors, spec.LanesPerFloor, nodes, BossNodeId);
    }
}
