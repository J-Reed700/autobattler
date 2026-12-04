using System.Collections.Immutable;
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
        ImmutableDictionary<CommanderDefId, int> highestDepthByCommander,
        int totalRuns,
        int totalVictories,
        ImmutableArray<RunHistoryEntry> recentRuns,
        ImmutableArray<CosmeticDefId> unlockedCosmeticIds,
        ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander)
    {
        HighestDepthByCommander = highestDepthByCommander;
        TotalRuns = totalRuns;
        TotalVictories = totalVictories;
        RecentRuns = recentRuns;
        UnlockedCosmeticIds = unlockedCosmeticIds;
        EquippedCosmeticsByCommander = equippedCosmeticsByCommander;
    }

    public static MetaProfile Empty => new(
        highestDepthByCommander: ImmutableDictionary<CommanderDefId, int>.Empty,
        totalRuns: 0,
        totalVictories: 0,
        recentRuns: ImmutableArray<RunHistoryEntry>.Empty,
        unlockedCosmeticIds: ImmutableArray<CosmeticDefId>.Empty,
        equippedCosmeticsByCommander: ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>.Empty);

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
            highestDepthByCommander.ToImmutableDictionary(),
            totalRuns,
            totalVictories,
            [.. recentRuns],
            [.. unlockedCosmeticIds],
            equippedCosmeticsByCommander.ToImmutableDictionary(
                static byCommander => byCommander.Key,
                static byCommander => (IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>)byCommander.Value.ToImmutableDictionary()));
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
            : ImmutableDictionary<CosmeticSlot, CosmeticDefId>.Empty;

    public MetaProfile RecordRun(RunHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        if (RecentRuns.Any(existing => existing.Identity.RunId == entry.Identity.RunId))
        {
            return this;
        }

        ImmutableDictionary<CommanderDefId, int> byCommander =
            HighestDepthByCommander is ImmutableDictionary<CommanderDefId, int> immutable
                ? immutable
                : HighestDepthByCommander.ToImmutableDictionary();
        if (entry.Outcome.Victory)
        {
            RunIdentity run = entry.Identity;
            byCommander = byCommander.SetItem(
                run.CommanderId,
                byCommander.TryGetValue(run.CommanderId, out int existing) ? Math.Max(existing, run.BreachDepth) : run.BreachDepth);
        }

        int keepExistingCount = Math.Min(MaxRecentRuns - 1, RecentRuns.Count);
        ImmutableArray<RunHistoryEntry>.Builder updatedRecent = ImmutableArray.CreateBuilder<RunHistoryEntry>(keepExistingCount + 1);
        updatedRecent.Add(entry);
        for (int i = 0; i < keepExistingCount; i++)
        {
            updatedRecent.Add(RecentRuns[i]);
        }

        return this with
        {
            HighestDepthByCommander = byCommander,
            TotalRuns = TotalRuns + 1,
            TotalVictories = TotalVictories + (entry.Outcome.Victory ? 1 : 0),
            RecentRuns = updatedRecent.MoveToImmutable()
        };
    }

    public bool Equals(MetaProfile? other) =>
        other is not null &&
        TotalRuns == other.TotalRuns &&
        TotalVictories == other.TotalVictories &&
        RecentRuns.SequenceEqual(other.RecentRuns) &&
        UnlockedCosmeticIds.SequenceEqual(other.UnlockedCosmeticIds) &&
        DictionariesEqual(HighestDepthByCommander, other.HighestDepthByCommander) &&
        EquippedDictionariesEqual(EquippedCosmeticsByCommander, other.EquippedCosmeticsByCommander);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(TotalRuns);
        hash.Add(TotalVictories);
        foreach (RunHistoryEntry entry in RecentRuns)
        {
            hash.Add(entry);
        }

        foreach (CosmeticDefId unlocked in UnlockedCosmeticIds)
        {
            hash.Add(unlocked);
        }

        foreach (KeyValuePair<CommanderDefId, int> pair in HighestDepthByCommander.OrderBy(static p => p.Key.Value, StringComparer.Ordinal))
        {
            hash.Add(pair.Key);
            hash.Add(pair.Value);
        }

        foreach (KeyValuePair<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> pair in
            EquippedCosmeticsByCommander.OrderBy(static p => p.Key.Value, StringComparer.Ordinal))
        {
            hash.Add(pair.Key);
            foreach (KeyValuePair<CosmeticSlot, CosmeticDefId> slot in pair.Value.OrderBy(static s => (int)s.Key))
            {
                hash.Add(slot.Key);
                hash.Add(slot.Value);
            }
        }

        return hash.ToHashCode();
    }

    private CosmeticDefId? WornInSlot(CommanderDefId commanderId, CosmeticSlot slot) =>
        GetEquippedCosmetics(commanderId).TryGetValue(slot, out CosmeticDefId worn) ? worn : null;

    /// <summary>This profile with the commander's slot holding the cosmetic, or emptied when it is null.</summary>
    private MetaProfile WithSlot(CommanderDefId commanderId, CosmeticSlot slot, CosmeticDefId? cosmeticId)
    {
        ImmutableDictionary<CosmeticSlot, CosmeticDefId> commanderSlots =
            GetEquippedCosmetics(commanderId).ToImmutableDictionary();
        commanderSlots = cosmeticId.HasValue ? commanderSlots.SetItem(slot, cosmeticId.Value) : commanderSlots.Remove(slot);
        ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> updatedAll =
            EquippedCosmeticsByCommander is ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> immutable
                ? immutable
                : EquippedCosmeticsByCommander.ToImmutableDictionary();
        updatedAll = commanderSlots.Count == 0
            ? updatedAll.Remove(commanderId)
            : updatedAll.SetItem(commanderId, commanderSlots);
        return this with { EquippedCosmeticsByCommander = updatedAll };
    }

    private static bool DictionariesEqual<TKey, TValue>(
        IReadOnlyDictionary<TKey, TValue> left,
        IReadOnlyDictionary<TKey, TValue> right)
        where TKey : notnull =>
        left.Count == right.Count &&
        left.All(pair => right.TryGetValue(pair.Key, out TValue? value) && EqualityComparer<TValue>.Default.Equals(pair.Value, value));

    private static bool EquippedDictionariesEqual(
        IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> left,
        IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> right) =>
        left.Count == right.Count &&
        left.All(pair => right.TryGetValue(pair.Key, out IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>? slots) &&
            DictionariesEqual(pair.Value, slots));
}
