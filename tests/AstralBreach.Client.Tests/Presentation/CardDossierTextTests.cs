using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CardDossierTextTests
{
    [Fact]
    public void AnArmamentsEyebrowNamesItsSlot() => Assert.Equal("ARMAMENT · WEAPON", CardDossierText.ArmamentEyebrow("WEAPON"));

    [Theory]
    [InlineData(1, "+✹1 EMBER")]
    [InlineData(2, "+✹2 EMBERS")]
    public void TheEmberBadgeFormatsSingularAndPluralGrants(int embers, string expected) =>
        Assert.Equal(expected, CardDossierText.EmberBadge(embers));

    [Fact]
    public void TheEnchantmentCardNamesTheEnchantment() =>
        Assert.Equal("ENCHANT · Vampiric Core", CardDossierText.Enchantment("Vampiric Core"));
}
