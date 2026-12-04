using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>
/// Turns the run's inventory and the market's stock into what the Void Market shows: the header, the restock, the offers
/// of each kind in the shop's order, and the Chassis Purge.
/// </summary>
internal static class VoidMarketMapper
{
    /// <summary>The market for <paramref name="commander"/> and <paramref name="inventory"/>, with <paramref name="shop"/>'s stock or with none.</summary>
    /// <exception cref="KeyNotFoundException">The market offers a schematic, gear module or relic the catalog lacks.</exception>
    public static VoidMarketModel Map(RunCommanderSnapshot commander, RunInventorySnapshot inventory, ShopSnapshot? shop, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(inventory);
        ArgumentNullException.ThrowIfNull(catalog);
        var offers = new MarketOfferMapper(catalog);
        return new VoidMarketModel(
            new VoidMarketHeaderModel(Discount(shop), HullSalvageMapper.For(commander.CurrentHp, commander.MaxHp, inventory.Salvage)),
            Restock(shop),
            shop is null ? [] : [.. shop.Cards.Select(offers.Card)],
            shop is null ? [] : [.. shop.Items.Select(offers.Gear)],
            shop is null ? [] : [.. shop.Relics.Select(offers.Relic)],
            ChassisPurgeMapper.Map(inventory, shop));
    }

    // The discount badge shows while the run's relics take something off the market's prices.
    private static MarketDiscountModel? Discount(ShopSnapshot? shop) =>
        shop is { Discount: > 0 and var discount }
            ? new MarketDiscountModel(VoidMarketText.DiscountBadge(discount), VoidMarketText.DiscountTooltip(discount))
            : null;

    private static MarketRestockModel Restock(ShopSnapshot? shop) =>
        shop is null
            ? new MarketRestockModel(VoidMarketText.RestockUnavailable, Enabled: false)
            : new MarketRestockModel(VoidMarketText.Restock(shop.RerollPrice.Amount), shop.RerollPrice.IsAffordable);
}
