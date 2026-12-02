using AstralBreach.Client.Scenes.UI.CardFace;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CardFace;

public sealed class CardFaceTextTests
{
    [Theory]
    [InlineData(CardType.Unit, "UNIT")]
    [InlineData(CardType.Order, "ORDER")]
    [InlineData(CardType.Augment, "AUGMENT")]
    [InlineData(CardType.Banner, "BANNER")]
    public void EachCardTypeHasItsTag(CardType type, string tag) => Assert.Equal(tag, CardFaceText.TypeTag(type));

    [Theory]
    [InlineData(CardTargetRule.None, "INSTANT")]
    [InlineData(CardTargetRule.DeployOrPromoteHex, "DEPLOY / PROMOTE")]
    [InlineData(CardTargetRule.EmptyDeployHex, "DEPLOY HEX")]
    [InlineData(CardTargetRule.AnyAlly, "TARGET ALLY")]
    [InlineData(CardTargetRule.AnyEnemy, "TARGET ENEMY")]
    [InlineData(CardTargetRule.AnyUnit, "TARGET UNIT")]
    [InlineData(CardTargetRule.AnyHex, "TARGET HEX")]
    [InlineData(CardTargetRule.OpenHexForCommander, "MOVE COMMANDER")]
    public void EachTargetRuleHasItsHint(CardTargetRule rule, string hint) =>
        Assert.Equal(hint, CardFaceText.TargetRuleHint(rule));
}
