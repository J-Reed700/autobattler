using AstralBreach.Application.Services;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BattleTimeTests
{
    [Fact]
    public void ATickIsOneFixedStepOfBattleTime()
    {
        Assert.Equal(0.0, BattleTime.SecondsAt(0));
        Assert.Equal(1.0 / BattlePacing.TicksPerSecond, BattleTime.SecondsAt(1));
        Assert.Equal(1.0, BattleTime.SecondsAt(BattlePacing.TicksPerSecond));
        Assert.Equal(5.0, BattleTime.SecondsAt(BattlePacing.TicksPerSecond * 5));
    }

    [Fact]
    public void ACountdownRoundsTheTicksLeftUpToTenthsOfASecond()
    {
        // At this rate a tick is half a tenth of a second.
        Assert.Equal(20, BattlePacing.TicksPerSecond);

        Assert.Equal(0.0, BattleTime.CountdownSeconds(0));
        Assert.Equal(0.1, BattleTime.CountdownSeconds(1));
        Assert.Equal(0.1, BattleTime.CountdownSeconds(2));
        Assert.Equal(0.2, BattleTime.CountdownSeconds(3));
        Assert.Equal(5.0, BattleTime.CountdownSeconds(BattlePacing.TicksPerSecond * 5));
    }
}
