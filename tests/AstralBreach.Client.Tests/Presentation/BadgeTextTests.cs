using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BadgeTextTests
{
    [Fact]
    public void ABadgeIsItsValuesNameInCapitals()
    {
        Assert.Equal("BANNER", BadgeText.For(CardType.Banner));
        Assert.Equal("STARTER", BadgeText.For(CardRarity.Starter));
        Assert.Equal("MYTHIC", BadgeText.For(ItemRarity.Mythic));
    }

    [Theory]
    [InlineData(CardRarity.Common, "COMMON")]
    [InlineData(CardRarity.Rare, "RARE")]
    [InlineData(CardRarity.Heroic, "HEROIC")]
    public void ACardsRarityBadgeIsItsNameInCapitals(CardRarity rarity, string badge) =>
        Assert.Equal(badge, BadgeText.ForCardRarity(rarity));

    [Fact]
    public void AStarterCardShowsNoRarityBadge() => Assert.Null(BadgeText.ForCardRarity(CardRarity.Starter));

    [Fact]
    public void ARarityThatIsNoneOfThemIsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BadgeText.ForCardRarity((CardRarity)99));

    [Fact]
    public void AnUpgradeBadgeCountsTheUpgrades()
    {
        Assert.Equal("+2 UPGRADED", BadgeText.ForUpgrade(2));
    }
}
