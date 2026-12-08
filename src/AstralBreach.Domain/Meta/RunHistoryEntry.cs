using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// Immutable summary and stored score breakdown of a single completed campaign run for meta-progression history and the Breach Leaderboard.
/// </summary>
/// <param name="Identity">Which run it was.</param>
/// <param name="Outcome">How the run ended.</param>
/// <param name="Performance">Final hull, Salvage, and deck forging metrics.</param>
/// <param name="Build">Relics and final deck cards carried when the run ended.</param>
/// <param name="Score">The expedition score breakdown evaluated when the run finished.</param>
/// <param name="CompletedAtUtc">When the run ended.</param>
/// <param name="MasteryUnlocks">The prestige-mastery cosmetics recording the run unlocked; none until a profile records it.</param>
public sealed record RunHistoryEntry(
    RunIdentity Identity,
    RunOutcome Outcome,
    RunPerformance Performance,
    RunBuildSummary Build,
    RunScoreBreakdown Score,
    DateTimeOffset CompletedAtUtc,
    RunMasteryUnlocks MasteryUnlocks)
{
    /// <summary>Creates a completed run history entry and evaluates its expedition score once.</summary>
    public static RunHistoryEntry Create(
        RunIdentity identity,
        RunOutcome outcome,
        RunPerformance performance,
        RunBuildSummary build,
        DateTimeOffset completedAtUtc)
    {
        RunScoreBreakdown score = RunScoreCalculator.Evaluate(identity, outcome, performance, build);
        return new RunHistoryEntry(identity, outcome, performance, build, score, completedAtUtc, RunMasteryUnlocks.None);
    }

    /// <summary>Captures a finished <see cref="RunAggregate"/> as a scored <see cref="RunHistoryEntry"/>.</summary>
    /// <exception cref="ArgumentException">The run has not ended in victory or defeat.</exception>
    public static RunHistoryEntry FromRun(RunAggregate run, DateTimeOffset completedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(run);
        if (run.Phase is not (RunPhase.Victory or RunPhase.Defeat))
        {
            throw new ArgumentException($"Only a finished run can become a history entry, but this one is in {run.Phase}.", nameof(run));
        }

        var identity = new RunIdentity(run.RunId, run.Seed, run.Commander.Id, run.Mode, run.BreachDepth);
        var outcome = new RunOutcome(run.Phase == RunPhase.Victory, run.ActNumber, run.BattlesWon, run.ElitesDefeated, run.FloorsCleared);
        IReadOnlyList<RunCardEntry> deck = run.Deck;
        var performance = new RunPerformance(
            RemainingHp: run.CurrentHp,
            MaxHp: run.MaxHp,
            FinalSalvage: run.Salvage,
            DeckSize: deck.Count,
            UpgradedCards: deck.Count(static card => !card.CanBeUpgraded),
            EnchantedCards: deck.Count(static card => card.EnchantmentId.HasValue),
            EquippedGearCount: run.CommanderEquippedItemIds.Count + deck.Sum(static card => card.EquippedItemIds.Count));
        var build = new RunBuildSummary([.. run.Relics], [.. deck.Select(static card => card.CardDefId)]);
        return Create(identity, outcome, performance, build, completedAtUtc);
    }
}
