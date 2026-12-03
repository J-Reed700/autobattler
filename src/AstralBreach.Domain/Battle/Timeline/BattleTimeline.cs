using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Timeline;

/// <summary>
/// Where a battle is in time: its tick, its pulse and the ticks left in it, its phase, its outcome, and whether it
/// runs in real time. The battle moves it on; its collaborators read it.
/// </summary>
internal sealed class BattleTimeline
{
    /// <summary>The standard length of a Clash Pulse, in battle ticks.</summary>
    public const int DefaultPulseDurationTicks = 100;

    public int CurrentTick { get; private set; }

    public int PulseNumber { get; private set; }

    public int PulseTicksRemaining { get; private set; }

    public BattlePhase Phase { get; private set; } = BattlePhase.Command;

    public BattleOutcome Outcome { get; private set; } = BattleOutcome.InProgress;

    public bool IsRealtime { get; private set; }

    public bool IsInProgress => Outcome == BattleOutcome.InProgress;

    /// <summary>Whether the battle is on and in its Command Phase, when the player deploys and repositions.</summary>
    public bool IsCommandPhaseInProgress => IsInProgress && Phase == BattlePhase.Command;

    public void AdvanceTick()
    {
        CurrentTick++;
        if (PulseTicksRemaining > 0)
        {
            PulseTicksRemaining--;
        }
    }

    public void BeginCommandPhase() => Phase = BattlePhase.Command;

    public void BeginClashPulse(int durationTicks)
    {
        PulseNumber++;
        PulseTicksRemaining = durationTicks;
        Phase = BattlePhase.ClashPulse;
    }

    /// <summary>A real-time battle is one long clash from its first pulse; its waves count the pulses on from there.</summary>
    public void EnterRealtime()
    {
        IsRealtime = true;
        PulseNumber = ReinforcementWaves.OpeningPulse;
        Phase = BattlePhase.ClashPulse;
    }

    public void AdvanceRealtimePulse() => PulseNumber++;

    /// <summary>Ends the battle in <paramref name="outcome"/>, which is a victory or a defeat.</summary>
    public void End(BattleOutcome outcome)
    {
        Outcome = outcome switch
        {
            BattleOutcome.Victory or BattleOutcome.Defeat => outcome,
            _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "A battle ends in a victory or a defeat."),
        };
        Phase = BattlePhase.Ended;
    }
}
