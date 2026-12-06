namespace AstralBreach.Domain.Meta;

/// <summary>Deterministic total ordering for leaderboard runs, highest score first.</summary>
public sealed class LeaderboardRanker : IComparer<RunHistoryEntry>
{
    public static LeaderboardRanker Instance { get; } = new();

    private LeaderboardRanker()
    {
    }

    public int Compare(RunHistoryEntry? x, RunHistoryEntry? y)
    {
        if (ReferenceEquals(x, y))
        {
            return 0;
        }

        if (x is null)
        {
            return 1;
        }

        return y is null ? -1 : CompareEntries(x, y);
    }

    private static int CompareEntries(RunHistoryEntry x, RunHistoryEntry y)
    {
        int score = RunScoreCalculator.Evaluate(y).TotalScore.CompareTo(RunScoreCalculator.Evaluate(x).TotalScore);
        if (score != 0)
        {
            return score;
        }

        int victory = y.Outcome.Victory.CompareTo(x.Outcome.Victory);
        if (victory != 0)
        {
            return victory;
        }

        int depth = y.Identity.BreachDepth.CompareTo(x.Identity.BreachDepth);
        if (depth != 0)
        {
            return depth;
        }

        int floors = y.Outcome.FloorsCleared.CompareTo(x.Outcome.FloorsCleared);
        if (floors != 0)
        {
            return floors;
        }

        int elites = y.Outcome.ElitesDefeated.CompareTo(x.Outcome.ElitesDefeated);
        if (elites != 0)
        {
            return elites;
        }

        int completed = y.CompletedAtUtc.CompareTo(x.CompletedAtUtc);
        return completed != 0 ? completed : string.CompareOrdinal(x.Identity.RunId.Value, y.Identity.RunId.Value);
    }
}
