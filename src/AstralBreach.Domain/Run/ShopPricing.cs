namespace AstralBreach.Domain.Run;

/// <summary>
/// How the Void Market turns a base price into what it asks: the breach depth's price multiplier, less the discount the
/// owned relics give, which is capped. No price drops below <see cref="MinimumPrice"/>.
/// </summary>
public sealed record ShopPricing(double Discount, double Multiplier)
{
    public const int MinimumPrice = 10;
    public const int CardRemovalBasePrice = 60;
    public const int RerollBasePrice = 25;

    /// <summary>Each reroll raises the next one's base price by this much.</summary>
    public const int RerollIncrement = 15;

    /// <summary>Maximum cumulative relic shop discount fraction.</summary>
    public const double MaxDiscount = 0.5;

    public int CardRemovalPrice => Price(CardRemovalBasePrice);

    /// <summary>Pricing for a run owning relics whose discounts add up to <paramref name="relicDiscounts"/>.</summary>
    public static ShopPricing For(double relicDiscounts, double priceMultiplier) =>
        new(Math.Clamp(relicDiscounts, 0.0, MaxDiscount), priceMultiplier);

    public int Price(int basePrice) => (int)Math.Max(MinimumPrice, Math.Round(basePrice * Multiplier * (1.0 - Discount)));

    /// <summary>The price of the next reroll once the shop has been rerolled <paramref name="rerollCount"/> times.</summary>
    public int RerollPrice(int rerollCount) => Price(RerollBasePrice + (rerollCount * RerollIncrement));
}
