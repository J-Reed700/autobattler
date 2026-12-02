using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// One seeded draw from weighted candidates: each candidate's chance is its weight over the total, and the draw
/// takes exactly one number from the generator.
/// </summary>
internal static class WeightedPick
{
    public static int Index<T>(IReadOnlyList<T> candidates, Func<T, int> weight, DeterministicRng rng)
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
                return i;
            }
        }

        return candidates.Count - 1;
    }
}
