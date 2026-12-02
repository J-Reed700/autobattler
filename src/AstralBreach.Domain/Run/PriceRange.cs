using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The span an offer's base price is rolled from, both ends included.</summary>
internal sealed record PriceRange(int Lowest, int Highest)
{
    public int Roll(DeterministicRng rng) => Lowest + rng.NextInt(Highest - Lowest + 1);
}
