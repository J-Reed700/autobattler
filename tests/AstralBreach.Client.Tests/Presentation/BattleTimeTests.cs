using AstralBreach.Domain.Primitives;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BattleTimeTests
{
    [Fact]
    public void ATickIsOneFixedStepOfBattleTime()
    {
        Assert.Equal(0.0, BattleTime.SecondsAt(0));
        Assert.Equal(1.0 / BattleTempo.TicksPerSecond, BattleTime.SecondsAt(1));
        Assert.Equal(1.0, BattleTime.SecondsAt(BattleTempo.TicksPerSecond));
        Assert.Equal(5.0, BattleTime.SecondsAt(BattleTempo.TicksPerSecond * 5));
    }

    [Fact]
    public void ACountdownRoundsTheTicksLeftUpToTenthsOfASecond()
    {
        // At this rate a tick is half a tenth of a second.
        Assert.Equal(20, BattleTempo.TicksPerSecond);

        Assert.Equal(0.0, BattleTime.CountdownSeconds(0));
        Assert.Equal(0.1, BattleTime.CountdownSeconds(1));
        Assert.Equal(0.1, BattleTime.CountdownSeconds(2));
        Assert.Equal(0.2, BattleTime.CountdownSeconds(3));
        Assert.Equal(5.0, BattleTime.CountdownSeconds(BattleTempo.TicksPerSecond * 5));
    }
}
