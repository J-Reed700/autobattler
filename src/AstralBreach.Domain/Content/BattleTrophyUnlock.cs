using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>A cosmetic dropped as a trophy by the fights of <see cref="Tier"/>; no run's mastery earns it.</summary>
public sealed record BattleTrophyUnlock : CosmeticUnlockRule
{
    public BattleTrophyUnlock(TrophyTier tier)
    {
        if (!Enum.IsDefined(tier))
        {
            throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown trophy tier.");
        }

        Tier = tier;
    }

    public TrophyTier Tier { get; }

    private protected override bool DropsFrom(CosmeticDropSource source) => TrophyTiers.DropSources(Tier).Contains(source);

    private protected override bool EarnedBy(bool victory, int breachDepth, RunGrade grade) => false;
}
