using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// Cross-run meta-progression profile tracking highest cleared Breach Depths,
/// recent run history, and unlocked/equipped strictly cosmetic Hero trophies.
/// </summary>
public sealed record MetaProfile
{
    public const int MaxRecentRuns = 20;

    private MetaProfile(
        IReadOnlyDictionary<CommanderDefId, int> highestDepthByCommander,
        int totalRuns,
        int totalVictories,
        IReadOnlyList<RunHistoryEntry> recentRuns,
        IReadOnlyList<CosmeticDefId> unlockedCosmeticIds,
        IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander)
    {
        HighestDepthByCommander = highestDepthByCommander;
        TotalRuns = totalRuns;
        TotalVictories = totalVictories;
        RecentRuns = recentRuns;
        UnlockedCosmeticIds = unlockedCosmeticIds;
        EquippedCosmeticsByCommander = equippedCosmeticsByCommander;
    }

    public static MetaProfile Empty => new(
        highestDepthByCommander: new Dictionary<CommanderDefId, int>(),
        totalRuns: 0,
        totalVictories: 0,
        recentRuns: [],
        unlockedCosmeticIds: [],
        equippedCosmeticsByCommander: new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>());

    /// <summary>The highest Breach Depth each commander has won a run at; a commander who never won has no entry.</summary>
    public IReadOnlyDictionary<CommanderDefId, int> HighestDepthByCommander { get; private init; }

    /// <summary>The highest Breach Depth any commander has won a run at, or null when no run has been won.</summary>
    public int? HighestBreachDepthCleared => HighestDepthByCommander.Count == 0 ? null : HighestDepthByCommander.Values.Max();

    public int TotalRuns { get; private init; }

    public int TotalVictories { get; private init; }

    /// <summary>The latest finished runs, newest first, at most <see cref="MaxRecentRuns"/>.</summary>
    public IReadOnlyList<RunHistoryEntry> RecentRuns { get; private init; }

    public IReadOnlyList<CosmeticDefId> UnlockedCosmeticIds { get; private init; }

    /// <summary>What each commander wears, by slot; a commander wearing nothing has no entry.</summary>
    public IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> EquippedCosmeticsByCommander { get; private init; }

    /// <summary>
    /// Restores a saved profile, refusing one that recording runs and dressing commanders can't produce or that refers to
    /// commanders or cosmetics <paramref name="content"/> doesn't define.
    /// </summary>
    /// <exception cref="UnreachableStateException">The profile breaks one of the rules in <see cref="MetaProfileRules"/>.</exception>
    /// <exception cref="UnknownContentException">The profile refers to content <paramref name="content"/> doesn't define.</exception>
    public static MetaProfile Restore(
        IReadOnlyDictionary<CommanderDefId, int> highestDepthByCommander,
        int totalRuns,
        int totalVictories,
        IReadOnlyList<RunHistoryEntry> recentRuns,
        IReadOnlyList<CosmeticDefId> unlockedCosmeticIds,
        IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander,
        IContentDefinitions content)
    {
        ArgumentNullException.ThrowIfNull(content);
        var profile = new MetaProfile(
            new Dictionary<CommanderDefId, int>(highestDepthByCommander),
            totalRuns,
            totalVictories,
            [.. recentRuns],
            [.. unlockedCosmeticIds],
            equippedCosmeticsByCommander.ToDictionary(
                static byCommander => byCommander.Key,
                static byCommander => (IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>)new Dictionary<CosmeticSlot, CosmeticDefId>(byCommander.Value)));
        MetaProfileRules.Check(profile, content);
        MetaProfileContentReferences.Check(profile, content);
        return profile;
    }

    public bool IsCosmeticUnlocked(CosmeticDefId id) => UnlockedCosmeticIds.Contains(id);

    public MetaProfile UnlockCosmetic(CosmeticDefId id) =>
        IsCosmeticUnlocked(id) ? this : this with { UnlockedCosmeticIds = [.. UnlockedCosmeticIds, id] };

    /// <summary>
    /// Dresses the commander in the cosmetic, in the slot it is made for. Returns this profile when the commander wears it
    /// already.
    /// </summary>
    /// <exception cref="InvalidOperationException">The cosmetic hasn't been unlocked.</exception>
    public MetaProfile EquipCosmetic(CommanderDefId commanderId, HeroCosmeticDefinition cosmetic)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        if (!IsCosmeticUnlocked(cosmetic.Id))
        {
            throw new InvalidOperationException($"Cosmetic '{cosmetic.Id.Value}' can't be equipped before it is unlocked.");
        }

        return WornInSlot(commanderId, cosmetic.Slot) == cosmetic.Id ? this : WithSlot(commanderId, cosmetic.Slot, cosmetic.Id);
    }

    /// <summary>Empties the commander's slot. Returns this profile when the slot is empty already.</summary>
    public MetaProfile ClearCosmetic(CommanderDefId commanderId, CosmeticSlot slot) =>
        WornInSlot(commanderId, slot) is null ? this : WithSlot(commanderId, slot, cosmeticId: null);

    public IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> GetEquippedCosmetics(CommanderDefId commanderId) =>
        EquippedCosmeticsByCommander.TryGetValue(commanderId, out IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>? slots)
            ? slots
            : new Dictionary<CosmeticSlot, CosmeticDefId>();

    public MetaProfile RecordRun(RunHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);

        for (int i = 0; i < RecentRuns.Count; i++)
        {
            if (string.Equals(RecentRuns[i].Identity.RunId, entry.Identity.RunId, StringComparison.Ordinal))
            {
                return this;
            }
        }

        var byCommander = new Dictionary<CommanderDefId, int>(HighestDepthByCommander);
        if (entry.Outcome.Victory)
        {
            RunIdentity run = entry.Identity;
            byCommander[run.CommanderId] = byCommander.TryGetValue(run.CommanderId, out int existing)
                ? Math.Max(existing, run.BreachDepth)
                : run.BreachDepth;
        }

        int keepExistingCount = Math.Min(MaxRecentRuns - 1, RecentRuns.Count);
        var updatedRecent = new List<RunHistoryEntry>(keepExistingCount + 1) { entry };
        for (int i = 0; i < keepExistingCount; i++)
        {
            updatedRecent.Add(RecentRuns[i]);
        }

        return this with
        {
            HighestDepthByCommander = byCommander,
            TotalRuns = TotalRuns + 1,
            TotalVictories = TotalVictories + (entry.Outcome.Victory ? 1 : 0),
            RecentRuns = updatedRecent
        };
    }

    private CosmeticDefId? WornInSlot(CommanderDefId commanderId, CosmeticSlot slot) =>
        GetEquippedCosmetics(commanderId).TryGetValue(slot, out CosmeticDefId worn) ? worn : null;

    /// <summary>This profile with the commander's slot holding the cosmetic, or emptied when it is null.</summary>
    private MetaProfile WithSlot(CommanderDefId commanderId, CosmeticSlot slot, CosmeticDefId? cosmeticId)
    {
        var commanderSlots = new Dictionary<CosmeticSlot, CosmeticDefId>(GetEquippedCosmetics(commanderId));
        if (cosmeticId.HasValue)
        {
            commanderSlots[slot] = cosmeticId.Value;
        }
        else
        {
            commanderSlots.Remove(slot);
        }

        var updatedAll = new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>(EquippedCosmeticsByCommander);
        if (commanderSlots.Count == 0)
        {
            updatedAll.Remove(commanderId);
        }
        else
        {
            updatedAll[commanderId] = commanderSlots;
        }

        return this with { EquippedCosmeticsByCommander = updatedAll };
    }
}
