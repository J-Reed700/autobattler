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
        bool late = actNumber >= LateStockFromAct;
        var remaining = new List<ItemDefinition>(itemPool);
        int offerCount = Math.Min(late ? LateOfferCount : EarlyOfferCount, remaining.Count);
        var draw = new ItemDraw(AlwaysPreferHighRarity: false, actNumber, BoostMythic: false);
        ImmutableArray<ShopItemOffer>.Builder offers = ImmutableArray.CreateBuilder<ShopItemOffer>(offerCount);
        for (int i = 0; i < offerCount; i++)
        {
            ItemDefinition item = ItemPicker.PickWeighted(remaining, rng, draw);
            remaining.Remove(item);
            int basePrice = ShopPriceRanges.ForItem(item.Rarity).Roll(rng);
            offers.Add(new ShopItemOffer(i, item.Id, pricing.Price(basePrice), IsPurchased: false));
        }

        return offers.MoveToImmutable();
    }
}
