using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class PhaseReadingTests
{
    private readonly BattleFlowSnapshot _flow =
        TestBattle.With().Flow with { Pulse = new BattlePulseSnapshot(Number: 2, TicksRemaining: 0, CanStart: true) };

    [Fact]
    public void ABlitzReadsItsWave()
    {
        Assert.Equal(
            new PhaseReading("BLITZ · W2", BattleTone.FluxViolet),
            PhaseReading.For(_flow with { Mode = BattleModeKind.RealtimeBlitz, Phase = BattlePhase.ClashPulse }));
    }

    [Fact]
    public void ACommandPhaseReadsThePulseToCome()
    {
        Assert.Equal(new PhaseReading("COMMAND · P3", BattleTone.PlayerAccent), PhaseReading.For(_flow));
    }

    // 45 ticks are 2.25 seconds, which the countdown rounds up to the tenth.
    [Fact]
    public void AClashReadsItsPulseAndItsCountdown()
    {
        Assert.Equal(
            new PhaseReading("CLASH 2 · 2.3s", BattleTone.AccentBrass),
            PhaseReading.For(_flow with { Phase = BattlePhase.ClashPulse, Pulse = _flow.Pulse with { TicksRemaining = 45 } }));
    }

    [Fact]
    public void AnEndedBattleReadsEnded()
    {
        Assert.Equal(
            new PhaseReading("ENDED · P2", BattleTone.TextDim),
            PhaseReading.For(_flow with { Phase = BattlePhase.Ended }));
    }

    [Fact]
    public void AnUnknownPhaseOrModeIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PhaseReading.For(_flow with { Phase = (BattlePhase)99 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => PhaseReading.For(_flow with { Mode = (BattleModeKind)99 }));
    }
}
