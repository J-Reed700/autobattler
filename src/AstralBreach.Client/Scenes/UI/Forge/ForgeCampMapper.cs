using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// Turns the run's commander and inventory into what the forge shows: the hull and Salvage readouts, the rest's wording,
/// the deck cards that can still take an upgrade, the deck's Unit and Banner cards an enchantment can bind to, and
/// every Forge Enchantment by name.
/// </summary>
internal static class ForgeCampMapper
{
    public static ForgeCampModel Map(RunCommanderSnapshot commander, RunInventorySnapshot inventory, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(inventory);
        ArgumentNullException.ThrowIfNull(catalog);
        return new ForgeCampModel(
            new ForgeHeaderModel(
                HullReadoutText.For(commander.CurrentHp, commander.MaxHp),
                commander.CurrentHp,
                commander.MaxHp,
                SalvageAmountText.For(inventory.Salvage)),
            new ForgeRestModel(ForgeCampText.RestTooltip(commander.ForgeRest), ForgeCampText.RestDetail(commander)),
            [.. inventory.Deck.Where(static card => card.Upgrade is not null).Select(card => UpgradeTile(card, catalog))],
            [.. inventory.Deck.Where(CanTakeEnchantment).Select(card => EnchantCard(card, catalog))],
            [.. catalog.Enchantments.Values.OrderBy(static enchantment => enchantment.Name, StringComparer.Ordinal).Select(Enchantment)]);
    }

    // The run snapshot doesn't say which cards an enchantment can bind to, so the forge repeats the Domain's rule.
    private static bool CanTakeEnchantment(RunCardSnapshot card) => card.Definition.Play.CardType is CardType.Unit or CardType.Banner;

    private static ForgeUpgradeTileModel UpgradeTile(RunCardSnapshot card, IContentCatalog catalog)
    {
        CardRarity rarity = card.Definition.Rarity;
        return new ForgeUpgradeTileModel(
            Card(card, catalog),
            CardUpgradeText.CostPreview(card),
            CardUpgradeText.UpgradedName(card),
            rarity,
            rarity == CardRarity.Starter ? null : BadgeText.For(rarity),
            ForgeSelectionText.UpgradeReady(card.Definition.Name, CardUpgradeText.CostChange(card)));
    }

    private static ForgeEnchantCardModel EnchantCard(RunCardSnapshot card, IContentCatalog catalog) =>
        new(Card(card, catalog), CostedCardNameText.For(card), card.Definition.Name);

    private static ForgeCardModel Card(RunCardSnapshot card, IContentCatalog catalog) => new(
        card.RunCardId,
        card.Definition.Play.CardType,
        BadgeText.For(card.Definition.Play.CardType),
        Portrait(card.Definition.Id, catalog),
        card.Definition.Description,
        EnchantmentBadgeText.ForCard(card));

    // The portrait is resolved from the catalog's card of the same id, as an Order's art when the catalog has none.
    private static CardArtSubject Portrait(CardDefId cardId, IContentCatalog catalog)
    {
        CardDefinition? definition = catalog.Cards.TryGetValue(cardId, out CardDefinition? found) ? found : null;
        return new CardArtSubject(
            definition?.Play.CardType ?? CardType.Order,
            definition?.Play.DeployUnitDefId,
            definition?.Name,
            definition?.Description);
    }

    private static ForgeEnchantmentModel Enchantment(CardEnchantmentDefinition enchantment) =>
        new(enchantment.Id, EnchantmentBadgeText.For(enchantment.Name), enchantment.Name, enchantment.Description);
}
