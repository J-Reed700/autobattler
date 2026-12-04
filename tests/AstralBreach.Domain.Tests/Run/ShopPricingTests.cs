using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>How the Void Market prices an offer: never below its floor, however far the multiplier takes the price down.</summary>
public sealed class ShopPricingTests
{
    [Fact]
    public void APriceTheMultiplierTakesBelowTheFloorIsTheFloor() => Assert.Equal(10, ShopPricing.For(relicDiscounts: 0.0, priceMultiplier: 0.1).Price(50));

    // 45 * 1.15 is 51.75, which rounds to 52; a price that truncated would be 51.
    [Fact]
    public void APriceRoundsToTheNearestWholeAmount() => Assert.Equal(52, ShopPricing.For(relicDiscounts: 0.0, priceMultiplier: 1.15).Price(45));
}
