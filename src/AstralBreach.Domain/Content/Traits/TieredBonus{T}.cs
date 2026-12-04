namespace AstralBreach.Domain.Content.Traits;

/// <summary>
/// One trait synergy bonus at each tier: <see cref="Inactive"/> below the first tier, then its tier-1 and tier-2 values.
/// </summary>
public readonly record struct TieredBonus<T>(T Inactive, T Tier1, T Tier2)
{
    /// <summary>The value at <paramref name="tier"/>: the second tier's for any tier above it, the inactive one below the first.</summary>
    public T At(int tier) => tier switch
    {
        >= 2 => Tier2,
        1 => Tier1,
        _ => Inactive
    };
}
