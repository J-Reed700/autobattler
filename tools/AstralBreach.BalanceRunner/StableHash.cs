namespace AstralBreach.BalanceRunner;

/// <summary>
/// A string hash that is the same in every process, so a trial seeded from a content id replays exactly.
/// .NET randomizes <see cref="string.GetHashCode()"/> per process, which made two runs of a suite seeded from it differ.
/// </summary>
internal static class StableHash
{
    private const ulong FnvOffsetBasis = 14695981039346656037UL;
    private const ulong FnvPrime = 1099511628211UL;

    /// <summary>The 64-bit FNV-1a hash of <paramref name="text"/>'s UTF-16 code units.</summary>
    public static ulong Of(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        ulong hash = FnvOffsetBasis;
        foreach (char unit in text)
        {
            hash = unchecked((hash ^ unit) * FnvPrime);
        }

        return hash;
    }
}
