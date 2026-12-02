using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// One seeded pick from weighted items: each item's chance is its weight over the total, and the pick takes exactly one
/// number from the generator, a fraction of the total.
/// </summary>
internal static class WeightedRoll
{
    public static T Pick<T>(IReadOnlyList<Weighted<T>> items, DeterministicRng rng)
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
}
