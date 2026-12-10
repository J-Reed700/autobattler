using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>A card marked up for an upgrade and for a promotion costs more than with either alone, and an unmarked card is not marked up.</summary>
public sealed class ShopCardMarkupTests
{
    private const double Unmarked = 1.0;

    [Fact]
    public void ABaseTierUnupgradedCardIsNotMarkedUp() => Assert.Equal(Unmarked, ShopCardMarkup.For(upgraded: false, PromotionTiers.Base));

    [Fact]
    public void AnUpgradeMarksACardUp() => Assert.True(ShopCardMarkup.For(upgraded: true, PromotionTiers.Base) > Unmarked);

    [Fact]
    public void APromotionMarksACardUp() => Assert.True(ShopCardMarkup.For(upgraded: false, PromotionTiers.Veteran) > Unmarked);

    [Fact]
    public void AnUpgradedPromotedCardCostsMoreThanWithEitherAlone()
    {
        double both = ShopCardMarkup.For(upgraded: true, PromotionTiers.Veteran);

        Assert.True(both > ShopCardMarkup.For(upgraded: true, PromotionTiers.Base));
        Assert.True(both > ShopCardMarkup.For(upgraded: false, PromotionTiers.Veteran));
    }

    [Fact]
    public void BothMarkupsCompoundOnTheUnmarkedPrice() =>
        Assert.Equal(
            ShopCardMarkup.For(upgraded: true, PromotionTiers.Base) * ShopCardMarkup.For(upgraded: false, PromotionTiers.Veteran),
            ShopCardMarkup.For(upgraded: true, PromotionTiers.Veteran));

    [Fact]
    public void AnApexCardMarksUpMoreThanAVeteranAndCompoundsWithUpgrades()
    {
        double veteran = ShopCardMarkup.For(upgraded: false, PromotionTiers.Veteran);
        double apex = ShopCardMarkup.For(upgraded: false, PromotionTiers.Apex);

        Assert.True(apex > veteran);
        Assert.Equal(
            ShopCardMarkup.For(upgraded: true, PromotionTiers.Base) * apex,
            ShopCardMarkup.For(upgraded: true, PromotionTiers.Apex));
    }

    [Theory]
    [InlineData(PromotionTiers.Base - 1)]
    [InlineData(PromotionTiers.PastApex)]
    public void OutOfRangeStartingTierThrowsLoudly(int invalidTier) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ShopCardMarkup.For(upgraded: false, invalidTier));
}
