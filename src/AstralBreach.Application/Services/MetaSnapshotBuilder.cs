using System.Collections.Frozen;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>Copies the player's meta profile into a snapshot, resolving commander names and lifetime records from the catalog.</summary>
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
        MetaAnalyticsSnapshotBuilder.Build(profile, catalog),
        new MetaLimitsSnapshot(MetaProfile.MaxRecentRuns, MetaProfile.MaxLeaderboardRuns),
        Cosmetics(profile, catalog));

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
                new CommanderDepthRecordSnapshot(HighestCleared: null, ClearedDepths: []),
                new CommanderScoreBestSnapshot(Score: null, Grade: null),
                new CommanderCombatTotalsSnapshot(0, 0));
        }

        return new CommanderStandingSnapshot(
            commander.Id,
            commander.Name,
            record.Runs,
            record.Victories,
            new CommanderDepthRecordSnapshot(record.HighestDepthCleared, [.. record.ClearedDepths]),
            new CommanderScoreBestSnapshot(record.Best.Score, record.Best.Grade),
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
                new RunHullSnapshot(
                    entry.Performance.RemainingHp,
                    entry.Performance.MaxHp,
                    RunScoreCalculator.HullIntegrityPercent(entry.Performance)),
                entry.Performance.FinalSalvage,
                entry.Performance.DeckSize,
                entry.Performance.UpgradedCards,
                entry.Performance.EnchantedCards,
                entry.Performance.EquippedGearCount),
            new RunBuildSnapshot(entry.Build.RelicIds, entry.Build.DeckCardIds)),
        RunScoreSnapshotMapper.ToSnapshot(entry.Score),
        entry.CompletedAtUtc);

    private static HeroCosmeticsSnapshot Cosmetics(MetaProfile profile, IContentCatalog catalog)
    {
        Dictionary<CommanderDefId, ActiveCosmeticSetSnapshot> activeSets = [];
        foreach ((CommanderDefId commanderId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped) in profile.EquippedCosmeticsByCommander)
        {
            if (CosmeticSetRules.Evaluate(equipped, catalog) is { } active)
            {
                activeSets[commanderId] = new ActiveCosmeticSetSnapshot(
                    active.SetId,
                    active.EquippedCount,
                    active.TotalPieces,
                    active.HasResonance,
                    active.IsComplete);
            }
        }

        return new HeroCosmeticsSnapshot(
            profile.UnlockedCosmeticIds.ToFrozenSet(),
            profile.EquippedCosmeticsByCommander.ToFrozenDictionary(),
            activeSets.ToFrozenDictionary());
    }
}
