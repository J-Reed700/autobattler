using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using AstralBreach.Client.Tests.Scenes.UI.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

/// <summary>The runs and act maps the act map's tests show: a real run on its first map, and small maps made by hand.</summary>
internal sealed class ActMapSamples
{
    public ActMapSamples()
    {
        Catalog = ShippedContent.Catalog;
        Run = TestRuns.Start(Catalog).GetSnapshot();
    }

    public IContentCatalog Catalog { get; }

    /// <summary>A new run standing at the start of its first act.</summary>
    public RunSnapshot Run { get; }

    public ActMapSource Source => new(Run, Catalog);

    /// <summary>The run on <paramref name="map"/>.</summary>
    public RunSnapshot On(ActMapSnapshot map) => Run with { Map = map };

    /// <summary>The run, its last room outcome <paramref name="outcome"/>.</summary>
    public ActMapSource Reporting(RoomOutcomeSnapshot? outcome) =>
        new(Run with { Progress = Run.Progress with { LastOutcome = outcome } }, Catalog);

    /// <summary>The run, standing in act <paramref name="act"/>.</summary>
    public ActMapSource InAct(int act) =>
        new(Run with { Progress = Run.Progress with { ActNumber = act } }, Catalog);

    /// <summary>The act's boss pact, offered and not yet struck.</summary>
    public static BossPactSnapshot PactOffered => new(CanAwaken: true, IsAwakened: false, TestPact.Terms);

    /// <summary>The act's boss pact, struck: the boss is awake.</summary>
    public static BossPactSnapshot PactStruck => new(CanAwaken: false, IsAwakened: true, TestPact.Terms);

    public static MapNodeId Id(int value) => new(value);

    /// <summary>The encounter a node of <paramref name="type"/> holds: one of the game's own for a battle, none for a room.</summary>
    public static EncounterDefId? EncounterOf(MapNodeType type) => type switch
    {
        MapNodeType.Skirmish => new EncounterDefId("enc_01_skirmish"),
        MapNodeType.Elite => new EncounterDefId("enc_elite_rift_stalkers"),
        MapNodeType.Boss => new EncounterDefId("enc_03_obsidian_warden"),
        _ => null,
    };

    /// <summary>A skirmish on <paramref name="floor"/>, leading to the nodes numbered <paramref name="leadsTo"/>.</summary>
    public static MapNodeSnapshot Node(int id, int floor, params int[] leadsTo) => Node(id, floor, MapNodeType.Skirmish, leadsTo);

    public static MapNodeSnapshot Node(int id, int floor, MapNodeType type, params int[] leadsTo) => new(
        Id(id),
        type,
        new MapNodePlacementSnapshot(floor, Lane: 0, JitterX: 0f, JitterY: 0f),
        [.. leadsTo.Select(Id)],
        EncounterOf(type),
        EventId: null,
        new SectorThreatSnapshot(
            SectorModifierRules.For(SectorModifier.None),
            new EnemyScalingSnapshot(HpBonusPercent: 0, DamageBonusPercent: 0),
            TotalWaves: 0,
            Featured: null));

    /// <summary>
    /// A map of three floors: node 1 leads to 2 and 3, which both lead to 4, which leads to the boss 5. The commander
    /// stands on <paramref name="current"/>, has been to <paramref name="visited"/> and can enter <paramref name="reachable"/>.
    /// </summary>
    public static ActMapSnapshot Diamond(int? current, int[] visited, int[] reachable) => new(
        ActNumber: 1,
        new ActMapLayoutSnapshot(TotalFloors: 4, LanesPerFloor: 2, BossFloor: 3, VaultFloor: null, ForgeFloor: null, []),
        [Node(1, 0, 2, 3), Node(2, 1, 4), Node(3, 1, 4), Node(4, 2, 5), Node(5, 3, MapNodeType.Boss)],
        Id(5),
        new MapRouteSnapshot(current is { } at ? Id(at) : null, [.. visited.Select(Id)], [.. reachable.Select(Id)]),
        PactOffered);
}
