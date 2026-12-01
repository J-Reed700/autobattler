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

    [Fact]
    public void AFactionsBadgeIsItsTagInCapitals()
    {
        Assert.Equal("AEGIS", BadgeText.ForFaction("aegis"));
    }

    [Fact]
    public void AnUpgradeBadgeCountsTheUpgrades()
    {
        Assert.Equal("+2 UPGRADED", BadgeText.ForUpgrade(2));
    }
}
