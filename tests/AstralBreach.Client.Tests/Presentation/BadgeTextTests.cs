using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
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
    [InlineData(ArmamentSlot.Augment, "AUGMENT")]
    [InlineData(ArmamentSlot.Weapon, "WEAPON")]
    [InlineData(ArmamentSlot.Plating, "PLATING")]
    [InlineData(ArmamentSlot.Module, "MODULE")]
    public void AnArmamentSlotUsesItsPlayerFacingBadge(ArmamentSlot slot, string badge) =>
        Assert.Equal(badge, BadgeText.ForArmamentSlot(slot));

    [Fact]
    public void AnUnknownArmamentSlotIsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BadgeText.ForArmamentSlot((ArmamentSlot)99));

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
    public void AnUndefinedEnumValueIsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BadgeText.For((CardType)99));

    [Fact]
    public void AnUpgradeBadgeCountsTheUpgrades()
    {
        Assert.Equal("+2 UPGRADED", BadgeText.ForUpgrade(2));
    }
}
