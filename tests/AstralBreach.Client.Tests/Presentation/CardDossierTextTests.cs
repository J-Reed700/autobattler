using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CardDossierTextTests
{
    [Theory]
    [InlineData(CardTargetRule.None, "INSTANT")]
    [InlineData(CardTargetRule.DeployOrPromoteHex, "DEPLOY / PROMOTE")]
    [InlineData(CardTargetRule.EmptyDeployHex, "EMPTY DEPLOY HEX")]
    [InlineData(CardTargetRule.AnyAlly, "ANY ALLY")]
    [InlineData(CardTargetRule.AnyEnemy, "ANY ENEMY")]
    [InlineData(CardTargetRule.AnyUnit, "ANY UNIT")]
    [InlineData(CardTargetRule.AnyHex, "ANY HEX")]
    [InlineData(CardTargetRule.OpenHexForCommander, "OPEN HEX")]
    public void TheTargetRuleTagNamesWhereTheCardIsPlayed(CardTargetRule rule, string tag) =>
        Assert.Equal(tag, CardDossierText.TargetRuleTag(rule));

    [Fact]
    public void AnArmamentsEyebrowNamesItsSlot() => Assert.Equal("ARMAMENT · WEAPON", CardDossierText.ArmamentEyebrow("WEAPON"));

    [Fact]
    public void TheStarsBadgeFollowsTheGrant() => Assert.Equal("+★2 STARS", CardDossierText.StarsBadge("+★2"));

    [Fact]
    public void TheEnchantmentCardNamesTheEnchantment() =>
        Assert.Equal("ENCHANT · Vampiric Core", CardDossierText.Enchantment("Vampiric Core"));
}
