using System.Collections.Frozen;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>Copies the player's meta profile into a snapshot.</summary>
internal static class MetaSnapshotBuilder
{
    public static MetaSnapshot Build(MetaProfile profile) => new(
        new RunRecordsSnapshot(
            profile.TotalRuns,
            profile.TotalVictories,
            profile.HighestBreachDepthCleared,
            profile.HighestDepthByCommander.ToFrozenDictionary()),
        [.. profile.RecentRuns.Select(ToSnapshot)],
        RunAggregate.TotalActs,
        Cosmetics(profile));

    private static RunHistorySnapshot ToSnapshot(RunHistoryEntry entry) => new(
        new RunSettingsSnapshot(entry.RunId, entry.Seed, entry.Mode, entry.BreachDepth),
        entry.CommanderId,
        entry.CommanderName,
        new RunOutcomeSnapshot(entry.Victory, entry.ActReached, entry.BattlesWon, entry.ElitesDefeated),
        entry.CompletedAtUtc);

    private static HeroCosmeticsSnapshot Cosmetics(MetaProfile profile) => new(
        profile.UnlockedCosmeticIds.ToFrozenSet(),
        profile.EquippedCosmeticsByCommander.ToFrozenDictionary());
}
