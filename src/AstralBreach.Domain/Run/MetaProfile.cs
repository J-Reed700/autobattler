using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Immutable summary of a single completed campaign run for meta-progression history.
/// </summary>
public sealed record RunHistoryEntry(
    string RunId,
    ulong Seed,
    CommanderDefId CommanderId,
    string CommanderName,
    BattleModeKind Mode,
    int BreachDepth,
    bool Victory,
    int ActReached,
    int BattlesWon,
    int ElitesDefeated,
    DateTimeOffset CompletedAtUtc);

/// <summary>
/// Cross-run meta-progression profile tracking highest cleared Breach Depths,
/// recent run history, and unlocked/equipped strictly cosmetic Hero trophies.
/// </summary>
public sealed record MetaProfile(
    int HighestBreachDepthCleared,
    IReadOnlyDictionary<string, int> HighestDepthByCommander,
    int TotalRuns,
    int TotalVictories,
    IReadOnlyList<RunHistoryEntry> RecentRuns,
    IReadOnlyList<CosmeticDefId>? UnlockedCosmeticIds = null,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, CosmeticDefId>>? EquippedCosmeticsByCommander = null)
{
    public const int MaxRecentRuns = 20;

    public static MetaProfile Empty => new(
        HighestBreachDepthCleared: -1,
        HighestDepthByCommander: new Dictionary<string, int>(StringComparer.Ordinal),
        TotalRuns: 0,
        TotalVictories: 0,
        RecentRuns: [],
        UnlockedCosmeticIds: [],
        EquippedCosmeticsByCommander: new Dictionary<string, IReadOnlyDictionary<string, CosmeticDefId>>(StringComparer.Ordinal));

    public IReadOnlyList<CosmeticDefId> SafeUnlockedCosmeticIds => UnlockedCosmeticIds ?? [];

    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, CosmeticDefId>> SafeEquippedCosmeticsByCommander =>
        EquippedCosmeticsByCommander ?? new Dictionary<string, IReadOnlyDictionary<string, CosmeticDefId>>(StringComparer.Ordinal);

    public bool IsCosmeticUnlocked(CosmeticDefId id)
    {
        IReadOnlyList<CosmeticDefId> unlocked = SafeUnlockedCosmeticIds;
        for (int i = 0; i < unlocked.Count; i++)
        {
            if (unlocked[i] == id)
            {
                return true;
            }
        }

        return false;
    }

    public MetaProfile UnlockCosmetic(CosmeticDefId id)
    {
        if (string.IsNullOrWhiteSpace(id.Value) || IsCosmeticUnlocked(id))
        {
            return this;
        }

        var updated = new List<CosmeticDefId>(SafeUnlockedCosmeticIds.Count + 1);
        updated.AddRange(SafeUnlockedCosmeticIds);
        updated.Add(id);

        return this with
        {
            UnlockedCosmeticIds = updated
        };
    }

    public MetaProfile EquipCosmetic(CommanderDefId commanderId, CosmeticSlot slot, CosmeticDefId? cosmeticId)
    {
        if (cosmeticId.HasValue && !IsCosmeticUnlocked(cosmeticId.Value))
        {
            return this;
        }

        var updatedAll = new Dictionary<string, IReadOnlyDictionary<string, CosmeticDefId>>(StringComparer.Ordinal);
        foreach ((string cmdKey, IReadOnlyDictionary<string, CosmeticDefId> slotMap) in SafeEquippedCosmeticsByCommander)
        {
            updatedAll[cmdKey] = new Dictionary<string, CosmeticDefId>(slotMap, StringComparer.OrdinalIgnoreCase);
        }

        string commanderKey = commanderId.Value;
        var commanderSlots = updatedAll.TryGetValue(commanderKey, out IReadOnlyDictionary<string, CosmeticDefId>? existing)
            ? new Dictionary<string, CosmeticDefId>(existing, StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, CosmeticDefId>(StringComparer.OrdinalIgnoreCase);

        string slotKey = slot.ToString();
        if (cosmeticId.HasValue)
        {
            commanderSlots[slotKey] = cosmeticId.Value;
        }
        else
        {
            commanderSlots.Remove(slotKey);
        }

        if (commanderSlots.Count == 0)
        {
            updatedAll.Remove(commanderKey);
        }
        else
        {
            updatedAll[commanderKey] = commanderSlots;
        }

        return this with
        {
            EquippedCosmeticsByCommander = updatedAll
        };
    }

    public IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> GetEquippedCosmetics(CommanderDefId commanderId)
    {
        if (!SafeEquippedCosmeticsByCommander.TryGetValue(commanderId.Value, out IReadOnlyDictionary<string, CosmeticDefId>? rawSlots) ||
            rawSlots.Count == 0)
        {
            return new Dictionary<CosmeticSlot, CosmeticDefId>();
        }

        var resolved = new Dictionary<CosmeticSlot, CosmeticDefId>();
        foreach ((string slotKey, CosmeticDefId cosId) in rawSlots)
        {
            if (Enum.TryParse<CosmeticSlot>(slotKey, ignoreCase: true, out CosmeticSlot slot) &&
                IsCosmeticUnlocked(cosId))
            {
                resolved[slot] = cosId;
            }
        }

        return resolved;
    }

    public MetaProfile RecordRun(RunHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);

        for (int i = 0; i < RecentRuns.Count; i++)
        {
            if (string.Equals(RecentRuns[i].RunId, entry.RunId, StringComparison.Ordinal))
            {
                return this;
            }
        }

        int highestCleared = HighestBreachDepthCleared;
        var byCommander = new Dictionary<string, int>(HighestDepthByCommander, StringComparer.Ordinal);

        if (entry.Victory)
        {
            highestCleared = Math.Max(highestCleared, entry.BreachDepth);
            int previousForCommander = byCommander.TryGetValue(entry.CommanderId.Value, out int existing)
                ? existing
                : -1;
            byCommander[entry.CommanderId.Value] = Math.Max(previousForCommander, entry.BreachDepth);
        }

        int keepExistingCount = Math.Min(MaxRecentRuns - 1, RecentRuns.Count);
        var updatedRecent = new List<RunHistoryEntry>(keepExistingCount + 1) { entry };
        for (int i = 0; i < keepExistingCount; i++)
        {
            updatedRecent.Add(RecentRuns[i]);
        }

        return this with
        {
            HighestBreachDepthCleared = highestCleared,
            HighestDepthByCommander = byCommander,
            TotalRuns = TotalRuns + 1,
            TotalVictories = TotalVictories + (entry.Victory ? 1 : 0),
            RecentRuns = updatedRecent
        };
    }
}
