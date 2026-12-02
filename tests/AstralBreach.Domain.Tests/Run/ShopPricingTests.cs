using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>How the Void Market prices an offer: never below its floor, however far the multiplier takes the price down.</summary>
public sealed class ShopPricingTests
{
    [Fact]
    public void APriceTheMultiplierTakesBelowTheFloorIsTheFloor() => Assert.Equal(10, ShopPricing.For(relicDiscounts: 0.0, priceMultiplier: 0.1).Price(50));
}
