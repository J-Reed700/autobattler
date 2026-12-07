using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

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
    public static OfferedCardSnapshot Offer(CardDefinition card, int upgradeLevel) => new(card.Id, upgradeLevel, PromotionTiers.Base, RunSnapshots.PrintedCost(card), IsHero: false);

    public static RunInventorySnapshot Inventory(IReadOnlyList<RunCardSnapshot> deck) =>
        RunSnapshots.Inventory(salvage: 120, deck, relics: [], stash: [], minimumDeckSize: 2);

    /// <summary>A run in act 1 of 3 with an empty map, at the armory <paramref name="armory"/>.</summary>
    public RunSnapshot Run(RunInventorySnapshot inventory, ArmoryRelaySnapshot? armory) => RunSnapshots.Run(
        RunPhase.ArmoryRelay,
        RunSnapshots.Commander(Commander, currentHp: 60, maxHp: 75),
        inventory,
        new RunPhaseStateSnapshot(null, null, null, null, new RunStopRoomsSnapshot(null, null, armory, null)));
}
