using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// Validates lifetime career aggregates (commanders, combat modes, win streaks, and milestone records)
/// against each other and against retained runs.
/// </summary>
internal static class MetaProfileCareerRules
{
    public static void CheckCareer(CareerProgress career, ImmutableArray<RunHistoryEntry> recordedRuns)
    {
        CheckCommanderRecords(career.Commanders);
        CheckModeRecords(career.Modes, career.Commanders);

        int totalRuns = career.Commanders.Values.Sum(static record => record.Runs);
        int totalVictories = career.Commanders.Values.Sum(static record => record.Victories);
        CheckStreaks(career.Streaks, totalVictories);
        CheckCommanderConsistency(recordedRuns, career.Commanders);
        CheckModeConsistency(recordedRuns, career.Modes);
        CheckCrossAggregateMaxima(career.Commanders, career.Modes, totalRuns, totalVictories);
        CheckCareerRecords(career.Records, career.Commanders, totalRuns, totalVictories, recordedRuns);
    }

    private static void CheckCrossAggregateMaxima(
        IReadOnlyDictionary<CommanderDefId, CommanderRecord> commanders,
        IReadOnlyDictionary<BattleModeKind, ModeRecord> modes,
        int totalRuns,
        int totalVictories)
    {
        if (totalRuns > 0)
        {
            UnreachableStateException.ThrowUnless(
                modes.Values.Max(static r => r.BestScore) == commanders.Values.Max(static r => r.Best.Score),
                "Saved profile mode best score does not match commander best score.");
        }

        if (totalVictories > 0)
        {
            UnreachableStateException.ThrowUnless(
                modes.Values.Where(static r => r.HighestDepthCleared.HasValue).Max(static r => r.HighestDepthCleared!.Value) ==
                commanders.Values.Where(static r => r.HighestDepthCleared.HasValue).Max(static r => r.HighestDepthCleared!.Value),
                "Saved profile mode highest depth does not match commander highest depth.");
        }
    }

    private static void CheckCommanderRecords(IReadOnlyDictionary<CommanderDefId, CommanderRecord> commanderRecords)
    {
        foreach ((CommanderDefId commanderId, CommanderRecord record) in commanderRecords)
        {
            UnreachableStateException.ThrowUnless(
                record.Runs > 0,
                $"Saved profile lists {commanderId} with {record.Runs} runs; only played commanders have records.");
            UnreachableStateException.ThrowUnless(
                record.Victories >= 0 && record.Victories <= record.Runs,
                $"Saved profile has {commanderId} with {record.Victories} victories in {record.Runs} runs.");
            CheckClearedDepths(commanderId, record);
            MetaProfileRules.RequireAtLeast(record.Best.Score, 0, $"{commanderId} has best score");
            UnreachableStateException.ThrowUnless(
                RunGrades.IsDefined(record.Best.Grade),
                $"Saved profile has {commanderId} with unknown best grade '{record.Best.Grade}'.");
            MetaProfileRules.RequireAtLeast(record.TotalBattlesWon, 0, $"{commanderId} has battles won");
            MetaProfileRules.RequireAtLeast(record.TotalElitesDefeated, 0, $"{commanderId} has elites defeated");
            UnreachableStateException.ThrowUnless(
                record.TotalElitesDefeated <= record.TotalBattlesWon,
                $"Saved profile has {commanderId} defeating {record.TotalElitesDefeated} elites in {record.TotalBattlesWon} battles.");
        }
    }

    private static void CheckClearedDepths(CommanderDefId commanderId, CommanderRecord record)
    {
        ImmutableArray<int> depths = record.ClearedDepths;
        if (record.Victories == 0)
        {
            UnreachableStateException.ThrowUnless(
                depths.IsEmpty,
                $"Saved profile has {commanderId} cleared to depth {depths.FirstOrDefault()} with no victories.");
            return;
        }

        UnreachableStateException.ThrowUnless(
            !depths.IsEmpty && depths.Length <= record.Victories,
            $"Saved profile has {commanderId} with {depths.Length} cleared depths across {record.Victories} victories.");

        int? previous = null;
        foreach (int depth in depths)
        {
            MetaProfileRules.RequireBreachDepth(depth, $"profile has {commanderId} cleared to breach depth");
            UnreachableStateException.ThrowUnless(
                !previous.HasValue || depth > previous.Value,
                $"Saved profile has {commanderId} cleared depths unsorted or duplicated at {depth}.");
            previous = depth;
        }
    }

    private static void CheckModeRecords(
        IReadOnlyDictionary<BattleModeKind, ModeRecord> modeRecords,
        IReadOnlyDictionary<CommanderDefId, CommanderRecord> commanderRecords)
    {
        foreach ((BattleModeKind mode, ModeRecord record) in modeRecords)
        {
            UnreachableStateException.ThrowUnless(Enum.IsDefined(mode), $"Saved profile has unknown battle mode '{mode}'.");
            UnreachableStateException.ThrowUnless(record.Runs > 0, $"Saved profile lists {mode} with {record.Runs} runs.");
            UnreachableStateException.ThrowUnless(
                record.Victories >= 0 && record.Victories <= record.Runs,
                $"Saved profile has {mode} with {record.Victories} victories in {record.Runs} runs.");
            MetaProfileRules.RequireAtLeast(record.BestScore, 0, $"{mode} has best score");
            CheckModeDepth(mode, record);
        }

        int commanderRuns = commanderRecords.Values.Sum(static r => r.Runs);
        int commanderWins = commanderRecords.Values.Sum(static r => r.Victories);
        UnreachableStateException.ThrowUnless(
            modeRecords.Values.Sum(static r => r.Runs) == commanderRuns &&
            modeRecords.Values.Sum(static r => r.Victories) == commanderWins,
            "Saved profile mode totals do not match commander totals.");
    }

    private static void CheckModeDepth(BattleModeKind mode, ModeRecord record)
    {
        if (record.HighestDepthCleared is int depth)
        {
            UnreachableStateException.ThrowUnless(
                record.Victories > 0,
                $"Saved profile has {mode} cleared to depth {depth} with no victories.");
            MetaProfileRules.RequireBreachDepth(depth, $"profile has {mode} cleared to breach depth");
            return;
        }

        UnreachableStateException.ThrowUnless(
            record.Victories == 0,
            $"Saved profile has {mode} with {record.Victories} victories but no cleared breach depth.");
    }

    private static void CheckStreaks(WinStreaks streaks, int totalVictories)
    {
        MetaProfileRules.RequireAtLeast(streaks.Current, 0, "profile has current win streak");
        UnreachableStateException.ThrowUnless(
            streaks.Best >= streaks.Current,
            $"Saved profile has best win streak {streaks.Best} below current streak {streaks.Current}.");
        UnreachableStateException.ThrowUnless(
            streaks.Best <= totalVictories,
            $"Saved profile has best win streak {streaks.Best} across {totalVictories} total victories.");
    }

    private static void CheckCareerRecords(
        CareerRecords records,
        IReadOnlyDictionary<CommanderDefId, CommanderRecord> commanderRecords,
        int totalRuns,
        int totalVictories,
        ImmutableArray<RunHistoryEntry> recordedRuns)
    {
        if (totalRuns == 0)
        {
            UnreachableStateException.ThrowUnless(
                records == CareerRecords.Empty,
                "Saved profile has career milestones with zero recorded runs.");
            return;
        }

        int bestScore = commanderRecords.Values.Max(static r => r.Best.Score);
        UnreachableStateException.ThrowUnless(
            records.HighestScore is { } top && top.Value == bestScore && top.Value == top.Score,
            $"Saved profile highest score milestone does not match commander best score {bestScore}.");

        CheckVictoryMilestones(records, commanderRecords, totalVictories);
        CheckOptionalPositiveMilestone(records.MostElites, "most elites");
        CheckOptionalPositiveMilestone(records.BiggestRelicHoard, "biggest relic hoard");
        CheckOptionalPositiveMilestone(records.HighestSalvage, "highest salvage");
        foreach (CareerMilestone? milestone in AllMilestones(records))
        {
            if (milestone is not null)
            {
                CheckMilestoneShape(milestone, commanderRecords, bestScore);
            }
        }

        CheckMilestonesAgainstRuns(records, recordedRuns);
    }

    private static void CheckOptionalPositiveMilestone(CareerMilestone? milestone, string label)
    {
        if (milestone is not null)
        {
            MetaProfileRules.RequireAtLeast(milestone.Value, 1, $"milestone '{label}' has value");
        }
    }

    private static void CheckVictoryMilestones(
        CareerRecords records,
        IReadOnlyDictionary<CommanderDefId, CommanderRecord> commanderRecords,
        int totalVictories)
    {
        if (totalVictories == 0)
        {
            UnreachableStateException.ThrowUnless(
                records.DeepestVictory is null && records.CleanestVictory is null && records.LeanestVictory is null,
                "Saved profile has victory milestones with zero victories.");
            return;
        }

        int highestDepth = commanderRecords.Values
            .Where(static r => r.HighestDepthCleared.HasValue)
            .Max(static r => r.HighestDepthCleared!.Value);

        UnreachableStateException.ThrowUnless(
            records.DeepestVictory is { } deepest && deepest.Value == highestDepth && deepest.Value == deepest.BreachDepth,
            $"Saved profile deepest victory milestone does not match highest cleared depth {highestDepth}.");
        UnreachableStateException.ThrowUnless(
            records.CleanestVictory is { Value: >= 0 and <= RunScoreCalculator.PercentBase },
            "Saved profile is missing a valid cleanest victory milestone.");
        UnreachableStateException.ThrowUnless(
            records.LeanestVictory is { Value: >= 1 },
            "Saved profile is missing a valid leanest victory milestone.");
    }

    private static void CheckMilestoneShape(
        CareerMilestone milestone,
        IReadOnlyDictionary<CommanderDefId, CommanderRecord> commanderRecords,
        int bestScore)
    {
        MetaProfileRules.RequireBreachDepth(milestone.BreachDepth, $"milestone run '{milestone.RunId}' has breach depth");
        MetaProfileRules.RequireAtLeast(milestone.Score, 0, $"milestone run '{milestone.RunId}' has score");
        UnreachableStateException.ThrowUnless(
            milestone.Score <= bestScore,
            $"Saved milestone '{milestone.RunId}' score {milestone.Score} exceeds profile best {bestScore}.");
        UnreachableStateException.ThrowUnless(
            commanderRecords.TryGetValue(milestone.CommanderId, out CommanderRecord? cmd) && milestone.Score <= cmd.Best.Score,
            $"Saved milestone '{milestone.RunId}' names {milestone.CommanderId} inconsistently with its commander record.");
    }

    private static void CheckMilestonesAgainstRuns(CareerRecords records, ImmutableArray<RunHistoryEntry> recordedRuns)
    {
        // Two milestones need no check here. The highest score equals the best commander's best score, and no retained run
        // scored above its commander's best. The deepest victory equals the highest depth a commander cleared, and every
        // retained win's depth is among its commander's cleared depths.
        foreach (RunHistoryEntry run in recordedRuns)
        {
            UnreachableStateException.ThrowUnless(
                (records.MostElites?.Value ?? 0) >= run.Outcome.ElitesDefeated,
                $"Saved elites milestone is below retained run '{run.Identity.RunId}'.");
            UnreachableStateException.ThrowUnless(
                (records.BiggestRelicHoard?.Value ?? 0) >= run.Build.RelicIds.Count,
                $"Saved relic milestone is below retained run '{run.Identity.RunId}'.");
            UnreachableStateException.ThrowUnless(
                (records.HighestSalvage?.Value ?? 0) >= run.Performance.FinalSalvage,
                $"Saved salvage milestone is below retained run '{run.Identity.RunId}'.");

            if (run.Outcome.Victory)
            {
                UnreachableStateException.ThrowUnless(
                    records.CleanestVictory!.Value >= RunScoreCalculator.HullIntegrityPercent(run.Performance) &&
                    records.LeanestVictory!.Value <= run.Performance.DeckSize,
                    $"Saved victory milestones conflict with retained win '{run.Identity.RunId}'.");
            }
        }
    }

    private static IEnumerable<CareerMilestone?> AllMilestones(CareerRecords records) =>
    [
        records.HighestScore,
        records.DeepestVictory,
        records.MostElites,
        records.CleanestVictory,
        records.LeanestVictory,
        records.BiggestRelicHoard,
        records.HighestSalvage
    ];

    private static void CheckCommanderConsistency(
        ImmutableArray<RunHistoryEntry> recordedRuns,
        IReadOnlyDictionary<CommanderDefId, CommanderRecord> commanderRecords)
    {
        foreach (IGrouping<CommanderDefId, RunHistoryEntry> group in recordedRuns.GroupBy(static entry => entry.Identity.CommanderId))
        {
            CommanderDefId commanderId = group.Key;
            UnreachableStateException.ThrowUnless(
                commanderRecords.TryGetValue(commanderId, out CommanderRecord? record),
                $"Saved runs include {commanderId}, who has no commander record.");

            RunHistoryEntry[] runs = [.. group];
            int wins = runs.Count(static entry => entry.Outcome.Victory);
            UnreachableStateException.ThrowUnless(
                record.Runs >= runs.Length && record.Victories >= wins && (record.Runs - record.Victories) >= (runs.Length - wins),
                $"Saved profile counts for {commanderId} conflict with its retained runs.");

            int maxScore = runs.Max(static entry => entry.Score.TotalScore);
            UnreachableStateException.ThrowUnless(
                record.Best.Score >= maxScore,
                $"Saved profile has {commanderId} best score {record.Best.Score} below recorded run score {maxScore}.");
            UnreachableStateException.ThrowUnless(
                runs.All(entry => RunGrades.IsAtLeast(record.Best.Grade, entry.Score.Grade)),
                $"Saved profile has {commanderId} best grade below a retained run's grade.");
            UnreachableStateException.ThrowUnless(
                record.TotalBattlesWon >= runs.Sum(static entry => entry.Outcome.BattlesWon) &&
                record.TotalElitesDefeated >= runs.Sum(static entry => entry.Outcome.ElitesDefeated),
                $"Saved profile has {commanderId} combat totals below retained runs.");

            foreach (RunHistoryEntry win in runs.Where(static entry => entry.Outcome.Victory))
            {
                UnreachableStateException.ThrowUnless(
                    record.HasClearedDepth(win.Identity.BreachDepth),
                    $"Saved profile has {commanderId} missing cleared depth {win.Identity.BreachDepth} from retained win '{win.Identity.RunId}'.");
            }
        }
    }

    private static void CheckModeConsistency(
        ImmutableArray<RunHistoryEntry> recordedRuns,
        IReadOnlyDictionary<BattleModeKind, ModeRecord> modeRecords)
    {
        foreach (IGrouping<BattleModeKind, RunHistoryEntry> group in recordedRuns.GroupBy(static entry => entry.Identity.Mode))
        {
            BattleModeKind mode = group.Key;
            UnreachableStateException.ThrowUnless(
                modeRecords.TryGetValue(mode, out ModeRecord? record),
                $"Saved runs include {mode}, which has no mode record.");

            RunHistoryEntry[] runs = [.. group];
            int wins = runs.Count(static entry => entry.Outcome.Victory);
            UnreachableStateException.ThrowUnless(
                record.Runs >= runs.Length && record.Victories >= wins && (record.Runs - record.Victories) >= (runs.Length - wins),
                $"Saved profile counts for {mode} conflict with its retained runs.");

            int maxScore = runs.Max(static entry => entry.Score.TotalScore);
            UnreachableStateException.ThrowUnless(
                record.BestScore >= maxScore,
                $"Saved profile has {mode} best score {record.BestScore} below recorded run score {maxScore}.");

            List<int> winDepths = [.. runs.Where(static entry => entry.Outcome.Victory).Select(static entry => entry.Identity.BreachDepth)];
            UnreachableStateException.ThrowUnless(
                winDepths.Count == 0 || (record.HighestDepthCleared is int highest && highest >= winDepths.Max()),
                $"Saved profile has {mode} depth below a retained win's depth.");
        }
    }
}
