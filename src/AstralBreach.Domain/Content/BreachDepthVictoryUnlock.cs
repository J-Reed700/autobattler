using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>A cosmetic earned by a victory at <see cref="Depth"/> or deeper; no battle drops it.</summary>
public sealed record BreachDepthVictoryUnlock : CosmeticUnlockRule
{
    public BreachDepthVictoryUnlock(int depth)
    {
        if (!BreachDepthModifiers.IsBreachDepth(depth))
        {
            throw new ArgumentOutOfRangeException(nameof(depth), depth, $"A victory unlock needs a depth where {BreachDepthModifiers.PlayedRange}.");
        }

        Depth = depth;
    }

    public int Depth { get; }

    private protected override bool DropsFrom(CosmeticDropSource source) => false;

    private protected override bool EarnedBy(bool victory, int breachDepth, RunGrade grade) => victory && breachDepth >= Depth;
}
