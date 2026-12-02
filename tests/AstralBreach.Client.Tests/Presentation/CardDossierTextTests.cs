using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CardDossierTextTests
{
    [Fact]
    public void AnArmamentsEyebrowNamesItsSlot() => Assert.Equal("ARMAMENT · WEAPON", CardDossierText.ArmamentEyebrow("WEAPON"));

    [Fact]
    public void TheStarsBadgeFollowsTheGrant() => Assert.Equal("+★2 STARS", CardDossierText.StarsBadge("+★2"));

    [Fact]
    public void TheEnchantmentCardNamesTheEnchantment() =>
        Assert.Equal("ENCHANT · Vampiric Core", CardDossierText.Enchantment("Vampiric Core"));
}
