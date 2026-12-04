using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>The distinct items the Void Market sells, more of them from <see cref="LateStockFromAct"/> on.</summary>
internal static class ShopItemStock
{
    private const int EarlyOfferCount = 2;
    private const int LateOfferCount = 3;

    /// <summary>From this act on, the shop offers more items.</summary>
    private const int LateStockFromAct = 2;

    public static ImmutableArray<ShopItemOffer> Stock(ImmutableArray<ItemDefinition> itemPool, int actNumber, DeterministicRng rng, ShopPricing pricing)
    {
        int offerCount = actNumber >= LateStockFromAct ? LateOfferCount : EarlyOfferCount;
        var draw = new ItemDraw(DropLean.Ordinary, actNumber);
        ImmutableArray<ShopItemOffer>.Builder offers = ImmutableArray.CreateBuilder<ShopItemOffer>(Math.Min(offerCount, itemPool.Length));
        foreach (ItemDefinition item in WeightedDraw.PickDistinct(itemPool, offerCount, remaining => ItemPicker.PickWeighted(remaining, rng, draw)))
        {
            int basePrice = ShopPriceRanges.ForItem(item.Rarity).Roll(rng);
            offers.Add(new ShopItemOffer(offers.Count, item.Id, pricing.Price(basePrice), IsPurchased: false));
        }

        return offers.ToImmutable();
    }
}
