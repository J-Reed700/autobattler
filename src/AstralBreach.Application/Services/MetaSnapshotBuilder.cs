using System.Collections.Frozen;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>Copies the player's meta profile into a snapshot, naming each run's commander as the catalog does now.</summary>
internal static class MetaSnapshotBuilder
{
    public static MetaSnapshot Build(MetaProfile profile, IContentCatalog catalog) => new(
        new RunRecordsSnapshot(
            profile.TotalRuns,
            profile.TotalVictories,
            profile.HighestBreachDepthCleared,
            profile.HighestDepthByCommander.ToFrozenDictionary()),
        [.. profile.RecentRuns.Select(entry => ToSnapshot(entry, catalog))],
        MetaProfile.MaxRecentRuns,
        RunActs.Total,
        Cosmetics(profile));

    private static RunHistorySnapshot ToSnapshot(RunHistoryEntry entry, IContentCatalog catalog) => new(
        new RunSettingsSnapshot(entry.Identity.RunId, entry.Identity.Seed, entry.Identity.Mode, entry.Identity.BreachDepth),
        entry.Identity.CommanderId,
        catalog.Commanders[entry.Identity.CommanderId].Name,
        new RunOutcomeSnapshot(entry.Outcome.Victory, entry.Outcome.ActReached, entry.Outcome.BattlesWon, entry.Outcome.ElitesDefeated),
        entry.CompletedAtUtc);

    private static HeroCosmeticsSnapshot Cosmetics(MetaProfile profile) => new(
        profile.UnlockedCosmeticIds.ToFrozenSet(),
        profile.EquippedCosmeticsByCommander.ToFrozenDictionary());
}
