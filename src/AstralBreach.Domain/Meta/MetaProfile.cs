using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// Cross-run meta-progression profile tracking lifetime commander, mode, streak, and milestone records,
/// recent and top-ranked Breach Leaderboard runs, and strictly cosmetic Hero trophies.
/// </summary>
public sealed record MetaProfile
{
    public const int MaxRecentRuns = 20;
    public const int MaxLeaderboardRuns = 50;

    private MetaProfile(
        CareerProgress career,
        ImmutableArray<RunHistoryEntry> recordedRuns,
        ImmutableArray<CosmeticDefId> unlockedCosmeticIds,
        ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander)
    {
        Career = career;
        RecordedRuns = recordedRuns;
        RecentRuns = [.. recordedRuns.Take(MaxRecentRuns)];
        LeaderboardRuns = [.. recordedRuns.Order(LeaderboardRanker.Instance).Take(MaxLeaderboardRuns)];
        HighestDepthByCommander = BuildHighestDepthByCommander(career.Commanders);
        UnlockedCosmeticIds = unlockedCosmeticIds;
        EquippedCosmeticsByCommander = equippedCosmeticsByCommander;
    }

    public static MetaProfile Empty => new(
        career: CareerProgress.Empty,
        recordedRuns: ImmutableArray<RunHistoryEntry>.Empty,
        unlockedCosmeticIds: ImmutableArray<CosmeticDefId>.Empty,
        equippedCosmeticsByCommander: ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>.Empty);

    /// <summary>Lifetime career aggregates across commanders, modes, streaks, and personal best milestones.</summary>
    public CareerProgress Career { get; private init; }

    /// <summary>Lifetime career aggregates keyed by commander.</summary>
    public IReadOnlyDictionary<CommanderDefId, CommanderRecord> CommanderRecords => Career.Commanders;

    /// <summary>Lifetime career aggregates keyed by combat mode.</summary>
    public IReadOnlyDictionary<BattleModeKind, ModeRecord> ModeRecords => Career.Modes;

    /// <summary>Current and all-time best consecutive victory streaks.</summary>
    public WinStreaks Streaks => Career.Streaks;

    /// <summary>Lifetime personal best milestones across all completed runs.</summary>
    public CareerRecords CareerRecords => Career.Records;

    /// <summary>Deduplicated union of the latest runs and top-ranked leaderboard runs, newest recorded first.</summary>
    public IReadOnlyList<RunHistoryEntry> RecordedRuns { get; private init; }

    /// <summary>The highest Breach Depth each commander has won a run at; a commander who never won has no entry.</summary>
    public IReadOnlyDictionary<CommanderDefId, int> HighestDepthByCommander { get; private init; }

    /// <summary>The highest Breach Depth any commander has won a run at, or null when no run has been won.</summary>
    public int? HighestBreachDepthCleared => HighestDepthByCommander.Count == 0 ? null : HighestDepthByCommander.Values.Max();

    public int TotalRuns => CommanderRecords.Values.Sum(static record => record.Runs);

    public int TotalVictories => CommanderRecords.Values.Sum(static record => record.Victories);

    /// <summary>Highest stored total score across all recorded runs, or null when no runs have been completed.</summary>
    public int? BestScore => CommanderRecords.Count == 0 ? null : CommanderRecords.Values.Max(static record => record.Best.Score);

    /// <summary>Highest stored grade achieved across all recorded runs, or null when no runs have been completed.</summary>
    public RunGrade? BestGrade => CommanderRecords.Count == 0
        ? null
        : CommanderRecords.Values.Select(static record => record.Best.Grade).Aggregate(RunGrades.Higher);

    /// <summary>The latest finished runs, newest first, at most <see cref="MaxRecentRuns"/>.</summary>
    public IReadOnlyList<RunHistoryEntry> RecentRuns { get; private init; }

    /// <summary>The top finished runs ordered by <see cref="LeaderboardRanker"/>, at most <see cref="MaxLeaderboardRuns"/>.</summary>
    public IReadOnlyList<RunHistoryEntry> LeaderboardRuns { get; private init; }

    public IReadOnlyList<CosmeticDefId> UnlockedCosmeticIds { get; private init; }

    /// <summary>What each commander wears, by slot; a commander wearing nothing has no entry.</summary>
    public IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> EquippedCosmeticsByCommander { get; private init; }

    /// <summary>
    /// Restores a saved profile, refusing one that recording runs and dressing commanders can't produce or that refers to
    /// commanders, relics, cards, or cosmetics <paramref name="content"/> doesn't define.
    /// </summary>
    /// <exception cref="UnreachableStateException">The profile breaks one of the rules in <see cref="MetaProfileRules"/> or <see cref="MetaProfileContentRules"/>.</exception>
    /// <exception cref="UnknownContentException">The profile refers to content <paramref name="content"/> doesn't define.</exception>
    public static MetaProfile Restore(
        CareerProgress career,
        IReadOnlyList<RunHistoryEntry> recordedRuns,
        IReadOnlyList<CosmeticDefId> unlockedCosmeticIds,
        IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander,
        IContentDefinitions content)
    {
        ArgumentNullException.ThrowIfNull(career);
        ArgumentNullException.ThrowIfNull(recordedRuns);
        ArgumentNullException.ThrowIfNull(unlockedCosmeticIds);
        ArgumentNullException.ThrowIfNull(equippedCosmeticsByCommander);
        ArgumentNullException.ThrowIfNull(content);

        var normalizedCareer = new CareerProgress(
            career.Commanders.ToImmutableDictionary(),
            career.Modes.ToImmutableDictionary(),
            career.Streaks,
            career.Records);
        ImmutableArray<RunHistoryEntry> immutableRuns = [.. recordedRuns];
        ImmutableArray<CosmeticDefId> immutableUnlocked = [.. unlockedCosmeticIds];
        ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> immutableEquipped =
            equippedCosmeticsByCommander.ToImmutableDictionary(
                static byCommander => byCommander.Key,
                static byCommander => (IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>)byCommander.Value.ToImmutableDictionary());

        MetaProfileRules.Check(normalizedCareer, immutableRuns, immutableUnlocked, immutableEquipped);
        MetaProfileContentReferences.Check(normalizedCareer, immutableRuns, immutableUnlocked, immutableEquipped, content);
        MetaProfileContentRules.Check(immutableRuns, immutableUnlocked, immutableEquipped, content);
        return new MetaProfile(normalizedCareer, immutableRuns, immutableUnlocked, immutableEquipped);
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

    /// <summary>Whether <paramref name="runId"/> is currently retained in <see cref="RecordedRuns"/>.</summary>
    public bool HasRecordedRun(RunId runId) => RecordedRuns.Any(existing => existing.Identity.RunId == runId);

    /// <summary>Returns the retained entry for <paramref name="runId"/>.</summary>
    /// <exception cref="KeyNotFoundException"><paramref name="runId"/> is not in <see cref="RecordedRuns"/>.</exception>
    public RunHistoryEntry GetRecordedRun(RunId runId) =>
        RecordedRuns.FirstOrDefault(existing => existing.Identity.RunId == runId)
        ?? throw new KeyNotFoundException($"Run '{runId}' is not recorded in this profile.");

    /// <summary>Whether <paramref name="commanderId"/> has won a run at <paramref name="breachDepth"/>.</summary>
    public bool HasClearedDepth(CommanderDefId commanderId, int breachDepth)
    {
        _ = BreachDepthModifiers.ForDepth(breachDepth);
        return CommanderRecords.TryGetValue(commanderId, out CommanderRecord? record) && record.HasClearedDepth(breachDepth);
    }

    /// <summary>Counts of retained <see cref="LeaderboardRuns"/> per grade band.</summary>
    public IReadOnlyDictionary<RunGrade, int> LeaderboardGradeCounts()
    {
        var counts = new Dictionary<RunGrade, int>(RunGrades.AllDescending.Length);
        foreach (RunGrade grade in RunGrades.AllDescending)
        {
            counts[grade] = 0;
        }

        foreach (RunHistoryEntry entry in LeaderboardRuns)
        {
            counts[entry.Score.Grade]++;
        }

        return counts;
    }

    public bool IsCosmeticUnlocked(CosmeticDefId id) => UnlockedCosmeticIds.Contains(id);

    public MetaProfile UnlockCosmetic(CosmeticDefId id) =>
        IsCosmeticUnlocked(id) ? this : this with { UnlockedCosmeticIds = [.. UnlockedCosmeticIds, id] };

    /// <summary>Adds every cosmetic in <paramref name="ids"/> not yet owned; returns this profile when none is new.</summary>
    public MetaProfile UnlockCosmetics(IEnumerable<CosmeticDefId> ids)
    {
        ArgumentNullException.ThrowIfNull(ids);
        HashSet<CosmeticDefId> owned = [.. UnlockedCosmeticIds];
        List<CosmeticDefId>? added = null;
        foreach (CosmeticDefId id in ids)
        {
            if (owned.Add(id))
            {
                added ??= [];
                added.Add(id);
            }
        }

        return added is null ? this : this with { UnlockedCosmeticIds = [.. UnlockedCosmeticIds, .. added] };
    }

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

    /// <summary>
    /// Records <paramref name="entry"/> and unlocks the prestige-mastery cosmetics it earns, which the recorded run keeps.
    /// Returns this profile when the run is recorded already.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="entry"/> already carries mastery unlocks, which only recording sets.</exception>
    public MetaProfile RecordRun(RunHistoryEntry entry, IContentDefinitions catalog)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(catalog);
        if (entry.MasteryUnlocks.CosmeticIds.Length > 0)
        {
            throw new ArgumentException("A run that is not recorded yet cannot carry mastery unlocks.", nameof(entry));
        }

        if (HasRecordedRun(entry.Identity.RunId))
        {
            return this;
        }

        ImmutableArray<CosmeticDefId> earned = MetaCosmeticUnlocks.EarnedFromRun(entry, catalog, UnlockedCosmeticIds.ToHashSet());
        RunHistoryEntry recorded = entry with { MasteryUnlocks = new RunMasteryUnlocks(earned) };
        var updatedCareer = new CareerProgress(
            UpdateCommanderRecords(recorded),
            UpdateModeRecords(recorded),
            recorded.Outcome.Victory ? Streaks.AfterVictory() : Streaks.AfterDefeat(),
            CareerRecords.WithRun(recorded));

        return new MetaProfile(updatedCareer, RetainRuns(recorded), [.. UnlockedCosmeticIds], AsImmutableEquipped())
            .UnlockCosmetics(earned);
    }

    public bool Equals(MetaProfile? other) =>
        other is not null &&
        Career == other.Career &&
        RecordedRuns.SequenceEqual(other.RecordedRuns) &&
        UnlockedCosmeticIds.SequenceEqual(other.UnlockedCosmeticIds) &&
        EquippedDictionariesEqual(EquippedCosmeticsByCommander, other.EquippedCosmeticsByCommander);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Career);
        foreach (RunHistoryEntry entry in RecordedRuns)
        {
            hash.Add(entry);
        }

        foreach (CosmeticDefId unlocked in UnlockedCosmeticIds)
        {
            hash.Add(unlocked);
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

    private ImmutableDictionary<CommanderDefId, CommanderRecord> UpdateCommanderRecords(RunHistoryEntry entry)
    {
        ImmutableDictionary<CommanderDefId, CommanderRecord> records =
            CommanderRecords is ImmutableDictionary<CommanderDefId, CommanderRecord> immutable
                ? immutable
                : CommanderRecords.ToImmutableDictionary();
        CommanderDefId commanderId = entry.Identity.CommanderId;
        CommanderRecord next = records.TryGetValue(commanderId, out CommanderRecord? existing)
            ? existing.WithRun(entry)
            : CommanderRecord.FromFirstRun(entry);
        return records.SetItem(commanderId, next);
    }

    private ImmutableDictionary<BattleModeKind, ModeRecord> UpdateModeRecords(RunHistoryEntry entry)
    {
        ImmutableDictionary<BattleModeKind, ModeRecord> records =
            ModeRecords is ImmutableDictionary<BattleModeKind, ModeRecord> immutable
                ? immutable
                : ModeRecords.ToImmutableDictionary();
        BattleModeKind mode = entry.Identity.Mode;
        ModeRecord next = records.TryGetValue(mode, out ModeRecord? existing)
            ? existing.WithRun(entry)
            : ModeRecord.FromFirstRun(entry);
        return records.SetItem(mode, next);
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
        IReadOnlyDictionary<CommanderDefId, CommanderRecord> commanderRecords)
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
