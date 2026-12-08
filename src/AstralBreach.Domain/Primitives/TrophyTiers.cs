using System.Collections.Immutable;

namespace AstralBreach.Domain.Primitives;

/// <summary>Single owner of which fights drop a trophy of each <see cref="TrophyTier"/>.</summary>
public static class TrophyTiers
{
    /// <summary>The fights whose trophy drop can be a cosmetic of <paramref name="tier"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tier"/> is not a defined tier.</exception>
    public static ImmutableArray<CosmeticDropSource> DropSources(TrophyTier tier) => tier switch
    {
        TrophyTier.EliteAndBoss => [CosmeticDropSource.Elite, CosmeticDropSource.ApexElite, CosmeticDropSource.ActBoss],
        TrophyTier.ApexOrBoss => [CosmeticDropSource.ApexElite, CosmeticDropSource.ActBoss],
        TrophyTier.ActBoss => [CosmeticDropSource.ActBoss],
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown trophy tier.")
    };
}
