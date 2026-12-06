using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Pure filtering and multi-criteria sorting over leaderboard entries and commander standings.</summary>
internal static class LeaderboardFilterEngine
{
    public static IReadOnlyList<LeaderboardEntrySnapshot> FilterAndSort(
        IReadOnlyList<LeaderboardEntrySnapshot> entries,
        LeaderboardFilter filter)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(filter);
        if (!Enum.IsDefined(filter.Outcome))
        {
            throw new ArgumentOutOfRangeException(nameof(filter), filter.Outcome, "Not an outcome filter.");
        }

        if (!Enum.IsDefined(filter.Sort))
        {
            throw new ArgumentOutOfRangeException(nameof(filter), filter.Sort, "Not a leaderboard sort kind.");
        }

        List<LeaderboardEntrySnapshot> matches = [.. entries.Where(entry => Matches(entry, filter))];
        matches.Sort((left, right) => CompareEntries(left, right, filter.Sort));
        return matches;
    }

    public static IReadOnlyList<CommanderStandingSnapshot> SortCommanders(
        IReadOnlyList<CommanderStandingSnapshot> standings,
        LeaderboardCommanderSortKind sort)
    {
        ArgumentNullException.ThrowIfNull(standings);
        if (!Enum.IsDefined(sort))
        {
            throw new ArgumentOutOfRangeException(nameof(sort), sort, "Not a commander sort kind.");
        }

        List<CommanderStandingSnapshot> ordered = [.. standings];
        ordered.Sort((left, right) => CompareCommanders(left, right, sort));
        return ordered;
    }

    private static bool Matches(LeaderboardEntrySnapshot entry, LeaderboardFilter filter)
    {
        RunHistorySnapshot run = entry.Run;
        if (filter.Commander is { } commanderId && run.CommanderId != commanderId)
        {
            return false;
        }

        if (filter.Mode is { } mode && run.Settings.Mode != mode)
        {
            return false;
        }

        if (filter.BreachDepth is int depth && run.Settings.BreachDepth != depth)
        {
            return false;
        }

        return filter.Outcome switch
        {
            LeaderboardOutcomeFilter.All => true,
            LeaderboardOutcomeFilter.Victories => run.Outcome.Victory,
            LeaderboardOutcomeFilter.Defeats => !run.Outcome.Victory,
            _ => throw new ArgumentOutOfRangeException(nameof(filter), filter.Outcome, "Not an outcome filter.")
        };
    }

    private static int CompareEntries(LeaderboardEntrySnapshot left, LeaderboardEntrySnapshot right, LeaderboardSortKind sort)
    {
        int primary = sort switch
        {
            LeaderboardSortKind.Score => right.Run.Score.TotalScore.CompareTo(left.Run.Score.TotalScore),
            LeaderboardSortKind.Depth => right.Run.Settings.BreachDepth.CompareTo(left.Run.Settings.BreachDepth),
            LeaderboardSortKind.Elites => right.Run.Outcome.ElitesDefeated.CompareTo(left.Run.Outcome.ElitesDefeated),
            LeaderboardSortKind.HullPercent =>
                RunScoreEvaluator.HullIntegrityPercent(right.Run.Telemetry.Performance)
                    .CompareTo(RunScoreEvaluator.HullIntegrityPercent(left.Run.Telemetry.Performance)),
            LeaderboardSortKind.Recent => right.Run.CompletedAtUtc.CompareTo(left.Run.CompletedAtUtc),
            _ => throw new ArgumentOutOfRangeException(nameof(sort), sort, "Not a leaderboard sort kind.")
        };

        return primary != 0 ? primary : left.OverallRank.CompareTo(right.OverallRank);
    }

    private static int CompareCommanders(
        CommanderStandingSnapshot left,
        CommanderStandingSnapshot right,
        LeaderboardCommanderSortKind sort)
    {
        int primary = sort switch
        {
            LeaderboardCommanderSortKind.BestScore => right.Best.Score.CompareTo(left.Best.Score),
            LeaderboardCommanderSortKind.WinRate => WinRatio(right).CompareTo(WinRatio(left)),
            LeaderboardCommanderSortKind.BestDepth => (right.HighestDepthCleared ?? -1).CompareTo(left.HighestDepthCleared ?? -1),
            LeaderboardCommanderSortKind.Runs => right.Runs.CompareTo(left.Runs),
            _ => throw new ArgumentOutOfRangeException(nameof(sort), sort, "Not a commander sort kind.")
        };

        if (primary != 0)
        {
            return primary;
        }

        int scoreTie = right.Best.Score.CompareTo(left.Best.Score);
        return scoreTie != 0 ? scoreTie : string.CompareOrdinal(left.CommanderName, right.CommanderName);
    }

    private static double WinRatio(CommanderStandingSnapshot standing) =>
        standing.Runs > 0 ? (double)standing.Victories / standing.Runs : -1.0;
}
