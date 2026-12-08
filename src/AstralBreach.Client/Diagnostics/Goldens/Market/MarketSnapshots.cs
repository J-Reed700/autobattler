using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Diagnostics.Goldens.Market;

/// <summary>
/// Market states the seeded run can't reach quickly, or at all through the screen, each made from the market's real
/// snapshot by changing only what the state needs.
/// </summary>
internal static class MarketSnapshots
{
    /// <summary>The market once its one purge is used, arriving while the deck picker is still open.</summary>
    public static RunSnapshot PurgeUsed(RunSnapshot market)
    {
        ShopSnapshot shop = Shop(market);
        return WithShop(market, shop with { CardRemoval = shop.CardRemoval with { Used = true } });
    }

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
            Card = offer.Card with
            {
                UpgradeLevel = 1,
                Cost = offer.Card.Cost with { EffectiveCost = firstOffer.Cost.Energy - 1 }
            }
        };
        RunSnapshot withOffer = WithShop(market, shop with { Cards = [upgraded, .. shop.Cards.Skip(1)] });
        IReadOnlyList<RunCardSnapshot> deck = market.Inventory.Deck;
        return withOffer with
        {
            Inventory = market.Inventory with { Deck = [RoomCards.Enchanted(deck[0], enchantment), .. deck.Skip(1)] }
        };
    }

    /// <summary>
    /// The market with the salvage exactly the purge's price, and the restock and the first offer of each kind priced
    /// the same. Every price says whether that salvage covers it, as the run's would.
    /// </summary>
    public static RunSnapshot ExactlyEnough(RunSnapshot market)
    {
        ShopSnapshot shop = Shop(market);
        int salvage = shop.CardRemoval.Price.Amount;
        ShopPriceSnapshot Covered(int amount) => new(amount, IsAffordable: salvage >= amount);
        ShopPriceSnapshot FirstAtSalvage(int index, ShopPriceSnapshot price) => Covered(index == 0 ? salvage : price.Amount);
        ShopSnapshot priced = shop with
        {
            CardRemoval = shop.CardRemoval with { Price = Covered(salvage) },
            RerollPrice = Covered(salvage),
            Cards = [.. shop.Cards.Select((offer, i) => offer with { Price = FirstAtSalvage(i, offer.Price) })],
            Items = [.. shop.Items.Select((offer, i) => offer with { Price = FirstAtSalvage(i, offer.Price) })],
            Relics = [.. shop.Relics.Select((offer, i) => offer with { Price = FirstAtSalvage(i, offer.Price) })]
        };
        RunSnapshot withPrices = WithShop(market, priced);
        return withPrices with { Inventory = market.Inventory with { Salvage = salvage } };
    }

    /// <summary>The market with the deck cut to its minimum size, so it has no card to lose to the purge.</summary>
    public static RunSnapshot DeckAtMinimum(RunSnapshot market)
    {
        ShopSnapshot shop = Shop(market);
        RunSnapshot atMinimum = market with
        {
            Inventory = market.Inventory with { Deck = [.. market.Inventory.Deck.Take(market.Inventory.MinimumDeckSize)] }
        };
        return WithShop(atMinimum, shop with { CardRemoval = shop.CardRemoval with { DeckCanLoseCard = false } });
    }

    /// <summary>The market with no gear on offer.</summary>
    public static RunSnapshot NoGear(RunSnapshot market) => WithShop(market, Shop(market) with { Items = [] });

    /// <summary>The market screen's snapshot with no market in it.</summary>
    public static RunSnapshot NoShop(RunSnapshot market) => market with
    {
        PhaseState = market.PhaseState with { Stops = market.PhaseState.Stops with { ActiveShop = null } }
    };

    private static ShopSnapshot Shop(RunSnapshot market) =>
        market.PhaseState.Stops.ActiveShop ?? throw new InvalidOperationException("The snapshot has no market to change.");

    private static RunSnapshot WithShop(RunSnapshot market, ShopSnapshot shop) =>
        market with { PhaseState = market.PhaseState with { Stops = market.PhaseState.Stops with { ActiveShop = shop } } };
}
