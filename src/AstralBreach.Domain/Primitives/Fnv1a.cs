namespace AstralBreach.Domain.Primitives;

/// <summary>
/// The 64-bit FNV-1a constants and its one step. The caller chooses what a step mixes (a byte, a UTF-16 code unit,
/// a whole 64-bit value); each choice gives a different hash, and every one is stable across processes and machines,
/// which <see cref="HashCode"/> and <see cref="string.GetHashCode()"/> deliberately are not.
/// </summary>
public static class Fnv1a
{
    /// <summary>The hash of nothing: where every run starts.</summary>
    public const ulong OffsetBasis = 14695981039346656037UL;

    private const ulong Prime = 1099511628211UL;

    /// <summary>Mixes <paramref name="value"/> into <paramref name="hash"/>: xor, then multiply by the prime, wrapping on overflow.</summary>
    public static ulong Step(ulong hash, ulong value) => unchecked((hash ^ value) * Prime);
}
