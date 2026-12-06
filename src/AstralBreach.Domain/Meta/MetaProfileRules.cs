using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// What a restored <see cref="MetaProfile"/> is checked against: every rule is one that recording runs
/// (<see cref="MetaProfile.RecordRun"/>) and dressing commanders keep, so a damaged or hand-edited profile is refused
/// instead of showing records no player could have.
/// </summary>
internal static class MetaProfileRules
{
    /// <exception cref="UnreachableStateException">The profile breaks one of the rules.</exception>
    public static void Check(
        ImmutableDictionary<CommanderDefId, CommanderRecord> commanderRecords,
        WinStreaks streaks,
        ImmutableArray<RunHistoryEntry> recordedRuns,
        ImmutableArray<CosmeticDefId> unlockedCosmeticIds,
        ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander,
        IContentDefinitions content)
    {
        CheckCommanderRecords(commanderRecords);
        CheckStreaks(streaks, commanderRecords.Values.Sum(static record => record.Victories));
        CheckRecordedRuns(recordedRuns);
        CheckCommanderConsistency(recordedRuns, commanderRecords);
        CheckCosmetics(unlockedCosmeticIds, equippedCosmeticsByCommander, content);
    }

    private static void CheckCommanderRecords(ImmutableDictionary<CommanderDefId, CommanderRecord> commanderRecords)
    {
        foreach ((CommanderDefId commanderId, CommanderRecord record) in commanderRecords)
        {
            UnreachableStateException.ThrowUnless(
                record.Runs > 0,
                $"Saved profile lists {commanderId} with {record.Runs} runs; only played commanders have records.");
            UnreachableStateException.ThrowUnless(
                record.Victories >= 0 && record.Victories <= record.Runs,
                $"Saved profile has {commanderId} with {record.Victories} victories in {record.Runs} runs.");
            CheckRecordDepth(commanderId, record);
            RequireAtLeast(record.BestScore, 0, $"{commanderId} has best score");
            RequireAtLeast(record.TotalBattlesWon, 0, $"{commanderId} has battles won");
            RequireAtLeast(record.TotalElitesDefeated, 0, $"{commanderId} has elites defeated");
            UnreachableStateException.ThrowUnless(
                record.TotalElitesDefeated <= record.TotalBattlesWon,
                $"Saved profile has {commanderId} defeating {record.TotalElitesDefeated} elites in {record.TotalBattlesWon} battles.");
        }
    }

    private static void CheckRecordDepth(CommanderDefId commanderId, CommanderRecord record)
    {
        if (record.HighestDepthCleared is int depth)
        {
            UnreachableStateException.ThrowUnless(
                record.Victories > 0,
                $"Saved profile has {commanderId} cleared to depth {depth} with no victories.");
            RequireBreachDepth(depth, $"profile has {commanderId} cleared to breach depth");
            return;
        }

        UnreachableStateException.ThrowUnless(
            record.Victories == 0,
            $"Saved profile has {commanderId} with {record.Victories} victories but no cleared breach depth.");
    }

    private static void CheckStreaks(WinStreaks streaks, int totalVictories)
    {
        RequireAtLeast(streaks.Current, 0, "profile has current win streak");
        UnreachableStateException.ThrowUnless(
            streaks.Best >= streaks.Current,
            $"Saved profile has best win streak {streaks.Best} below current streak {streaks.Current}.");
        UnreachableStateException.ThrowUnless(
            streaks.Best <= totalVictories,
            $"Saved profile has best win streak {streaks.Best} across {totalVictories} total victories.");
    }

    private static void CheckRecordedRuns(ImmutableArray<RunHistoryEntry> recordedRuns)
    {
        int maxRetained = MetaProfile.MaxRecentRuns + MetaProfile.MaxLeaderboardRuns;
        UnreachableStateException.ThrowUnless(
            recordedRuns.Length <= maxRetained,
            $"Saved profile has {recordedRuns.Length} recorded runs; at most {maxRetained} are kept.");
        UnreachableStateException.ThrowUnless(
            recordedRuns.Select(static entry => entry.Identity.RunId).Distinct().Count() == recordedRuns.Length,
            "Saved profile records a run twice.");

        foreach (RunHistoryEntry entry in recordedRuns)
        {
            CheckEntry(entry);
            CheckPerformance(entry);
        }

        CheckRetentionWindow(recordedRuns);
    }

    private static void CheckRetentionWindow(ImmutableArray<RunHistoryEntry> recordedRuns)
    {
        HashSet<RunId> topIds = recordedRuns
            .Order(LeaderboardRanker.Instance)
            .Take(MetaProfile.MaxLeaderboardRuns)
            .Select(static entry => entry.Identity.RunId)
            .ToHashSet();

        for (int i = MetaProfile.MaxRecentRuns; i < recordedRuns.Length; i++)
        {
            RunId id = recordedRuns[i].Identity.RunId;
            UnreachableStateException.ThrowUnless(
                topIds.Contains(id),
                $"Saved run '{id}' is neither among the latest {MetaProfile.MaxRecentRuns} nor the top {MetaProfile.MaxLeaderboardRuns}.");
        }
    }

    private static void CheckEntry(RunHistoryEntry entry)
    {
        RunIdentity run = entry.Identity;
        RunOutcome outcome = entry.Outcome;
        UnreachableStateException.ThrowUnless(
            run.IsNamedForSeedAndCommander,
            $"Saved run history entry '{run.RunId}' is not named for its seed and commander.");
        RequireBreachDepth(run.BreachDepth, $"run '{run.RunId}' was played at breach depth");
        UnreachableStateException.ThrowUnless(
            RunActs.IsAct(outcome.ActReached),
            $"Saved run '{run.RunId}' reached Act {outcome.ActReached}; {RunActs.PlayedRange}.");
        UnreachableStateException.ThrowUnless(
            !outcome.Victory || RunActs.IsLast(outcome.ActReached),
            $"Saved run '{run.RunId}' was won in Act {outcome.ActReached}; a run is won by beating Act {RunActs.Total}.");
        RequireAtLeast(outcome.BattlesWon, 0, $"run '{run.RunId}' has battles won");
        RequireAtLeast(outcome.ElitesDefeated, 0, $"run '{run.RunId}' has elites defeated");
        UnreachableStateException.ThrowUnless(
            outcome.ElitesDefeated <= outcome.BattlesWon,
            $"Saved run '{run.RunId}' defeated {outcome.ElitesDefeated} elites in {outcome.BattlesWon} battles won; every elite defeated is a battle won.");
        UnreachableStateException.ThrowUnless(
            outcome.FloorsCleared >= outcome.BattlesWon,
            $"Saved run '{run.RunId}' cleared {outcome.FloorsCleared} floors with {outcome.BattlesWon} battles won.");
    }

    private static void CheckPerformance(RunHistoryEntry entry)
    {
        RunId id = entry.Identity.RunId;
        RunPerformance perf = entry.Performance;
        UnreachableStateException.ThrowUnless(perf.MaxHp > 0, $"Saved run '{id}' has non-positive max HP {perf.MaxHp}.");
        if (entry.Outcome.Victory)
        {
            UnreachableStateException.ThrowUnless(
                perf.RemainingHp is >= 1 and <= int.MaxValue && perf.RemainingHp <= perf.MaxHp,
                $"Saved victory '{id}' has remaining HP {perf.RemainingHp} of {perf.MaxHp}.");
        }
        else
        {
            UnreachableStateException.ThrowUnless(
                perf.RemainingHp == 0,
                $"Saved defeat '{id}' has remaining HP {perf.RemainingHp}; a lost run ends at 0 HP.");
        }

        RequireAtLeast(perf.FinalSalvage, 0, $"run '{id}' has salvage");
        RequireAtLeast(perf.DeckSize, 1, $"run '{id}' has deck size");
        UnreachableStateException.ThrowUnless(
            perf.DeckSize == entry.Build.DeckCardIds.Count,
            $"Saved run '{id}' reports deck size {perf.DeckSize} but lists {entry.Build.DeckCardIds.Count} deck cards.");
        UnreachableStateException.ThrowUnless(
            perf.UpgradedCards >= 0 && perf.UpgradedCards <= perf.DeckSize,
            $"Saved run '{id}' has {perf.UpgradedCards} upgraded cards in a deck of {perf.DeckSize}.");
        UnreachableStateException.ThrowUnless(
            perf.EnchantedCards >= 0 && perf.EnchantedCards <= perf.DeckSize,
            $"Saved run '{id}' has {perf.EnchantedCards} enchanted cards in a deck of {perf.DeckSize}.");
        RequireAtLeast(perf.EquippedGearCount, 0, $"run '{id}' has equipped gear count");
    }

    private static void CheckCommanderConsistency(
        ImmutableArray<RunHistoryEntry> recordedRuns,
        ImmutableDictionary<CommanderDefId, CommanderRecord> commanderRecords)
    {
        foreach (IGrouping<CommanderDefId, RunHistoryEntry> group in recordedRuns.GroupBy(static entry => entry.Identity.CommanderId))
        {
            CommanderDefId commanderId = group.Key;
            UnreachableStateException.ThrowUnless(
                commanderRecords.TryGetValue(commanderId, out CommanderRecord? record),
                $"Saved runs include {commanderId}, who has no commander record.");
            CheckGroupAgainstRecord(commanderId, [.. group], record);
        }
    }

    private static void CheckGroupAgainstRecord(CommanderDefId commanderId, RunHistoryEntry[] runs, CommanderRecord record)
    {
        int wins = runs.Count(static entry => entry.Outcome.Victory);
        int losses = runs.Length - wins;
        UnreachableStateException.ThrowUnless(
            record.Runs >= runs.Length,
            $"Saved profile counts {record.Runs} runs for {commanderId} but holds {runs.Length}.");
        UnreachableStateException.ThrowUnless(
            record.Victories >= wins,
            $"Saved profile counts {record.Victories} victories for {commanderId} but holds {wins}.");
        UnreachableStateException.ThrowUnless(
            record.Runs - record.Victories >= losses,
            $"Saved profile counts {record.Runs - record.Victories} defeats for {commanderId} but holds {losses}.");

        int maxScore = runs.Max(static entry => RunScoreCalculator.Evaluate(entry).TotalScore);
        UnreachableStateException.ThrowUnless(
            record.BestScore >= maxScore,
            $"Saved profile has {commanderId} best score {record.BestScore} below recorded run score {maxScore}.");
        UnreachableStateException.ThrowUnless(
            record.TotalBattlesWon >= runs.Sum(static entry => entry.Outcome.BattlesWon),
            $"Saved profile has {commanderId} total battles below recorded battles.");
        UnreachableStateException.ThrowUnless(
            record.TotalElitesDefeated >= runs.Sum(static entry => entry.Outcome.ElitesDefeated),
            $"Saved profile has {commanderId} total elites below recorded elites.");
        CheckGroupWinDepth(commanderId, runs, record);
    }

    private static void CheckGroupWinDepth(CommanderDefId commanderId, RunHistoryEntry[] runs, CommanderRecord record)
    {
        IEnumerable<int> winDepths = runs.Where(static entry => entry.Outcome.Victory).Select(static entry => entry.Identity.BreachDepth);
        if (!winDepths.Any())
        {
            return;
        }

        int maxDepth = winDepths.Max();
        UnreachableStateException.ThrowUnless(
            record.HighestDepthCleared is int recorded && recorded >= maxDepth,
            $"Saved profile has {commanderId} cleared to depth {record.HighestDepthCleared} below recorded win at depth {maxDepth}.");
    }

    private static void CheckCosmetics(
        ImmutableArray<CosmeticDefId> unlockedCosmeticIds,
        IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander,
        IContentDefinitions content)
    {
        UnreachableStateException.ThrowUnless(
            unlockedCosmeticIds.Distinct().Count() == unlockedCosmeticIds.Length,
            "Saved profile unlocks a cosmetic twice.");
        foreach ((CommanderDefId commanderId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> slots) in equippedCosmeticsByCommander)
        {
            UnreachableStateException.ThrowUnless(slots.Count > 0, $"Saved profile has {commanderId} wearing nothing, yet listed.");
            foreach ((CosmeticSlot slot, CosmeticDefId cosmeticId) in slots)
            {
                UnreachableStateException.ThrowUnless(
                    unlockedCosmeticIds.Contains(cosmeticId),
                    $"Saved profile has {commanderId} wearing {cosmeticId}, which it hasn't unlocked.");
                UnreachableStateException.ThrowUnless(
                    !content.Cosmetics.TryGetValue(cosmeticId, out HeroCosmeticDefinition? cosmetic) || cosmetic.Slot == slot,
                    $"Saved profile has {commanderId} wearing {cosmeticId} in its {slot} slot, but it is made for the {cosmetic?.Slot} slot.");
            }
        }
    }

    private static void RequireBreachDepth(int depth, string what) =>
        UnreachableStateException.ThrowUnless(
            BreachDepthModifiers.IsBreachDepth(depth),
            $"Saved {what} {depth}; {BreachDepthModifiers.PlayedRange}.");

    private static void RequireAtLeast(int value, int least, string what) =>
        UnreachableStateException.ThrowUnless(value >= least, $"Saved {what} {value}; it is never below {least}.");
}
