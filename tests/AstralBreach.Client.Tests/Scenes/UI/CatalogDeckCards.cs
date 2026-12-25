using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests.Scenes.UI;

/// <summary>
/// Deck cards of the game's real content, as the run snapshot shows them: each judged a hero, as the run judges it,
/// by the hero rule over the catalog's units.
/// </summary>
internal static class CatalogDeckCards
{
    /// <summary>The card in the deck at its printed cost, with no upgrade, enchantment or gear, and none to take.</summary>
    public static RunCardSnapshot DeckCard(this IContentCatalog catalog, int runCardId, CardDefinition card) =>
        new(new RunCardId(runCardId), card, IsHero(catalog, card), RunSnapshots.PrintedCost(card), Forge(card, upgrade: null), Loadout(card, upgradeLevel: 0), DeployedStats(catalog, card, upgradeLevel: 0));

    /// <summary>The card at its printed cost, able to take an upgrade that lowers that cost by 1 Energy.</summary>
    public static RunCardSnapshot Upgradable(this IContentCatalog catalog, int runCardId, CardDefinition card) => new(
        new RunCardId(runCardId),
        card,
        IsHero(catalog, card),
        RunSnapshots.PrintedCost(card),
        Forge(card, new CardUpgradeSnapshot(Level: 1, new EnergyCostSnapshot(card.Cost.Energy - 1, IsXCost: false, XBonus: 0))),
        Loadout(card, upgradeLevel: 0),
        DeployedStats(catalog, card, upgradeLevel: 0));

    /// <summary>The card once upgraded, able to take no further upgrade.</summary>
    public static RunCardSnapshot Upgraded(this IContentCatalog catalog, int runCardId, CardDefinition card) =>
        new(new RunCardId(runCardId), card, IsHero(catalog, card), RunSnapshots.PrintedCost(card), Forge(card, upgrade: null), Loadout(card, upgradeLevel: 1), DeployedStats(catalog, card, upgradeLevel: 1));

    private static UnitStats? DeployedStats(IContentCatalog catalog, CardDefinition card, int upgradeLevel) =>
        card.Play.DeployUnitDefId is { } unitId && catalog.Units.TryGetValue(unitId, out UnitDefinition? unit)
            ? unit.BaseStats.WithCardUpgradeBonus(upgradeLevel)
            : null;

    /// <summary><paramref name="card"/> after the forge has raised its permanent starting tier to <paramref name="startingTier"/>.</summary>
    public static RunCardSnapshot Ascended(this RunCardSnapshot card, int startingTier) =>
        card with { Loadout = card.Loadout with { StartingTier = startingTier } };

    private static bool IsHero(IContentCatalog catalog, CardDefinition card) => card.IsHero(catalog.Units);

    // What the forge can do to the card: give it the upgrade, if any, and bind an enchantment where the run's rule for
    // its kind allows one.
    private static RunCardForgeSnapshot Forge(CardDefinition card, CardUpgradeSnapshot? upgrade) =>
        new(upgrade, RunCardKinds.CanTakeEnchantment(card), card.CanAscend);

    // How the run has built the card up: to the given upgrade level, with no enchantment and no gear, though it can carry
    // gear where the run's rule for its kind allows.
    private static RunCardLoadoutSnapshot Loadout(CardDefinition card, int upgradeLevel) =>
        new(upgradeLevel, PromotionTiers.Base, Enchantment: null, new RunCardGearSnapshot(RunCardKinds.CanCarryItems(card), EquippedItemIds: []));
}
