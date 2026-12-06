using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>Evaluates expedition scores and score-derived metrics through <see cref="RunScoreCalculator"/>.</summary>
public static class RunScoreEvaluator
{
    /// <summary>Evaluates the score breakdown for a completed or active <see cref="RunSnapshot"/>.</summary>
    public static RunScoreSnapshot Evaluate(RunSnapshot run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return ToSnapshot(RunScoreCalculator.Evaluate(
            ToIdentity(run),
            ToOutcome(run),
            ToPerformance(run),
            ToBuild(run)));
    }

    /// <summary>Evaluates the score breakdown for a run history snapshot's constituent records.</summary>
    public static RunScoreSnapshot Evaluate(
        RunSettingsSnapshot settings,
        CommanderDefId commanderId,
        RunOutcomeSnapshot outcome,
        RunTelemetrySnapshot telemetry)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(outcome);
        ArgumentNullException.ThrowIfNull(telemetry);
        return ToSnapshot(RunScoreCalculator.Evaluate(
            new RunIdentity(settings.RunId, settings.Seed, commanderId, settings.Mode, settings.BreachDepth),
            new RunOutcome(outcome.Victory, outcome.ActReached, outcome.BattlesWon, outcome.ElitesDefeated, outcome.FloorsCleared),
            new RunPerformance(
                telemetry.Performance.RemainingHp,
                telemetry.Performance.MaxHp,
                telemetry.Performance.FinalSalvage,
                telemetry.Performance.DeckSize,
                telemetry.Performance.UpgradedCards,
                telemetry.Performance.EnchantedCards,
                telemetry.Performance.EquippedGearCount),
            new RunBuildSummary(telemetry.Build.RelicIds, telemetry.Build.DeckCardIds)));
    }

    /// <summary>Remaining hull percentage rounded to the nearest whole percent via <see cref="RunScoreCalculator"/>.</summary>
    public static int HullIntegrityPercent(RunPerformanceSnapshot performance)
    {
        ArgumentNullException.ThrowIfNull(performance);
        return RunScoreCalculator.HullIntegrityPercent(new RunPerformance(
            performance.RemainingHp,
            performance.MaxHp,
            performance.FinalSalvage,
            performance.DeckSize,
            performance.UpgradedCards,
            performance.EnchantedCards,
            performance.EquippedGearCount));
    }

    /// <summary>Bosses defeated during the expedition via <see cref="RunScoreCalculator"/>.</summary>
    public static int BossesDefeated(RunOutcomeSnapshot outcome)
    {
        ArgumentNullException.ThrowIfNull(outcome);
        return RunScoreCalculator.BossesDefeated(new RunOutcome(
            outcome.Victory,
            outcome.ActReached,
            outcome.BattlesWon,
            outcome.ElitesDefeated,
            outcome.FloorsCleared));
    }

    internal static RunHistoryEntry ToHistoryEntry(RunSnapshot run, DateTimeOffset completedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(run);
        return new RunHistoryEntry(
            ToIdentity(run),
            ToOutcome(run),
            ToPerformance(run),
            ToBuild(run),
            completedAtUtc);
    }

    internal static RunScoreSnapshot Evaluate(RunHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return ToSnapshot(RunScoreCalculator.Evaluate(entry));
    }

    internal static RunScoreSnapshot ToSnapshot(RunScoreBreakdown breakdown) => new(
        breakdown.BaseAndMasteryPoints,
        breakdown.FeatPoints,
        breakdown.DepthMultiplierPercent,
        breakdown.TotalScore,
        breakdown.Grade,
        [.. breakdown.Lines.Select(static l => new RunScoreLineSnapshot(l.Kind, l.Count, l.Points))],
        [.. breakdown.Feats.Select(static f => new RunScoreFeatSnapshot(f.Kind, f.Points))]);

    private static RunIdentity ToIdentity(RunSnapshot run) => new(
        RunId: run.Settings.RunId,
        Seed: run.Settings.Seed,
        CommanderId: run.Commander.Definition.Id,
        Mode: run.Settings.Mode,
        BreachDepth: run.Settings.BreachDepth);

    private static RunOutcome ToOutcome(RunSnapshot run) => new(
        Victory: run.Phase == RunPhase.Victory,
        ActReached: run.Progress.ActNumber,
        BattlesWon: run.Progress.BattlesWon,
        ElitesDefeated: run.Progress.ElitesDefeated,
        FloorsCleared: run.Progress.FloorsCleared);

    private static RunPerformance ToPerformance(RunSnapshot run)
    {
        IReadOnlyList<RunCardSnapshot> deck = run.Inventory.Deck;
        int upgraded = deck.Count(static c => c.Loadout.UpgradeLevel > 0);
        int enchanted = deck.Count(static c => c.Loadout.Enchantment is not null);
        int gear = run.Commander.EquippedItemIds.Count + deck.Sum(static c => c.Loadout.Gear.EquippedItemIds.Count);
        return new RunPerformance(
            RemainingHp: run.Phase == RunPhase.Defeat ? 0 : run.Commander.CurrentHp,
            MaxHp: run.Commander.MaxHp,
            FinalSalvage: run.Inventory.Salvage,
            DeckSize: deck.Count,
            UpgradedCards: upgraded,
            EnchantedCards: enchanted,
            EquippedGearCount: gear);
    }

    private static RunBuildSummary ToBuild(RunSnapshot run) => new(
        [.. run.Inventory.Relics.Select(static r => r.Id)],
        [.. run.Inventory.Deck.Select(static c => c.Definition.Id)]);
}
