using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>
/// Turns the run's deck and the market's purge into the Chassis Purge: unavailable without a market, used once this
/// market's purge is spent, refused while the deck is at its minimum size, and otherwise offered at its price.
/// </summary>
internal static class ChassisPurgeMapper
{
    public static ChassisPurgeModel Map(RunInventorySnapshot inventory, ShopSnapshot? shop)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        IReadOnlyList<PurgeDeckCardModel> deck = [.. inventory.Deck.Select(DeckCard)];
        if (shop is null)
        {
            return new ChassisPurgeModel(ChassisPurgeText.UnavailableStatus, ChassisPurgeText.UnavailableToggle, ToggleEnabled: false, Used: false, deck);
        }

        if (shop.CardRemovalUsed)
        {
            return new ChassisPurgeModel(ChassisPurgeText.UsedStatus, ChassisPurgeText.UsedToggle, ToggleEnabled: false, Used: true, deck);
        }

        // The run snapshot doesn't say whether the deck can lose a card, so the purge compares its size with the
        // minimum.
        int size = inventory.Deck.Count;
        int minimum = inventory.MinimumDeckSize;
        if (size <= minimum)
        {
            return new ChassisPurgeModel(
                ChassisPurgeText.AtMinimumStatus(minimum), ChassisPurgeText.AtMinimumToggle, ToggleEnabled: false, Used: false, deck);
        }

        // Nor whether the player can afford the purge, so it compares its price with the Salvage.
        bool affordable = inventory.Salvage >= shop.CardRemovalPrice;
        return new ChassisPurgeModel(
            ChassisPurgeText.OfferedStatus(size, minimum),
            ChassisPurgeText.OfferedToggle(shop.CardRemovalPrice, affordable),
            affordable,
            Used: false,
            deck);
    }

    private static PurgeDeckCardModel DeckCard(RunCardSnapshot card) =>
        new(card.RunCardId, ChassisPurgeText.DeckCard(card), card.Definition.Description, card.Definition.Play.DeployUnitDefId);
}
