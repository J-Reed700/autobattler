namespace AstralBreach.Domain.Combat.Traits;

/// <summary>
/// One trait synergy bonus at each tier: <see cref="Inactive"/> below the first tier, then its tier-1 and tier-2 values.
/// </summary>
internal readonly record struct TieredBonus<T>(T Inactive, T Tier1, T Tier2)
{
    /// <summary>A bonus that starts at the first tier and does not grow at the second.</summary>
    public static TieredBonus<T> FromTier1(T inactive, T value) => new(inactive, value, value);

    /// <summary>A bonus only the second tier grants.</summary>
    public static TieredBonus<T> FromTier2(T inactive, T value) => new(inactive, inactive, value);

    /// <summary>The value at <paramref name="tier"/>: the second tier's for any tier above it, the inactive one below the first.</summary>
    public T At(int tier) => tier switch
    {
        >= 2 => Tier2,
        1 => Tier1,
        _ => Inactive
    };
}
