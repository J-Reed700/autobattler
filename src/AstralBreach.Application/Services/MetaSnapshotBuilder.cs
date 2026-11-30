using System.Collections.Frozen;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>Copies the player's meta profile into a snapshot.</summary>
internal static class MetaSnapshotBuilder
{
    public static MetaSnapshot Build(MetaProfile profile) => new(
        new RunRecordsSnapshot(
            profile.TotalRuns,
            profile.TotalVictories,
            profile.HighestBreachDepthCleared >= 0 ? profile.HighestBreachDepthCleared : null,
            profile.HighestDepthByCommander.ToFrozenDictionary(byCommander => new CommanderDefId(byCommander.Key), byCommander => byCommander.Value)),
        [.. profile.RecentRuns.Select(ToSnapshot)],
        RunAggregate.TotalActs,
        Cosmetics(profile));

    private static RunHistorySnapshot ToSnapshot(RunHistoryEntry entry) => new(
        new RunSettingsSnapshot(entry.RunId, entry.Seed, entry.Mode, entry.BreachDepth),
        entry.CommanderId,
        entry.CommanderName,
        new RunOutcomeSnapshot(entry.Victory, entry.ActReached, entry.BattlesWon, entry.ElitesDefeated),
        entry.CompletedAtUtc);

    private static HeroCosmeticsSnapshot Cosmetics(MetaProfile profile)
    {
        var equippedByCommander = new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>();
        foreach (string commanderKey in profile.SafeEquippedCosmeticsByCommander.Keys)
        {
            var commanderId = new CommanderDefId(commanderKey);
            IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped = profile.GetEquippedCosmetics(commanderId);
            if (equipped.Count > 0)
            {
                equippedByCommander[commanderId] = equipped;
            }
        }

        return new HeroCosmeticsSnapshot(profile.SafeUnlockedCosmeticIds.ToFrozenSet(), equippedByCommander.ToFrozenDictionary());
    }
}
