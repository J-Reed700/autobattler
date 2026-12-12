using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// Turns the run's commander and inventory into what the forge shows: the hull and Salvage readouts, the rest's wording,
/// the deck cards that can still take an upgrade, the deck cards the run says can take an enchantment, every Forge
/// Enchantment by name, and the open forge camp's Ascension tributes.
/// </summary>
internal static class ForgeCampMapper
{
    /// <summary>What the forge shows of <paramref name="commander"/>, <paramref name="inventory"/>, and the open Forge Camp.</summary>
    /// <exception cref="KeyNotFoundException">The deck holds a card the catalog lacks.</exception>
    public static ForgeCampModel Map(
        RunCommanderSnapshot commander,
        RunInventorySnapshot inventory,
        IContentCatalog catalog,
        ForgeCampSnapshot activeForge)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(inventory);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(activeForge);
        return new ForgeCampModel(
            HullSalvageMapper.For(commander.CurrentHp, commander.MaxHp, inventory.Salvage),
            new ForgeRestModel(ForgeCampText.RestTooltip(commander.ForgeRest), ForgeCampText.RestDetail(commander)),
            [.. inventory.Deck.Where(static card => card.Forge.Upgrade is not null).Select(card => UpgradeTile(card, catalog))],
            [.. inventory.Deck.Where(static card => card.Forge.CanTakeEnchantment).Select(card => EnchantCard(card, catalog))],
            [.. catalog.Enchantments.Values.OrderBy(static enchantment => enchantment.Name, StringComparer.Ordinal).Select(Enchantment)],
            ForgeAscendMapper.Map(activeForge, commander, inventory, catalog));
    }

    private static ForgeUpgradeTileModel UpgradeTile(RunCardSnapshot card, IContentCatalog catalog)
    {
        CardRarity rarity = card.Definition.Rarity;
        return new ForgeUpgradeTileModel(
            Card(card, catalog),
            card.Cost,
            CardUpgradeText.CostAfter(card),
            CardUpgradeText.UpgradedName(card),
            rarity,
            BadgeText.ForCardRarity(rarity),
            ForgeSelectionText.UpgradeReady(card.Definition.Name, CardUpgradeText.CostChange(card)));
    }

    private static ForgeEnchantCardModel EnchantCard(RunCardSnapshot card, IContentCatalog catalog) =>
        new(Card(card, catalog), CostedCardNameText.For(card), card.Definition.Name);

    private static ForgeCardModel Card(RunCardSnapshot card, IContentCatalog catalog) => new(
        card.RunCardId,
        card.Definition.Play.CardType,
        CardStartingTierText.WithBadge(BadgeText.For(card.Definition.Play.CardType), card.Loadout.StartingTier),
        Portrait(card.Definition.Id, card.Loadout.StartingStage, catalog),
        card.Definition.Description,
        EnchantmentBadgeText.ForCard(card));

    // The portrait is resolved from the catalog's card of the same id at its permanent starting stage.
    private static CardArtSubject Portrait(CardDefId cardId, PromotionStage startingStage, IContentCatalog catalog)
    {
        CardDefinition definition = catalog.GetCard(cardId);
        return new CardArtSubject(definition.Play.CardType, definition.Play.DeployUnitDefId, definition.Name, definition.Description, startingStage);
    }

    private static ForgeEnchantmentModel Enchantment(CardEnchantmentDefinition enchantment) =>
        new(enchantment.Id, EnchantmentBadgeText.For(enchantment.Name), enchantment.Name, enchantment.Description);
}
