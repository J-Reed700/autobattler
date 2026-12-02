using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

public sealed class DraftedCardUpgradeTests
{
    private static readonly RelicDefinition ForgeHammer = new(
        new RelicDefId("forge_hammer"), "Forge Hammer", "Upgrades drafted units.", Modifiers: new RelicPassiveModifiers(Run: new RelicRunModifiers(UpgradeDraftedUnits: true)), FactionTag: FactionTags.Neutral);

    private static readonly RelicDefinition Cipher = new(
        new RelicDefId("merchants_cipher"), "Merchant's Cipher", "Shop discount.", Modifiers: new RelicPassiveModifiers(Run: new RelicRunModifiers(ShopDiscountPercent: 0.25)), FactionTag: FactionTags.Neutral);

    private static readonly RelicDefinition Plain = new(new RelicDefId("plain"), "Plain", "No modifiers.", FactionTag: FactionTags.Neutral);

    [Theory]
    [InlineData(CardType.Unit, true)]
    [InlineData(CardType.Banner, true)]
    [InlineData(CardType.Order, false)]
    [InlineData(CardType.Augment, false)]
    public void AnOwnedRelicThatUpgradesDraftedUnitsUpgradesOnlyUnitAndBannerCards(CardType cardType, bool upgraded) =>
        Assert.Equal(upgraded, DraftedCardUpgrade.Applies(cardType, [Plain, ForgeHammer]));

    [Fact]
    public void NoCardIsUpgradedWithoutARelicThatUpgradesDraftedUnits()
    {
        Assert.False(DraftedCardUpgrade.Applies(CardType.Unit, []));
        Assert.False(DraftedCardUpgrade.Applies(CardType.Unit, [Plain, Cipher]));
    }
}
