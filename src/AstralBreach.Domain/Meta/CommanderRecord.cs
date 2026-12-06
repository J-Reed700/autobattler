using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>Lifetime career aggregates for a single commander across all completed expeditions.</summary>
public sealed record CommanderRecord(
    int Runs,
    int Victories,
    ImmutableArray<int> ClearedDepths,
    CommanderScoreBest Best,
    int TotalBattlesWon,
    int TotalElitesDefeated)
{
    /// <summary>Deepest Breach Depth cleared in victory, or null when the commander has no victories.</summary>
    public int? HighestDepthCleared => ClearedDepths.IsEmpty ? null : ClearedDepths[^1];

    /// <summary>Whether the commander has won a run at <paramref name="breachDepth"/>.</summary>
    public bool HasClearedDepth(int breachDepth)
    {
        _ = BreachDepthModifiers.ForDepth(breachDepth);
        return ClearedDepths.Contains(breachDepth);
    }

    /// <summary>Creates a commander's initial lifetime record from its first recorded run.</summary>
    public static CommanderRecord FromFirstRun(RunHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ImmutableArray<int> depths = entry.Outcome.Victory ? [entry.Identity.BreachDepth] : [];
        return new CommanderRecord(
            Runs: 1,
            Victories: entry.Outcome.Victory ? 1 : 0,
            ClearedDepths: depths,
            Best: new CommanderScoreBest(entry.Score.TotalScore, entry.Score.Grade),
            TotalBattlesWon: entry.Outcome.BattlesWon,
            TotalElitesDefeated: entry.Outcome.ElitesDefeated);
    }

    /// <summary>Returns this record updated with <paramref name="entry"/>.</summary>
    public CommanderRecord WithRun(RunHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ImmutableArray<int> nextDepths = entry.Outcome.Victory
            ? InsertClearedDepth(ClearedDepths, entry.Identity.BreachDepth)
            : ClearedDepths;

        return new CommanderRecord(
            Runs: Runs + 1,
            Victories: Victories + (entry.Outcome.Victory ? 1 : 0),
            ClearedDepths: nextDepths,
            Best: new CommanderScoreBest(
                Math.Max(Best.Score, entry.Score.TotalScore),
                RunGrades.Higher(Best.Grade, entry.Score.Grade)),
            TotalBattlesWon: TotalBattlesWon + entry.Outcome.BattlesWon,
            TotalElitesDefeated: TotalElitesDefeated + entry.Outcome.ElitesDefeated);
    }

    public bool Equals(CommanderRecord? other) =>
        other is not null &&
        Runs == other.Runs &&
        Victories == other.Victories &&
        DepthsEqual(ClearedDepths, other.ClearedDepths) &&
        Best == other.Best &&
        TotalBattlesWon == other.TotalBattlesWon &&
        TotalElitesDefeated == other.TotalElitesDefeated;

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Runs);
        hash.Add(Victories);
        foreach (int depth in ClearedDepths)
        {
            hash.Add(depth);
        }

        hash.Add(Best);
        hash.Add(TotalBattlesWon);
        hash.Add(TotalElitesDefeated);
        return hash.ToHashCode();
    }

    private static bool DepthsEqual(ImmutableArray<int> left, ImmutableArray<int> right)
    {
        if (left.Length != right.Length)
        {
            return false;
        }

        for (int i = 0; i < left.Length; i++)
        {
            if (left[i] != right[i])
            {
                return false;
            }
        }

        return true;
    }

    private static ImmutableArray<int> InsertClearedDepth(ImmutableArray<int> existing, int depth) =>
        existing.Contains(depth) ? existing : [.. existing.Add(depth).Order()];
}
