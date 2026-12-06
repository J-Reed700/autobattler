using System.Collections.Frozen;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>Copies the player's meta profile into a snapshot, resolving commander names and score breakdowns from the catalog.</summary>
internal static class MetaSnapshotBuilder
{
    public static MetaSnapshot Build(MetaProfile profile, IContentCatalog catalog) => new(
        new RunRecordsSnapshot(
            profile.TotalRuns,
            profile.TotalVictories,
            profile.HighestBreachDepthCleared,
            profile.HighestDepthByCommander.ToFrozenDictionary(),
            profile.BestScore,
            profile.BestGrade,
            new WinStreakSnapshot(profile.Streaks.Current, profile.Streaks.Best)),
        [.. profile.RecentRuns.Select(entry => ToHistorySnapshot(entry, catalog))],
        BuildLeaderboard(profile, catalog),
        BuildStandings(profile, catalog),
        new MetaLimitsSnapshot(MetaProfile.MaxRecentRuns, MetaProfile.MaxLeaderboardRuns, RunActs.Total),
        Cosmetics(profile));

    private static LeaderboardEntrySnapshot[] BuildLeaderboard(MetaProfile profile, IContentCatalog catalog)
    {
        IReadOnlyList<RunHistoryEntry> ranked = profile.LeaderboardRuns;
        var entries = new LeaderboardEntrySnapshot[ranked.Count];
        for (int i = 0; i < ranked.Count; i++)
        {
            entries[i] = new LeaderboardEntrySnapshot(i + 1, ToHistorySnapshot(ranked[i], catalog));
        }

        return entries;
    }

    private static IReadOnlyList<CommanderStandingSnapshot> BuildStandings(MetaProfile profile, IContentCatalog catalog) =>
    [
        .. catalog.Commanders.Values
            .OrderBy(static commander => commander.RosterOrder)
            .ThenBy(static commander => commander.Id.Value, StringComparer.Ordinal)
            .Select(commander => ToStanding(profile, commander))
    ];

    private static CommanderStandingSnapshot ToStanding(MetaProfile profile, CommanderDefinition commander)
    {
        if (!profile.CommanderRecords.TryGetValue(commander.Id, out CommanderRecord? record))
        {
            return new CommanderStandingSnapshot(
                commander.Id,
                commander.Name,
                Runs: 0,
                Victories: 0,
                HighestDepthCleared: null,
                new CommanderScoreBestSnapshot(0, Grade: null),
                new CommanderCombatTotalsSnapshot(0, 0));
        }

        return new CommanderStandingSnapshot(
            commander.Id,
            commander.Name,
            record.Runs,
            record.Victories,
            record.HighestDepthCleared,
            new CommanderScoreBestSnapshot(record.BestScore, RunScoreCalculator.GradeFor(record.BestScore)),
            new CommanderCombatTotalsSnapshot(record.TotalBattlesWon, record.TotalElitesDefeated));
    }

    private static RunHistorySnapshot ToHistorySnapshot(RunHistoryEntry entry, IContentCatalog catalog) => new(
        new RunSettingsSnapshot(entry.Identity.RunId, entry.Identity.Seed, entry.Identity.Mode, entry.Identity.BreachDepth),
        entry.Identity.CommanderId,
        catalog.Commanders[entry.Identity.CommanderId].Name,
        new RunOutcomeSnapshot(
            entry.Outcome.Victory,
            entry.Outcome.ActReached,
            entry.Outcome.BattlesWon,
            entry.Outcome.ElitesDefeated,
            entry.Outcome.FloorsCleared),
        new RunTelemetrySnapshot(
            new RunPerformanceSnapshot(
                entry.Performance.RemainingHp,
                entry.Performance.MaxHp,
                entry.Performance.FinalSalvage,
                entry.Performance.DeckSize,
                entry.Performance.UpgradedCards,
                entry.Performance.EnchantedCards,
                entry.Performance.EquippedGearCount),
            new RunBuildSnapshot(entry.Build.RelicIds, entry.Build.DeckCardIds)),
        RunScoreEvaluator.Evaluate(entry),
        entry.CompletedAtUtc);

    private static HeroCosmeticsSnapshot Cosmetics(MetaProfile profile) => new(
        profile.UnlockedCosmeticIds.ToFrozenSet(),
        profile.EquippedCosmeticsByCommander.ToFrozenDictionary());
}
