using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// Seeded draws from weighted candidates: each candidate's chance is its weight over the total. <see cref="Pick{T}"/>
/// takes one integer from the generator and <see cref="PickByFraction{T}"/> takes one fraction of the total; the two
/// land on different candidates for the same seed, so a stream of draws keeps to the one it was balanced with.
/// </summary>
internal static class WeightedDraw
{
    /// <summary>Draws one candidate by its integer weight.</summary>
    /// <exception cref="InvalidOperationException">The weights do not add up to a total the roll can land in.</exception>
    public static T Pick<T>(IReadOnlyList<T> candidates, Func<T, int> weight, DeterministicRng rng)
    {
        int totalWeight = 0;
        for (int i = 0; i < candidates.Count; i++)
        {
            totalWeight += weight(candidates[i]);
        }

        int roll = rng.NextInt(totalWeight);
        int cumulative = 0;
        for (int i = 0; i < candidates.Count; i++)
        {
            cumulative += weight(candidates[i]);
            if (roll < cumulative)
            {
                return candidates[i];
            }
        }

        throw new InvalidOperationException($"A roll of {roll} was left over after every weight of a total of {totalWeight}.");
    }

    /// <summary>Draws one item by its fractional weight.</summary>
    /// <exception cref="InvalidOperationException">The weights do not add up to a total the roll can land in.</exception>
    public static T PickByFraction<T>(IReadOnlyList<Weighted<T>> items, DeterministicRng rng)
    {
        double total = 0.0;
        foreach (Weighted<T> item in items)
        {
            total += item.Weight;
        }

        double roll = rng.NextDouble() * total;
        foreach (Weighted<T> item in items)
        {
            if (roll < item.Weight)
            {
                return item.Item;
            }

            roll -= item.Weight;
        }

        throw new InvalidOperationException($"A roll of {roll} was left over after every weight of a total of {total}.");
    }

    /// <summary>
    /// Draws up to <paramref name="count"/> distinct candidates by their integer weight, each from the ones the earlier
    /// draws left. A draw is taken only as the caller reaches its candidate, so a caller can draw of its own between two.
    /// </summary>
    public static IEnumerable<T> PickDistinct<T>(IReadOnlyCollection<T> candidates, int count, Func<T, int> weight, DeterministicRng rng) =>
        PickDistinct(candidates, count, remaining => Pick(remaining, weight, rng));

    /// <summary>Draws up to <paramref name="count"/> distinct candidates, each by <paramref name="drawOne"/> from the ones the earlier draws left.</summary>
    public static IEnumerable<T> PickDistinct<T>(IReadOnlyCollection<T> candidates, int count, Func<IReadOnlyList<T>, T> drawOne)
    {
        var remaining = new List<T>(candidates);
        for (int i = 0; i < count && remaining.Count > 0; i++)
        {
            T drawn = drawOne(remaining);
            remaining.Remove(drawn);
            yield return drawn;
        }
    }
}
