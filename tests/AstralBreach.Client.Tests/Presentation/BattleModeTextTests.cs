using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BattleModeTextTests
{
    [Theory]
    [InlineData(BattleModeKind.TacticalClash, "Tactical Clash", "TACTICAL CLASH", "CLASH", "MODE: CLASH")]
    [InlineData(BattleModeKind.RealtimeBlitz, "Real-Time Blitz", "REAL-TIME BLITZ", "BLITZ", "MODE: BLITZ")]
    public void EachModeHasOneNameAndOneBadge(BattleModeKind mode, string name, string caps, string badge, string topBar)
    {
        Assert.Equal(name, BattleModeText.Name(mode));
        Assert.Equal(caps, BattleModeText.NameCaps(mode));
        Assert.Equal(badge, BattleModeText.Badge(mode));
        Assert.Equal(topBar, BattleModeText.TopBarReading(mode));
    }

    [Fact]
    public void AModeThatIsNoneOfThemIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleModeText.Name((BattleModeKind)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleModeText.Badge((BattleModeKind)99));
    }
}
