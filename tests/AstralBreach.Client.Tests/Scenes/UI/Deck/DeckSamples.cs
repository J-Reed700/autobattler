using System.Collections.Frozen;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Deck;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Deck;

/// <summary>The real content the deck viewer's tests fill their decks with, and the snapshots a deck viewer is shown.</summary>
internal sealed class DeckSamples
{
    public DeckSamples(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        Catalog = catalog;
    }

    public IContentCatalog Catalog { get; }

    /// <summary>A Starter Aegis unit deploying the railgunner, costing 3.</summary>
    public CardDefinition Unit => Catalog.GetCard(new CardDefId("card_railgunner"));

    /// <summary>A Common Aegis banner, costing 1.</summary>
    public CardDefinition Banner => Catalog.GetCard(new CardDefId("card_mana_relay"));

    /// <summary>A Rare Aegis order, deploying no unit and costing 1.</summary>
    public CardDefinition RareOrder => Catalog.GetCard(new CardDefId("card_orbital_lance"));

    /// <summary>A Common augment, deploying no unit.</summary>
    public CardDefinition Augment => Catalog.GetCard(new CardDefId("card_shield_reflect"));

    /// <summary>A Heroic unit deploying a legendary hero.</summary>
    public CardDefinition HeroicUnit => Catalog.GetCard(new CardDefId("card_seraphina_solar_vanguard"));

    /// <summary>A Common gear module granting +5 ATK and +25% LCH.</summary>
    public ItemDefinition Fang => Catalog.GetItem(new ItemDefId("item_vampiric_fang"));

    /// <summary>A Common gear module granting +4 ATK and +0.3 HST.</summary>
    public ItemDefinition Injector => Catalog.GetItem(new ItemDefId("item_overclocked_injector"));

    public CardEnchantmentDefinition Bastion => Catalog.GetEnchantment(new EnchantmentDefId("ench_bastion"));

    /// <summary>The Aegis starter relic.</summary>
    public RelicDefinition VanguardCore => Catalog.GetRelic(new RelicDefId("vanguard_core"));

    /// <summary>A Rare neutral relic.</summary>
    public RelicDefinition VoidReaper => Catalog.GetRelic(new RelicDefId("void_reaper"));

    public CommanderDefinition Commander => Catalog.GetCommander(new CommanderDefId("vaelis"));

    /// <summary><paramref name="card"/> carrying <paramref name="items"/>.</summary>
    public static RunCardSnapshot Carrying(RunCardSnapshot card, params ItemDefId[] items) =>
        card with { Loadout = card.Loadout with { Gear = card.Loadout.Gear with { EquippedItemIds = items } } };

    /// <summary>What the run owns: <paramref name="deck"/>, <paramref name="stash"/> and <paramref name="relics"/>, with two gear slots a unit.</summary>
    public static RunInventorySnapshot Inventory(
        IReadOnlyList<RunCardSnapshot> deck,
        IReadOnlyList<ItemDefId> stash,
        IReadOnlyList<RelicDefinition> relics) =>
        new(Salvage: 120, deck, relics, stash, MinimumDeckSize: 2, MaxItemsPerUnit: 2);

    /// <summary>A run in act 1 of 3 with an empty map, on the map, its commander carrying no gear.</summary>
    public RunSnapshot Run(RunInventorySnapshot inventory) => new(
        RunPhase.MapNavigation,
        new RunSettingsSnapshot(new RunId("run_test"), Seed: 1, BattleModeKind.TacticalClash, BreachDepth: 0),
        new RunCommanderSnapshot(Commander, CurrentHp: 60, MaxHp: 75, EquippedItemIds: [], new ForgeRestSnapshot(MaxHpPercent: 25, Heal: 19, HpAfter: 75)),
        new RunProgressSnapshot(ActNumber: 1, TotalActs: 3, FloorsCleared: 0, BattlesWon: 0, ElitesDefeated: 0, LastOutcome: null),
        new ActMapSnapshot(ActNumber: 1, TotalFloors: 1, LanesPerFloor: 1, Nodes: [], BossNodeId: new MapNodeId(1), new MapRouteSnapshot(CurrentNodeId: null, VisitedNodeIds: [], ReachableNodeIds: [])),
        inventory,
        new RunPhaseStateSnapshot(null, null, null, null, null, null, null));

    /// <summary><paramref name="run"/> with its commander carrying <paramref name="items"/>.</summary>
    public static RunSnapshot CommanderCarrying(RunSnapshot run, params ItemDefId[] items) =>
        run with { Commander = run.Commander with { EquippedItemIds = items } };

    /// <summary>What the deck viewer is shown of <paramref name="run"/>, for a player who owns no cosmetics.</summary>
    public DeckViewerSource Source(RunSnapshot run) => new(run, Catalog, HeroCosmeticsSnapshot.Empty);

    /// <summary>A player who has unlocked <paramref name="unlocked"/>, and whose commander wears <paramref name="worn"/>.</summary>
    public HeroCosmeticsSnapshot Cosmetics(IEnumerable<CosmeticDefId> unlocked, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> worn) => new(
        unlocked.ToFrozenSet(),
        new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> { [Commander.Id] = worn });

    /// <summary>A viewer shown <paramref name="source"/>.</summary>
    public static DeckViewerState Shown(DeckViewerSource source)
    {
        var state = new DeckViewerState();
        state.Show(source);
        return state;
    }
}
