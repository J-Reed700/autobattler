namespace AstralBreach.Domain.Run.Picking;

/// <summary>Widens an unowned-relic pick's candidates with what a narrower rule left out, when too few were left to pick from.</summary>
internal static class CandidateWidening
{
    /// <summary>Adds each of <paramref name="source"/> that <paramref name="eligible"/> allows and <paramref name="candidates"/> doesn't hold yet, by <paramref name="keyOf"/>.</summary>
    public static void AddMissing<T, TKey>(List<T> candidates, IEnumerable<T> source, Func<T, bool> eligible, Func<T, TKey> keyOf)
        where TKey : IEquatable<TKey>
    {
        foreach (T candidate in source)
        {
            TKey key = keyOf(candidate);
            if (eligible(candidate) && !candidates.Exists(held => keyOf(held).Equals(key)))
            {
                candidates.Add(candidate);
            }
        }
    }
}
