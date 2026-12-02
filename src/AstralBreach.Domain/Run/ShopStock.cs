using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Stocking the Void Market: its cards, relics and items, and the prices of removing a card and of rerolling. Every
/// price is set by the run's <see cref="ShopPricing"/>.
/// </summary>
internal static class ShopStock
{
    private const ulong OpeningSalt = 0x13198A2E03707344UL;
    private const ulong RerollSalt = 0x428A2F98D728AE22UL;

    public static (RunState State, RunRoom Room) Open(RunState state, RunContent content)
    {
        (RunState stepped, DeterministicRng rng) = state.Step(OpeningSalt);
        ShopPricing pricing = Pricing(stepped, content);
        (var cards, CardOfferHistory offered) = ShopCardStock.Stock(stepped, content, rng, pricing);
        var relics = ShopRelicStock.Stock(stepped, content, rng, pricing);
        var items = ShopItemStock.Stock(content.ItemPool, stepped.ActNumber, rng, pricing);
        var shop = new ShopState(
            Cards: cards,
            Relics: relics,
            CardRemovalPrice: pricing.CardRemovalPrice,
            CardRemovalUsed: false,
            Items: items,
            RerollPrice: pricing.RerollPrice(rerollCount: 0),
            RerollCount: 0);
        return (stepped with { Offers = offered }, new ShopRoom(shop));
    }

    /// <summary>
    /// Rerolled, the shop offers new cards and items, and new relics in place of the unsold ones; the next reroll costs
    /// more. The card removal is kept as it was.
    /// </summary>
    public static (RunState State, ShopState Shop) Restock(RunState state, RunContent content, ShopState shop)
    {
        (RunState stepped, DeterministicRng rng) = state.Step(RerollSalt);
        ShopPricing pricing = Pricing(stepped, content);
        (var cards, CardOfferHistory offered) = ShopCardStock.Stock(stepped, content, rng, pricing);
        var items = ShopItemStock.Stock(content.ItemPool, stepped.ActNumber, rng, pricing);
        var relics = ShopRelicStock.Restock(shop.Relics, stepped, content, rng, pricing);
        int rerollCount = shop.RerollCount + 1;
        ShopState restocked = shop with
        {
            Cards = cards,
            Relics = relics,
            Items = items,
            RerollPrice = pricing.RerollPrice(rerollCount),
            RerollCount = rerollCount
        };
        return (stepped with { Offers = offered }, restocked);
    }

    /// <summary>The breach depth's price multiplier, less the shop discounts of the owned relics.</summary>
    private static ShopPricing Pricing(RunState state, RunContent content) => ShopPricing.For(
        content.OwnedRelics(state.Loadout).Aggregate(0.0, static (discount, relic) => discount + (relic.Modifiers?.Run.ShopDiscountPercent ?? 0.0)),
        state.Setup.DepthModifiers.ShopPriceMultiplier);
}
