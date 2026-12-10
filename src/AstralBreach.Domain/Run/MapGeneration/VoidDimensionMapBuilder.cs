using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Builds the deterministic 6-floor Act 5 Void Dimension star-chart: Prep Fork (Forge/Market) -> Twin Void Skirmishes
/// -> Three-branch Rift Fork (Skirmish / Overclocked Elite / Anomaly Shrine) -> Mid-Void Sanctum
/// (Vault / Market / Forge) -> Overclocked Nether Elite Vanguard -> Lovecraftian Leviathan Boss.
/// </summary>
internal static class VoidDimensionMapBuilder
{
    private const int LeftLane = 1;
    private const int CenterLane = 2;
    private const int MiddleLane = 3;
    private const int RightLane = 4;
    private const int FarRightLane = 5;

    private static readonly MapNodeId PrepForgeId = new(1);
    private static readonly MapNodeId PrepMarketId = new(2);
    private static readonly MapNodeId SkirmishLeftId = new(3);
    private static readonly MapNodeId SkirmishRightId = new(4);
    private static readonly MapNodeId RiftSkirmishId = new(5);
    private static readonly MapNodeId RiftEliteId = new(6);
    private static readonly MapNodeId RiftShrineId = new(7);
    private static readonly MapNodeId SanctumVaultId = new(8);
    private static readonly MapNodeId SanctumMarketId = new(9);
    private static readonly MapNodeId SanctumForgeId = new(10);
    private static readonly MapNodeId VanguardId = new(11);
    private static readonly MapNodeId BossId = new(12);

    public static ActMap Build(
        int actNumber,
        EncounterPools pools,
        IReadOnlyList<AnomalyEventDefinition> events,
        DeterministicRng rng)
    {
        ActMapSpec spec = ActMapLayout.ForAct(actNumber);
        var skirmishes = new ShuffledBag<EncounterDefId>(pools.Skirmishes, rng);
        var elites = new ShuffledBag<EncounterDefId>(pools.Elites, rng);
        AnomalyEventDefId? shrineEvent = events.Count > 0 ? events[rng.NextInt(events.Count)].Id : null;
        EncounterDefId bossEncounter = pools.Bosses[rng.NextInt(pools.Bosses.Length)];

        List<MapNode> nodes = [];
        AddOpeningFloors(nodes, skirmishes);
        AddRiftFloor(nodes, skirmishes, elites, shrineEvent);
        AddSanctumFloor(nodes);
        AddClimaxFloors(nodes, elites, bossEncounter);

        return new ActMap(actNumber, spec.TotalFloors, spec.LanesPerFloor, nodes, BossId);
    }

    private static void AddOpeningFloors(List<MapNode> nodes, ShuffledBag<EncounterDefId> skirmishes)
    {
        nodes.Add(new MapNode(
            PrepForgeId,
            new MapNodePlacement(ActMapLayout.VoidPrepFloor, LeftLane),
            MapNodeType.ForgeCamp,
            EncounterId: null,
            EventId: null,
            NextNodeIds: [SkirmishLeftId]));
        nodes.Add(new MapNode(
            PrepMarketId,
            new MapNodePlacement(ActMapLayout.VoidPrepFloor, RightLane),
            MapNodeType.VoidMarket,
            EncounterId: null,
            EventId: null,
            NextNodeIds: [SkirmishRightId]));
        nodes.Add(new MapNode(
            SkirmishLeftId,
            new MapNodePlacement(ActMapLayout.VoidSkirmishFloor, LeftLane),
            MapNodeType.Skirmish,
            EncounterId: skirmishes.Next(),
            EventId: null,
            NextNodeIds: [RiftSkirmishId, RiftEliteId]));
        nodes.Add(new MapNode(
            SkirmishRightId,
            new MapNodePlacement(ActMapLayout.VoidSkirmishFloor, RightLane),
            MapNodeType.Skirmish,
            EncounterId: skirmishes.Next(),
            EventId: null,
            NextNodeIds: [RiftEliteId, RiftShrineId]));
    }

    private static void AddRiftFloor(
        List<MapNode> nodes,
        ShuffledBag<EncounterDefId> skirmishes,
        ShuffledBag<EncounterDefId> elites,
        AnomalyEventDefId? shrineEvent)
    {
        nodes.Add(new MapNode(
            RiftSkirmishId,
            new MapNodePlacement(ActMapLayout.VoidRiftFloor, LeftLane),
            MapNodeType.Skirmish,
            EncounterId: skirmishes.Next(),
            EventId: null,
            NextNodeIds: [SanctumVaultId, SanctumMarketId]));
        nodes.Add(new MapNode(
            RiftEliteId,
            new MapNodePlacement(ActMapLayout.VoidRiftFloor, MiddleLane),
            MapNodeType.Elite,
            EncounterId: elites.Next(),
            EventId: null,
            NextNodeIds: [SanctumMarketId, SanctumForgeId],
            Modifier: SectorModifier.Overclocked));
        nodes.Add(new MapNode(
            RiftShrineId,
            new MapNodePlacement(ActMapLayout.VoidRiftFloor, FarRightLane),
            MapNodeType.AnomalyShrine,
            EncounterId: null,
            EventId: shrineEvent,
            NextNodeIds: [SanctumForgeId]));
    }

    private static void AddSanctumFloor(List<MapNode> nodes)
    {
        nodes.Add(new MapNode(
            SanctumVaultId,
            new MapNodePlacement(ActMapLayout.VoidVaultFloor, LeftLane),
            MapNodeType.TreasureVault,
            EncounterId: null,
            EventId: null,
            NextNodeIds: [VanguardId]));
        nodes.Add(new MapNode(
            SanctumMarketId,
            new MapNodePlacement(ActMapLayout.VoidVaultFloor, MiddleLane),
            MapNodeType.VoidMarket,
            EncounterId: null,
            EventId: null,
            NextNodeIds: [VanguardId]));
        nodes.Add(new MapNode(
            SanctumForgeId,
            new MapNodePlacement(ActMapLayout.VoidVaultFloor, FarRightLane),
            MapNodeType.ForgeCamp,
            EncounterId: null,
            EventId: null,
            NextNodeIds: [VanguardId]));
    }

    private static void AddClimaxFloors(
        List<MapNode> nodes,
        ShuffledBag<EncounterDefId> elites,
        EncounterDefId bossEncounter)
    {
        nodes.Add(new MapNode(
            VanguardId,
            new MapNodePlacement(ActMapLayout.VoidVanguardFloor, CenterLane),
            MapNodeType.Elite,
            EncounterId: elites.Next(),
            EventId: null,
            NextNodeIds: [BossId],
            Modifier: SectorModifier.Overclocked));
        nodes.Add(new MapNode(
            BossId,
            new MapNodePlacement(ActMapLayout.VoidBossFloor, CenterLane),
            MapNodeType.Boss,
            EncounterId: bossEncounter,
            EventId: null,
            NextNodeIds: []));
    }
}
