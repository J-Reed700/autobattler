namespace AstralBreach.Domain.Meta;

/// <summary>Deterministic total ordering for leaderboard runs, highest stored score first.</summary>
public sealed class LeaderboardRanker : IComparer<RunHistoryEntry>
{
    public static LeaderboardRanker Instance { get; } = new();

    private LeaderboardRanker()
    {
    }

    public int Compare(RunHistoryEntry? x, RunHistoryEntry? y)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);
        return ReferenceEquals(x, y) ? 0 : CompareEntries(x, y);
    }

    private static int CompareEntries(RunHistoryEntry x, RunHistoryEntry y)
    {
        int score = y.Score.TotalScore.CompareTo(x.Score.TotalScore);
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
