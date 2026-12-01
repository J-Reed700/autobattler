using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>
/// Turns the run's inventory and the market's stock into what the Void Market shows: the header, the restock, the offers
/// of each kind in the shop's order, and the Chassis Purge.
/// </summary>
internal static class VoidMarketMapper
{
    // The run snapshot doesn't say which relic discounts the market, so the header knows the Merchant's Cipher by its id.
    private static readonly RelicDefId MerchantsCipher = new("merchants_cipher");

    /// <summary>The market for <paramref name="inventory"/>, with <paramref name="shop"/>'s stock or with none.</summary>
    public static VoidMarketModel Map(RunInventorySnapshot inventory, ShopSnapshot? shop, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        ArgumentNullException.ThrowIfNull(catalog);
        int salvage = inventory.Salvage;
        var offers = new MarketOfferMapper(salvage, catalog);
        return new VoidMarketModel(
            new VoidMarketHeaderModel(
                inventory.Relics.Any(static relic => relic.Id == MerchantsCipher),
                SalvageAmountText.For(salvage)),
            Restock(shop, salvage),
            shop is null ? [] : [.. shop.Cards.Select(offers.Card)],
            shop is null ? [] : [.. shop.Items.Select(offers.Gear)],
            shop is null ? [] : [.. shop.Relics.Select(offers.Relic)],
            ChassisPurgeMapper.Map(inventory, shop));
    }

    // The shop snapshot doesn't say whether the player can afford the restock, so the market compares its price with
    // the Salvage.
    private static MarketRestockModel Restock(ShopSnapshot? shop, int salvage) =>
        shop is null
            ? new MarketRestockModel(VoidMarketText.RestockUnavailable, Enabled: false)
            : new MarketRestockModel(VoidMarketText.Restock(shop.RerollPrice), salvage >= shop.RerollPrice);
}
