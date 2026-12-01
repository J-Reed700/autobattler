using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Diagnostics.Goldens.Market;

/// <summary>
/// Market states the seeded run can't reach quickly, or at all through the screen, each made from the market's real
/// snapshot by changing only what the state needs.
/// </summary>
internal static class MarketSnapshots
{
    /// <summary>The market once its one purge is used, arriving while the deck picker is still open.</summary>
    public static RunSnapshot PurgeUsed(RunSnapshot market) => WithShop(market, Shop(market) with { CardRemovalUsed = true });

    /// <summary>
    /// The market with its first schematic offered upgraded and an energy below its printed cost, and the deck's first
    /// card bound to <paramref name="enchantment"/>.
    /// </summary>
    public static RunSnapshot UpgradedOfferAndEnchantedCard(RunSnapshot market, CardDefinition firstOffer, CardEnchantmentDefinition enchantment)
    {
        ShopSnapshot shop = Shop(market);
        ShopCardOfferSnapshot offer = shop.Cards[0];
        ShopCardOfferSnapshot upgraded = offer with
        {
            UpgradeLevel = 1,
            Cost = offer.Cost with { EffectiveCost = firstOffer.Cost.Energy - 1 }
        };
        RunSnapshot withOffer = WithShop(market, shop with { Cards = [upgraded, .. shop.Cards.Skip(1)] });
        IReadOnlyList<RunCardSnapshot> deck = market.Inventory.Deck;
        return withOffer with
        {
            Inventory = market.Inventory with { Deck = [deck[0] with { Enchantment = enchantment }, .. deck.Skip(1)] }
        };
    }

    /// <summary>
    /// The market with the salvage exactly the purge's price, and the restock and the first offer of each kind priced
    /// the same.
    /// </summary>
    public static RunSnapshot ExactlyEnough(RunSnapshot market)
    {
        ShopSnapshot shop = Shop(market);
        int price = shop.CardRemovalPrice;
        ShopSnapshot priced = shop with
        {
            RerollPrice = price,
            Cards = [shop.Cards[0] with { Price = price }, .. shop.Cards.Skip(1)],
            Items = [shop.Items[0] with { Price = price }, .. shop.Items.Skip(1)],
            Relics = [shop.Relics[0] with { Price = price }, .. shop.Relics.Skip(1)]
        };
        RunSnapshot withPrices = WithShop(market, priced);
        return withPrices with { Inventory = market.Inventory with { Salvage = price } };
    }

    /// <summary>The market with the deck cut to its minimum size.</summary>
    public static RunSnapshot DeckAtMinimum(RunSnapshot market) => market with
    {
        Inventory = market.Inventory with { Deck = [.. market.Inventory.Deck.Take(market.Inventory.MinimumDeckSize)] }
    };

    /// <summary>The market with no gear on offer.</summary>
    public static RunSnapshot NoGear(RunSnapshot market) => WithShop(market, Shop(market) with { Items = [] });

    /// <summary>The market screen's snapshot with no market in it.</summary>
    public static RunSnapshot NoShop(RunSnapshot market) => market with { PhaseState = market.PhaseState with { ActiveShop = null } };

    private static ShopSnapshot Shop(RunSnapshot market) =>
        market.PhaseState.ActiveShop ?? throw new InvalidOperationException("The snapshot has no market to change.");

    private static RunSnapshot WithShop(RunSnapshot market, ShopSnapshot shop) =>
        market with { PhaseState = market.PhaseState with { ActiveShop = shop } };
}
