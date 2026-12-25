using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BattleModeToggleTests
{
    [Fact]
    public void SwitchesBetweenTacticalAndRealtime()
    {
        Assert.Equal(BattleModeKind.RealtimeBlitz, BattleModeToggle.Next(BattleModeKind.TacticalClash));
        Assert.Equal(BattleModeKind.TacticalClash, BattleModeToggle.Next(BattleModeKind.RealtimeBlitz));
    }

    [Fact]
    public void UnknownModeThrows() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleModeToggle.Next((BattleModeKind)99));
}
