using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests;

/// <summary>The card-target query's answer: a refusal always names its reason, and never promotes.</summary>
public sealed class CardTargetSnapshotTests
{
    [Fact]
    public void ARefusalNeedsAReason() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CardTargetSnapshot.Refused(BattleCommandError.None));

    [Fact]
    public void ARefusalNeverPromotes()
    {
        CardTargetSnapshot refusal = CardTargetSnapshot.Refused(BattleCommandError.HexHeldByOtherUnit);

        Assert.False(refusal.IsAllowed);
        Assert.False(refusal.Promotes);
    }
}
