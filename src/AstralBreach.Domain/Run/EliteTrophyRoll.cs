using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Single owner of whether an elite's win drops a hero trophy: both an apex elite's and an ordinary elite's are one roll, an apex one's likelier.</summary>
internal static class EliteTrophyRoll
{
    private const double EliteChance = 0.25;
    private const double ApexChance = 0.60;

    /// <summary>Whether the win of the fight <paramref name="source"/> names drops a trophy, on one draw from <paramref name="rng"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is not an elite fight: a boss always drops its trophy.</exception>
    public static bool Drops(CosmeticDropSource source, DeterministicRng rng) => source switch
    {
        CosmeticDropSource.Elite => rng.NextDouble() < EliteChance,
        CosmeticDropSource.ApexElite => rng.NextDouble() < ApexChance,
        CosmeticDropSource.ActBoss => throw new ArgumentOutOfRangeException(nameof(source), source, "A boss's trophy is not rolled for."),
        _ => throw new ArgumentOutOfRangeException(nameof(source), source, "Unknown cosmetic drop source.")
    };
}
