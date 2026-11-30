using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>The judge's verdict: a refusal always names its reason, and a promotion always names the ally it promotes.</summary>
public sealed class CardTargetVerdictTests
{
    [Fact]
    public void ARefusalNeedsAReason() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CardTargetVerdict.Refused(BattleCommandError.None));

    [Fact]
    public void APromotionNeedsAnAlly() =>
        Assert.Throws<ArgumentNullException>(() => CardTargetVerdict.Promoting(null!));
}
