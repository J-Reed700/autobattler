using System.Collections.Frozen;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

internal static class TestHelpers
{
    public static readonly UnitDefId CommanderVaelisId = new("commander_vaelis");
    public static readonly EncounterDefId SkirmishEncounterId = new("enc_01_skirmish");
    public static readonly EncounterDefId AmbushEncounterId = new("enc_02_ambush");
    public static readonly EncounterDefId BossEncounterId = new("enc_03_obsidian_warden");

    /// <summary>For runs played without a meta profile: the player owns no cosmetics.</summary>
    public static readonly IReadOnlySet<CosmeticDefId> NoOwnedCosmetics = FrozenSet<CosmeticDefId>.Empty;

    /// <summary>A new player's profile, kept in memory, for tests that continue a saved run without looking at the profile.</summary>
    public static MetaProgression NewPlayer(IContentCatalog catalog) => MetaProgression.Load(new InMemoryMetaRepository(), catalog).Progression;

    /// <summary>The stamp a test names a run with when it needs a run ID of its own making.</summary>
    public static readonly Guid RunStamp = new("5eed0000-0000-4000-8000-0000000000a1");

    /// <summary>
    /// Starts a run on the playable maps under <see cref="RunStamp"/>, so its ID, and every save it writes, is the same
    /// on every test run.
    /// </summary>
    public static RunSession StartRun(NewRunRequest request, IContentCatalog catalog, BattleFactory battleFactory, IRunRepository repository) =>
        RunSession.StartNewRun(request, catalog, battleFactory, repository, new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps()), RunStamp);

    /// <summary>
    /// The run <paramref name="repository"/> holds. A session saves after every successful operation, so this is the
    /// session's current run; tests edit its memento to craft a save.
    /// </summary>
    public static SavedRun LoadSavedRun(IRunRepository repository)
    {
        SaveLoadResult<SavedRun> result = repository.Load();
        Assert.True(result.IsLoaded, $"Expected a saved run, but the repository reported {result.Status}.");
        return result.Value;
    }

    /// <summary>Rewrites the run <paramref name="repository"/> holds with <paramref name="edit"/> applied to its memento, to craft a save.</summary>
    public static void SaveEditedRun(IRunRepository repository, Func<RunMemento, RunMemento> edit)
    {
        SavedRun saved = LoadSavedRun(repository);
        repository.Save(saved with { Memento = edit(saved.Memento) });
    }

    /// <summary>
    /// Rewrites the run <paramref name="repository"/> holds as if the player had just entered the first map node of
    /// <paramref name="nodeType"/>, by a route of linked nodes from floor 0; <paramref name="enter"/> gives the run the
    /// phase and state that room opens with.
    /// </summary>
    public static void SaveRunEnteringRoom(IRunRepository repository, MapNodeType nodeType, Func<RunMemento, MapNode, RunMemento> enter)
    {
        SavedRun saved = LoadSavedRun(repository);
        MapNode room = saved.Map.Nodes.First(node => node.NodeType == nodeType);
        RunMemento entered = saved.Memento with { Position = saved.Memento.Position with { CurrentNodeId = room.Id, VisitedNodeIds = RouteTo(saved.Map, room) } };
        repository.Save(saved with { Memento = enter(entered, room) });
    }

    /// <summary>
    /// Rewrites the run <paramref name="repository"/> holds as if the player stood on the map one step from the first map
    /// node of <paramref name="nodeType"/>, by a route of linked nodes from floor 0, and returns that node.
    /// </summary>
    public static MapNodeId SaveRunNextToRoom(IRunRepository repository, MapNodeType nodeType)
    {
        SavedRun saved = LoadSavedRun(repository);
        MapNode room = saved.Map.Nodes.First(node => node.NodeType == nodeType && node.Placement.Floor > 0);
        MapNode parent = saved.Map.Nodes.First(node => node.NextNodeIds.Contains(room.Id));
        RunMemento beside = saved.Memento with { Position = saved.Memento.Position with { CurrentNodeId = parent.Id, VisitedNodeIds = RouteTo(saved.Map, parent) } };
        repository.Save(saved with { Memento = beside });
        return room.Id;
    }

    /// <summary>A route to <paramref name="room"/>: one node a floor from floor 0, each linking to the next.</summary>
    private static List<MapNodeId> RouteTo(ActMap map, MapNode room)
    {
        var route = new List<MapNodeId> { room.Id };
        for (MapNode node = room; node.Placement.Floor > 0;)
        {
            node = map.Nodes.First(parent => parent.NextNodeIds.Contains(node.Id));
            route.Insert(0, node.Id);
        }

        return route;
    }

    public static string ResolveDataDirectory() => Path.Combine(RepositoryRoot.Find(), "data");

    /// <summary>Copies the content files to a new temporary directory a test may edit; the test deletes it.</summary>
    public static string CopyDataDirectory()
    {
        string source = ResolveDataDirectory();
        string target = Path.Combine(Path.GetTempPath(), "astral-breach-data-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(target);
        foreach (string file in Directory.GetFiles(source, "*.json"))
        {
            File.Copy(file, Path.Combine(target, Path.GetFileName(file)));
        }

        return target;
    }

    /// <summary>The real content's catalog, which the validator has found clean.</summary>
    public static JsonContentCatalog LoadRealCatalog() =>
        ContentValidator.CreateDefault().ValidCatalog(JsonContentCatalog.LoadFromDirectory(ResolveDataDirectory()));

    /// <summary>Where the loader reads each section of the real content from.</summary>
    public static IReadOnlyDictionary<string, string> RealSources() =>
        JsonContentCatalog.LoadFromDirectory(ResolveDataDirectory()).Sources;

    public static IReadOnlyList<CardDefId> BuildVaelisStarterDeck() =>
    [
        new("card_aegis_bulwark"),
        new("card_aegis_bulwark"),
        new("card_flux_battery"),
        new("card_railgunner"),
        new("card_bone_drone"),
        new("card_bone_drone"),
        new("card_hardlight_pylon"),
        new("card_hardlight_link"),
        new("card_shield_reflect"),
        new("card_aegis_dome"),
        new("card_stasis_bolt"),
        new("card_phase_step")
    ];

    public static BattleSession CreateBattle(JsonContentCatalog catalog, BattleSetupConfig setup) =>
        new BattleFactory(catalog).CreateBattle(setup);

    /// <summary>
    /// The battle most tests start from: Vaelis at 80 HP with the starter deck, in a <see cref="StandardSetup"/> for
    /// <paramref name="encounterId"/> with seed 12345. A test states what it changes with <c>with</c> or
    /// <see cref="WithDeck"/>.
    /// </summary>
    public static BattleSetupConfig VaelisSetup(EncounterDefId encounterId) =>
        StandardSetup(encounterId, CommanderVaelisId, commanderHp: 80, BuildVaelisStarterDeck(), seed: 12345UL);

    /// <summary><paramref name="setup"/> with an unmodified deck of <paramref name="cardIds"/> in that order.</summary>
    public static BattleSetupConfig WithDeck(this BattleSetupConfig setup, IEnumerable<CardDefId> cardIds) =>
        setup with { Deck = cardIds.Select(BattleDeckCard.Unmodified).ToList() };

    /// <summary>
    /// A Tactical Clash battle at standard pace, fought where a run starts, with an unmodified deck, no relics and a
    /// commander that carries no items and keeps its unit's Max HP.
    /// </summary>
    public static BattleSetupConfig StandardSetup(
        EncounterDefId encounterId,
        UnitDefId commanderUnitId,
        int commanderHp,
        IEnumerable<CardDefId> deckCardIds,
        ulong seed) =>
        new(
            Encounter: FirstFloorOfActOne(encounterId),
            Commander: new BattleCommanderSetup(commanderUnitId, commanderHp, MaxHpOverride: null, EquippedItemIds: []),
            Deck: deckCardIds.Select(BattleDeckCard.Unmodified).ToList(),
            RelicIds: [],
            Mode: BattleModeKind.TacticalClash,
            PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
            Seed: seed);

    /// <summary><paramref name="encounterId"/> fought where a run starts: act 1, floor 0, Breach Depth 0, no sector modifier.</summary>
    public static BattleEncounterSetup FirstFloorOfActOne(EncounterDefId encounterId) =>
        new(encounterId, ActNumber: 1, FloorIndex: 0, BreachDepth: 0, SectorModifier.None);
}
