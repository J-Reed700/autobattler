using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CardTargetRuleTextTests
{
    [Theory]
    [InlineData(CardTargetRule.None, "INSTANT", "INSTANT")]
    [InlineData(CardTargetRule.DeployOrPromoteHex, "DEPLOY / PROMOTE", "DEPLOY / PROMOTE")]
    [InlineData(CardTargetRule.EmptyDeployHex, "DEPLOY HEX", "EMPTY DEPLOY HEX")]
    [InlineData(CardTargetRule.AnyAlly, "TARGET ALLY", "ANY ALLY")]
    [InlineData(CardTargetRule.AnyEnemy, "TARGET ENEMY", "ANY ENEMY")]
    [InlineData(CardTargetRule.AnyUnit, "TARGET UNIT", "ANY UNIT")]
    [InlineData(CardTargetRule.AnyHex, "TARGET HEX", "ANY HEX")]
    [InlineData(CardTargetRule.OpenHexForCommander, "MOVE COMMANDER", "OPEN HEX")]
    public void EachRuleHasACueForTheFaceAndATagForTheDossier(CardTargetRule rule, string cue, string tag)
    {
        Assert.Equal(cue, CardTargetRuleText.Cue(rule));
        Assert.Equal(tag, CardTargetRuleText.Tag(rule));
    }

    [Fact]
    public void ARuleThatIsNoneOfThemIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CardTargetRuleText.Cue((CardTargetRule)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CardTargetRuleText.Tag((CardTargetRule)99));
    }
}
