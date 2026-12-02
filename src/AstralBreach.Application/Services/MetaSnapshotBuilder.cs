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
        MetaProfile.MaxRecentRuns,
        RunActs.Total,
        Cosmetics(profile));

    private static RunHistorySnapshot ToSnapshot(RunHistoryEntry entry) => new(
        new RunSettingsSnapshot(entry.Identity.RunId, entry.Identity.Seed, entry.Identity.Mode, entry.Identity.BreachDepth),
        entry.Identity.CommanderId,
        entry.CommanderName,
        new RunOutcomeSnapshot(entry.Outcome.Victory, entry.Outcome.ActReached, entry.Outcome.BattlesWon, entry.Outcome.ElitesDefeated),
        entry.CompletedAtUtc);

    private static HeroCosmeticsSnapshot Cosmetics(MetaProfile profile) => new(
        profile.UnlockedCosmeticIds.ToFrozenSet(),
        profile.EquippedCosmeticsByCommander.ToFrozenDictionary());
}
