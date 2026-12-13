using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Flow;

public sealed class BattlePaceTests
{
    private const double Tick = 1.0 / BattleTempo.TicksPerSecond;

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
    public void CyclingSpeedStepsAcrossAllTiersAndWraps()
    {
        Assert.Equal((1.0f, "1x"), (_pace.SpeedMultiplier, _pace.SpeedText));

        _pace.CycleSpeed();
        Assert.Equal((2.0f, "2x"), (_pace.SpeedMultiplier, _pace.SpeedText));

        _pace.CycleSpeed();
        Assert.Equal((3.0f, "3x"), (_pace.SpeedMultiplier, _pace.SpeedText));

        _pace.CycleSpeed();
        Assert.Equal((4.0f, "4x"), (_pace.SpeedMultiplier, _pace.SpeedText));

        _pace.CycleSpeed();
        Assert.Equal((1.0f, "1x"), (_pace.SpeedMultiplier, _pace.SpeedText));
    }

    [Theory]
    [InlineData(0, 1.0f, "1x")]
    [InlineData(1, 2.0f, "2x")]
    [InlineData(2, 3.0f, "3x")]
    [InlineData(3, 4.0f, "4x")]
    public void PickingASpeedTierSelectsThatMultiplier(int tierIndex, float expectedMultiplier, string expectedText)
    {
        _pace.SetSpeedTier(tierIndex);

        Assert.Equal((expectedMultiplier, expectedText), (_pace.SpeedMultiplier, _pace.SpeedText));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void PickingAnOutOfRangeSpeedTierThrows(int invalidIndex)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _pace.SetSpeedTier(invalidIndex));
    }

    [Fact]
    public void TheClockPlaysTheWholeTicksAFramesTimeBuysAndBanksTheRest()
    {
        Assert.Equal(2, _pace.AdvanceClock(Tick * 2.5, BattleModeKind.TacticalClash, cardFocused: false));
        Assert.Equal(1, _pace.AdvanceClock(Tick * 0.75, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Fact]
    public void FasterSpeedTiersPlayProportionallyMoreTicks()
    {
        _pace.SetSpeedTier(1);
        Assert.Equal(3, _pace.AdvanceClock(Tick * 1.75, BattleModeKind.TacticalClash, cardFocused: false));

        _pace.RestartClock();
        _pace.SetSpeedTier(2);
        Assert.Equal(3, _pace.AdvanceClock(Tick * 1.0, BattleModeKind.TacticalClash, cardFocused: false));

        _pace.RestartClock();
        _pace.SetSpeedTier(3);
        Assert.Equal(4, _pace.AdvanceClock(Tick * 1.0, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Fact]
    public void PausingFreezesClockWithoutBankingTimeUntilResumed()
    {
        Assert.False(_pace.IsPaused);

        _pace.Pause();
        Assert.True(_pace.IsPaused);
        Assert.Equal(0, _pace.AdvanceClock(Tick * 5.0, BattleModeKind.TacticalClash, cardFocused: false));

        _pace.Resume();
        Assert.False(_pace.IsPaused);
        Assert.Equal(0, _pace.AdvanceClock(Tick * 0.5, BattleModeKind.TacticalClash, cardFocused: false));
        Assert.Equal(1, _pace.AdvanceClock(Tick * 0.6, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Fact]
    public void TogglePauseFlipsFrozenState()
    {
        _pace.TogglePause();
        Assert.True(_pace.IsPaused);

        _pace.TogglePause();
        Assert.False(_pace.IsPaused);
    }

    [Fact]
    public void RestartingTheClockDropsItsBankedTimeAndReleasesPause()
    {
        Assert.Equal(0, _pace.AdvanceClock(Tick * 0.75, BattleModeKind.TacticalClash, cardFocused: false));
        _pace.Pause();

        _pace.RestartClock();

        Assert.False(_pace.IsPaused);
        Assert.Equal(0, _pace.AdvanceClock(Tick * 0.75, BattleModeKind.TacticalClash, cardFocused: false));
    }

    [Fact]
    public void AFreshStartDropsTheHitstopAndPauseButKeepsThePickedSpeed()
    {
        _pace.SetSpeedTier(2);
        _pace.Hold(0.05f);
        _pace.Pause();

        _pace.Reset();

        Assert.Equal(0.0f, _pace.Hitstop);
        Assert.False(_pace.IsPaused);
        Assert.Equal(3.0f, _pace.SpeedMultiplier);
    }
}
