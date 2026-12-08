using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Single owner of whether an elite's win drops a hero trophy: an apex elite's always does, an ordinary elite's on a roll.</summary>
internal static class EliteTrophyRoll
{
    private const double EliteChance = 0.80;

    /// <summary>Whether the win of the fight <paramref name="source"/> names drops a trophy; an apex win draws nothing from <paramref name="rng"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is not an elite fight: a boss always drops its trophy.</exception>
    public static bool Drops(CosmeticDropSource source, DeterministicRng rng) => source switch
    {
        CosmeticDropSource.Elite => rng.NextDouble() < EliteChance,
        CosmeticDropSource.ApexElite => true,
        CosmeticDropSource.ActBoss => throw new ArgumentOutOfRangeException(nameof(source), source, "A boss's trophy is not rolled for."),
        _ => throw new ArgumentOutOfRangeException(nameof(source), source, "Unknown cosmetic drop source.")
    };
}
