using System.Collections.Immutable;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>Runs seeded trials in parallel.</summary>
internal static class ParallelTrials
{
    /// <summary>
    /// Runs trials seeded 1 to <paramref name="trials"/> across the available threads and returns what each one measured,
    /// in seed order. A caller that sums the results sums them in that order, so a sum of doubles does not depend on
    /// which thread finished first or how many cores there are.
    /// </summary>
    /// <param name="trials">How many trials to run.</param>
    /// <param name="trial">Plays the trial with the given seed.</param>
    public static ImmutableArray<TResult> Run<TResult>(int trials, Func<ulong, TResult> trial)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(trials);
        ArgumentNullException.ThrowIfNull(trial);
        var results = new TResult[trials];

        Parallel.For(1, trials + 1, seed => results[seed - 1] = trial((ulong)seed));

        return [.. results];
    }
}
