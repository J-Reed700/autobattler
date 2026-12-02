using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Persistence.SaveSweep;

/// <summary>Fights the run's battle without playing a card, so the enemy wins it and the run is lost.</summary>
internal static class PassiveBattle
{
    // An undefended commander falls within a few pulses; the caps only stop a battle that can't be lost from looping.
    private const int MaxTacticalPulses = 40;
    private const int MaxBlitzTicks = BattlePacing.TicksPerSecond * 300;
    private const int TacticalAdvanceTicks = BattlePacing.StandardPulseDurationTicks * 10;

    /// <summary>Loses the battle and completes it as the game completes it for the player.</summary>
    /// <exception cref="InvalidOperationException">The battle wasn't lost.</exception>
    public static string Lose(RunSession session, MetaProgression meta)
    {
        ArgumentNullException.ThrowIfNull(session);
        BattleSession battle = session.ActiveBattle
            ?? throw new InvalidOperationException("Run is in battle but has no active battle session.");
        if (battle.GetSnapshot().Flow.Mode == BattleModeKind.TacticalClash)
        {
            WaitOutTactical(battle);
        }
        else
        {
            WaitOutBlitz(battle);
        }

        BattleOutcome outcome = battle.GetSnapshot().Flow.Outcome;
        if (outcome != BattleOutcome.Defeat)
        {
            throw new InvalidOperationException($"A battle fought without playing a card ended {outcome}, not in defeat.");
        }

        return RunPolicy.Do(BattleCompleter.CompleteActiveBattle(session, meta), "lose battle");
    }

    private static void WaitOutTactical(BattleSession battle)
    {
        while (battle.GetSnapshot().Flow is { Outcome: BattleOutcome.InProgress, Pulse.Number: < MaxTacticalPulses })
        {
            Require(battle.Execute(new StartClashPulseCommand()), "start a clash pulse");
            Require(battle.Execute(new AdvanceTicksCommand(TacticalAdvanceTicks)), "advance a clash pulse");
        }
    }

    private static void WaitOutBlitz(BattleSession battle)
    {
        while (battle.GetSnapshot().Flow is { Outcome: BattleOutcome.InProgress, CurrentTick: < MaxBlitzTicks })
        {
            Require(battle.Execute(new AdvanceTicksCommand(BattlePacing.TicksPerSecond)), "advance realtime ticks");
        }
    }

    private static void Require(CommandResult result, string action)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Could not {action}: {result.Error}");
        }
    }
}
