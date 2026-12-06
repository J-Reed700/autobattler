using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// Cross-run meta-progression profile tracking lifetime commander records, win streaks,
/// recent and top-ranked Breach Leaderboard runs, and strictly cosmetic Hero trophies.
/// </summary>
public sealed record MetaProfile
{
    public const int MaxRecentRuns = 20;
    public const int MaxLeaderboardRuns = 50;

    private MetaProfile(
        ImmutableDictionary<CommanderDefId, CommanderRecord> commanderRecords,
        WinStreaks streaks,
        ImmutableArray<RunHistoryEntry> recordedRuns,
        ImmutableArray<CosmeticDefId> unlockedCosmeticIds,
        ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander)
    {
        CommanderRecords = commanderRecords;
        Streaks = streaks;
        RecordedRuns = recordedRuns;
        RecentRuns = [.. recordedRuns.Take(MaxRecentRuns)];
        LeaderboardRuns = [.. recordedRuns.Order(LeaderboardRanker.Instance).Take(MaxLeaderboardRuns)];
        HighestDepthByCommander = BuildHighestDepthByCommander(commanderRecords);
        UnlockedCosmeticIds = unlockedCosmeticIds;
        EquippedCosmeticsByCommander = equippedCosmeticsByCommander;
    }

    public static MetaProfile Empty => new(
        commanderRecords: ImmutableDictionary<CommanderDefId, CommanderRecord>.Empty,
        streaks: WinStreaks.Empty,
        recordedRuns: ImmutableArray<RunHistoryEntry>.Empty,
        unlockedCosmeticIds: ImmutableArray<CosmeticDefId>.Empty,
        equippedCosmeticsByCommander: ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>.Empty);

    /// <summary>Lifetime career aggregates keyed by commander.</summary>
    public IReadOnlyDictionary<CommanderDefId, CommanderRecord> CommanderRecords { get; private init; }

    /// <summary>Current and all-time best consecutive victory streaks.</summary>
    public WinStreaks Streaks { get; private init; }

    /// <summary>Deduplicated union of the latest runs and top-ranked leaderboard runs, newest recorded first.</summary>
    public IReadOnlyList<RunHistoryEntry> RecordedRuns { get; private init; }

    /// <summary>The highest Breach Depth each commander has won a run at; a commander who never won has no entry.</summary>
    public IReadOnlyDictionary<CommanderDefId, int> HighestDepthByCommander { get; private init; }

    /// <summary>The highest Breach Depth any commander has won a run at, or null when no run has been won.</summary>
    public int? HighestBreachDepthCleared => HighestDepthByCommander.Count == 0 ? null : HighestDepthByCommander.Values.Max();

    public int TotalRuns => CommanderRecords.Values.Sum(static record => record.Runs);

    public int TotalVictories => CommanderRecords.Values.Sum(static record => record.Victories);

    /// <summary>Highest evaluated total score across all recorded runs, or 0 when no runs have been completed.</summary>
    public int BestScore => CommanderRecords.Count == 0 ? 0 : CommanderRecords.Values.Max(static record => record.BestScore);

    /// <summary>Highest grade achieved across all recorded runs, or null when no runs have been completed.</summary>
    public RunGrade? BestGrade => TotalRuns == 0 ? null : RunScoreCalculator.GradeFor(BestScore);

    /// <summary>The latest finished runs, newest first, at most <see cref="MaxRecentRuns"/>.</summary>
    public IReadOnlyList<RunHistoryEntry> RecentRuns { get; private init; }

    /// <summary>The top finished runs ordered by <see cref="LeaderboardRanker"/>, at most <see cref="MaxLeaderboardRuns"/>.</summary>
    public IReadOnlyList<RunHistoryEntry> LeaderboardRuns { get; private init; }

    public IReadOnlyList<CosmeticDefId> UnlockedCosmeticIds { get; private init; }

    /// <summary>What each commander wears, by slot; a commander wearing nothing has no entry.</summary>
    public IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> EquippedCosmeticsByCommander { get; private init; }

    /// <summary>
    /// Restores a saved profile, refusing one that recording runs and dressing commanders can't produce or that refers to
    /// content <paramref name="content"/> doesn't define.
    /// </summary>
    /// <exception cref="UnreachableStateException">The profile breaks one of the rules in <see cref="MetaProfileRules"/>.</exception>
    /// <exception cref="UnknownContentException">The profile refers to content <paramref name="content"/> doesn't define.</exception>
    public static MetaProfile Restore(
        IReadOnlyDictionary<CommanderDefId, CommanderRecord> commanderRecords,
        WinStreaks streaks,
        IReadOnlyList<RunHistoryEntry> recordedRuns,
        IReadOnlyList<CosmeticDefId> unlockedCosmeticIds,
        IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander,
        IContentDefinitions content)
    {
        ArgumentNullException.ThrowIfNull(commanderRecords);
        ArgumentNullException.ThrowIfNull(streaks);
        ArgumentNullException.ThrowIfNull(recordedRuns);
        ArgumentNullException.ThrowIfNull(unlockedCosmeticIds);
        ArgumentNullException.ThrowIfNull(equippedCosmeticsByCommander);
        ArgumentNullException.ThrowIfNull(content);

        ImmutableDictionary<CommanderDefId, CommanderRecord> immutableRecords = commanderRecords.ToImmutableDictionary();
        ImmutableArray<RunHistoryEntry> immutableRuns = [.. recordedRuns];
        ImmutableArray<CosmeticDefId> immutableUnlocked = [.. unlockedCosmeticIds];
        ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> immutableEquipped =
            equippedCosmeticsByCommander.ToImmutableDictionary(
                static byCommander => byCommander.Key,
                static byCommander => (IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>)byCommander.Value.ToImmutableDictionary());

        MetaProfileRules.Check(immutableRecords, streaks, immutableRuns, immutableUnlocked, immutableEquipped, content);
        MetaProfileContentReferences.Check(immutableRecords, immutableRuns, immutableUnlocked, immutableEquipped, content);
        return new MetaProfile(immutableRecords, streaks, immutableRuns, immutableUnlocked, immutableEquipped);
    }

    /// <summary>Returns the 1-based overall leaderboard rank of <paramref name="runId"/>, or null if not retained in the top list.</summary>
    public int? RankOf(RunId runId)
    {
        for (int i = 0; i < LeaderboardRuns.Count; i++)
        {
            if (LeaderboardRuns[i].Identity.RunId == runId)
            {
                return i + 1;
            }
        }

        return null;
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
        if (RecordedRuns.Any(existing => existing.Identity.RunId == entry.Identity.RunId))
        {
            return this;
        }

        int score = RunScoreCalculator.Evaluate(entry).TotalScore;
        ImmutableDictionary<CommanderDefId, CommanderRecord> updatedRecords = UpdateRecords(entry, score);
        WinStreaks updatedStreaks = entry.Outcome.Victory ? Streaks.AfterVictory() : Streaks.AfterDefeat();
        ImmutableArray<RunHistoryEntry> retainedRuns = RetainRuns(entry);

        return new MetaProfile(
            updatedRecords,
            updatedStreaks,
            retainedRuns,
            [.. UnlockedCosmeticIds],
            AsImmutableEquipped());
    }

    public bool Equals(MetaProfile? other) =>
        other is not null &&
        Streaks == other.Streaks &&
        RecordedRuns.SequenceEqual(other.RecordedRuns) &&
        UnlockedCosmeticIds.SequenceEqual(other.UnlockedCosmeticIds) &&
        DictionariesEqual(CommanderRecords, other.CommanderRecords) &&
        EquippedDictionariesEqual(EquippedCosmeticsByCommander, other.EquippedCosmeticsByCommander);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Streaks);
        foreach (RunHistoryEntry entry in RecordedRuns)
        {
            hash.Add(entry);
        }

        foreach (CosmeticDefId unlocked in UnlockedCosmeticIds)
        {
            hash.Add(unlocked);
        }

        foreach (KeyValuePair<CommanderDefId, CommanderRecord> pair in CommanderRecords.OrderBy(static p => p.Key.Value, StringComparer.Ordinal))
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

    private ImmutableDictionary<CommanderDefId, CommanderRecord> UpdateRecords(RunHistoryEntry entry, int score)
    {
        ImmutableDictionary<CommanderDefId, CommanderRecord> records =
            CommanderRecords is ImmutableDictionary<CommanderDefId, CommanderRecord> immutable
                ? immutable
                : CommanderRecords.ToImmutableDictionary();
        CommanderDefId commanderId = entry.Identity.CommanderId;
        CommanderRecord next = records.TryGetValue(commanderId, out CommanderRecord? existing)
            ? existing.WithRun(entry, score)
            : CommanderRecord.FromFirstRun(entry, score);
        return records.SetItem(commanderId, next);
    }

    private ImmutableArray<RunHistoryEntry> RetainRuns(RunHistoryEntry newest)
    {
        List<RunHistoryEntry> candidates = new(RecordedRuns.Count + 1) { newest };
        candidates.AddRange(RecordedRuns);
        HashSet<RunId> topIds = candidates
            .Order(LeaderboardRanker.Instance)
            .Take(MaxLeaderboardRuns)
            .Select(static e => e.Identity.RunId)
            .ToHashSet();

        List<RunHistoryEntry> retained = new(candidates.Count);
        for (int i = 0; i < candidates.Count; i++)
        {
            RunHistoryEntry item = candidates[i];
            if (i < MaxRecentRuns || topIds.Contains(item.Identity.RunId))
            {
                retained.Add(item);
            }
        }

        return [.. retained];
    }

    private static ImmutableDictionary<CommanderDefId, int> BuildHighestDepthByCommander(
        ImmutableDictionary<CommanderDefId, CommanderRecord> commanderRecords)
    {
        ImmutableDictionary<CommanderDefId, int>.Builder depths = ImmutableDictionary.CreateBuilder<CommanderDefId, int>();
        foreach ((CommanderDefId commanderId, CommanderRecord record) in commanderRecords)
        {
            if (record.HighestDepthCleared is int cleared)
            {
                depths.Add(commanderId, cleared);
            }
        }

        return depths.ToImmutable();
    }

    private ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> AsImmutableEquipped() =>
        EquippedCosmeticsByCommander is ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> immutable
            ? immutable
            : EquippedCosmeticsByCommander.ToImmutableDictionary();

    private CosmeticDefId? WornInSlot(CommanderDefId commanderId, CosmeticSlot slot) =>
        GetEquippedCosmetics(commanderId).TryGetValue(slot, out CosmeticDefId worn) ? worn : null;

    /// <summary>This profile with the commander's slot holding the cosmetic, or emptied when it is null.</summary>
    private MetaProfile WithSlot(CommanderDefId commanderId, CosmeticSlot slot, CosmeticDefId? cosmeticId)
    {
        ImmutableDictionary<CosmeticSlot, CosmeticDefId> commanderSlots =
            GetEquippedCosmetics(commanderId).ToImmutableDictionary();
        commanderSlots = cosmeticId.HasValue ? commanderSlots.SetItem(slot, cosmeticId.Value) : commanderSlots.Remove(slot);
        ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> updatedAll = AsImmutableEquipped();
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
