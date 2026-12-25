using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests;

public sealed class BattleClockTests
{
    // One fixed step. Halving it is exact in binary, so two half steps bank exactly one step.
    private const double OneTick = 1.0 / BattleTempo.TicksPerSecond;
    private const double HalfTick = OneTick / 2;

    [Fact]
    public void PaysOutOneTickPerFixedStep()
    {
        var clock = new BattleClock();

        Assert.Equal(20, BattleTempo.TicksPerSecond);
        Assert.Equal(1, clock.Advance(OneTick, 1.0f, BattleModeKind.TacticalClash, cardFocused: false));
        Assert.Equal(0, clock.Advance(0.0, 1.0f, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Fact]
    public void BanksPartialFramesUntilAWholeTickHasElapsed()
    {
        var clock = new BattleClock();

        Assert.Equal(0, clock.Advance(HalfTick, 1.0f, BattleModeKind.TacticalClash, cardFocused: false));
        Assert.Equal(1, clock.Advance(HalfTick, 1.0f, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Fact]
    public void SpeedMultiplierScalesElapsedTime()
    {
        var clock = new BattleClock();

        Assert.Equal(2, clock.Advance(OneTick, 2.0f, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Fact]
    public void FocusingACardSlowsOnlyRealtimeBlitzToBulletTime()
    {
        var blitz = new BattleClock();
        var tactical = new BattleClock();
        var unfocusedBlitz = new BattleClock();

        // Five ticks of real time pay out one tick in bullet time.
        Assert.Equal(1, blitz.Advance(5 * OneTick, 1.0f, BattleModeKind.RealtimeBlitz, cardFocused: true));
        Assert.Equal(5, tactical.Advance(5 * OneTick, 1.0f, BattleModeKind.TacticalClash, cardFocused: true));
        Assert.Equal(5, unfocusedBlitz.Advance(5 * OneTick, 1.0f, BattleModeKind.RealtimeBlitz, cardFocused: false));
        Assert.Equal(0.2f, BattleClock.BulletTimeFactor);
    }

    [Fact]
    public void ALongFramePaysOutAtMostSixTicksAndBanksTheRest()
    {
        var clock = new BattleClock();

        Assert.Equal(6, BattleClock.MaxTicksPerFrame);
        Assert.Equal(6, clock.Advance(1.0, 1.0f, BattleModeKind.TacticalClash, cardFocused: false));
        Assert.Equal(6, clock.Advance(0.0, 1.0f, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Fact]
    public void ResetDropsBankedTime()
    {
        var clock = new BattleClock();
        Assert.Equal(0, clock.Advance(0.04, 1.0f, BattleModeKind.TacticalClash, cardFocused: false));

        clock.Reset();

        Assert.Equal(0, clock.Advance(0.04, 1.0f, BattleModeKind.TacticalClash, cardFocused: false));
        Assert.Equal(1, clock.Advance(0.04, 1.0f, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void InvalidElapsedSecondsThrows(double elapsed)
    {
        var clock = new BattleClock();

        Assert.Throws<ArgumentOutOfRangeException>(() => clock.Advance(elapsed, 1.0f, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Theory]
    [InlineData(-0.5f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void InvalidSpeedMultiplierThrows(float speed)
    {
        var clock = new BattleClock();

        Assert.Throws<ArgumentOutOfRangeException>(() => clock.Advance(OneTick, speed, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Fact]
    public void UnknownModeThrows()
    {
        var clock = new BattleClock();

        Assert.Throws<ArgumentOutOfRangeException>(() => clock.Advance(OneTick, 1.0f, (BattleModeKind)999, cardFocused: false));
    }
}
