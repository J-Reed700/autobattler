using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests.Scenes.UI.Armory;

/// <summary>The real content the armory tests stock their armories with, and the snapshots an armory is shown from.</summary>
internal sealed class ArmorySamples
{
    public ArmorySamples(IContentCatalog catalog)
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

    /// <summary>A Common gear module granting +5 ATK and +25% LCH.</summary>
    public ItemDefinition Fang => Catalog.GetItem(new ItemDefId("item_vampiric_fang"));

    /// <summary>A Common gear module granting +4 ATK and +0.3 HST.</summary>
    public ItemDefinition Injector => Catalog.GetItem(new ItemDefId("item_overclocked_injector"));

    public CardEnchantmentDefinition Bastion => Catalog.GetEnchantment(new EnchantmentDefId("ench_bastion"));

    public CommanderDefinition Commander => Catalog.GetCommander(new CommanderDefId("vaelis"));

    /// <summary>
    /// The card offered for requisition at its printed cost, with <paramref name="upgradeLevel"/> upgrades, and not a
    /// hero, as no sample is.
    /// </summary>
    public static OfferedCardSnapshot Offer(CardDefinition card, int upgradeLevel) => new(card.Id, upgradeLevel, PrintedCost(card), IsHero: false);

    public static RunInventorySnapshot Inventory(IReadOnlyList<RunCardSnapshot> deck) =>
        new(Salvage: 120, deck, Relics: [], ItemStash: [], MinimumDeckSize: 2, MaxItemsPerUnit: 2);

    /// <summary>The card in the deck at its printed cost, with no enchantment.</summary>
    public static RunCardSnapshot DeckCard(int runCardId, CardDefinition card) =>
        new(
            runCardId,
            card,
            PrintedCost(card),
            new RunCardForgeSnapshot(Upgrade: null, RunCardKinds.CanTakeEnchantment(card)),
            UpgradeLevel: 0,
            Enchantment: null,
            EquippedItemIds: []);

    /// <summary>A run in act 1 of 3 with an empty map, at the armory <paramref name="armory"/>.</summary>
    public RunSnapshot Run(RunInventorySnapshot inventory, ArmoryRelaySnapshot? armory) => new(
        RunPhase.ArmoryRelay,
        new RunSettingsSnapshot("run_test", Seed: 1, BattleModeKind.TacticalClash, BreachDepth: 0),
        new RunCommanderSnapshot(Commander, CurrentHp: 60, MaxHp: 75, EquippedItemIds: [], new ForgeRestSnapshot(MaxHpPercent: 25, Heal: 19, HpAfter: 75)),
        new RunProgressSnapshot(ActNumber: 1, TotalActs: 3, BattlesWon: 0, ElitesDefeated: 0, LastEventSummary: null),
        new ActMapSnapshot(ActNumber: 1, TotalFloors: 1, LanesPerFloor: 1, Nodes: [], BossNodeId: new MapNodeId(1), new MapRouteSnapshot(CurrentNodeId: null, VisitedNodeIds: [], ReachableNodeIds: [])),
        inventory,
        new RunPhaseStateSnapshot(null, null, null, null, armory, null, null));

    private static EnergyCostSnapshot PrintedCost(CardDefinition card) => new(card.Cost.Energy, card.Cost.IsXCost, XBonus: 0);
}
