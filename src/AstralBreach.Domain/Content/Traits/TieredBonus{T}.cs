namespace AstralBreach.Domain.Content.Traits;

/// <summary>
/// One trait synergy bonus at each tier: <see cref="Inactive"/> below the first tier, then its tier-1 and tier-2 values.
/// </summary>
public readonly record struct TieredBonus<T>(T Inactive, T Tier1, T Tier2)
{
    /// <summary>The value at <paramref name="tier"/>: 0 (inactive), 1, or 2.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tier"/> is not 0, 1, or 2.</exception>
    public T At(int tier) => tier switch
    {
        0 => Inactive,
        1 => Tier1,
        2 => Tier2,
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "A trait synergy tier is 0 (inactive), 1, or 2.")
    };
}
