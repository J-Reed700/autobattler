using AstralBreach.Application.Services;
using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Flow;

public sealed class BattlePaceTests
{
    private const double Tick = 1.0 / BattlePacing.TicksPerSecond;

    private readonly BattlePace _pace = new();

    [Theory]
    [InlineData(0.5f, 0.11f)]
    [InlineData(0.001f, 0.02f)]
    [InlineData(0.05f, 0.05f)]
    public void AHitstopIsKeptToAShortBeat(float asked, float held)
    {
        _pace.Hold(asked);

        Assert.Equal(held, _pace.Hitstop);
    }

    [Fact]
    public void AShorterHoldLeavesALongerOneOn()
    {
        _pace.Hold(0.08f);
        _pace.Hold(0.03f);
        Assert.Equal(0.08f, _pace.Hitstop);

        _pace.Hold(0.10f);
        Assert.Equal(0.10f, _pace.Hitstop);
    }

    [Fact]
    public void SpendingAHitstopRunsItDownToNothing()
    {
        Assert.False(_pace.IsHeld);

        _pace.Hold(0.05f);
        Assert.True(_pace.IsHeld);
        _pace.SpendHitstop(0.02f);
        Assert.Equal(0.05f - 0.02f, _pace.Hitstop);
        Assert.True(_pace.IsHeld);

        _pace.SpendHitstop(1.0f);
        Assert.Equal(0.0f, _pace.Hitstop);
        Assert.False(_pace.IsHeld);
    }

    [Fact]
    public void SpendingWithNoHitstopOnLeavesNone()
    {
        _pace.SpendHitstop(0.01f);

        Assert.Equal(0.0f, _pace.Hitstop);
        Assert.False(_pace.IsHeld);
    }

    [Fact]
    public void TheSpeedTogglesBetweenNormalAndDouble()
    {
        Assert.Equal((1.0f, "1x"), (_pace.SpeedMultiplier, _pace.SpeedText));

        _pace.ToggleSpeed();
        Assert.Equal((2.0f, "2x"), (_pace.SpeedMultiplier, _pace.SpeedText));

        _pace.ToggleSpeed();
        Assert.Equal((1.0f, "1x"), (_pace.SpeedMultiplier, _pace.SpeedText));
    }

    [Fact]
    public void TheClockPlaysTheWholeTicksAFramesTimeBuysAndBanksTheRest()
    {
        Assert.Equal(2, _pace.AdvanceClock(Tick * 2.5, BattleModeKind.TacticalClash, cardFocused: false));
        Assert.Equal(1, _pace.AdvanceClock(Tick * 0.75, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Fact]
    public void DoubleSpeedPlaysTwiceTheTicks()
    {
        _pace.ToggleSpeed();

        Assert.Equal(3, _pace.AdvanceClock(Tick * 1.75, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Fact]
    public void RestartingTheClockDropsItsBankedTime()
    {
        Assert.Equal(0, _pace.AdvanceClock(Tick * 0.75, BattleModeKind.TacticalClash, cardFocused: false));

        _pace.RestartClock();

        Assert.Equal(0, _pace.AdvanceClock(Tick * 0.75, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Fact]
    public void AFreshStartDropsTheHitstopButKeepsThePickedSpeed()
    {
        _pace.ToggleSpeed();
        _pace.Hold(0.05f);

        _pace.Reset();

        Assert.Equal(0.0f, _pace.Hitstop);
        Assert.Equal(2.0f, _pace.SpeedMultiplier);
    }
}
