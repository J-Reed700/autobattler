namespace AstralBreach.Domain.Battle.Augments;

/// <summary>The tiers at which a promotion unlocks something, named once for the rules and the content that state them.</summary>
public static class PromotionTiers
{
    /// <summary>The tier a unit reaches by its first promotion, which unlocks its archetype's augment.</summary>
    public const int Veteran = 2;

    /// <summary>The tier a unit reaches by its second promotion, which unlocks the apex augment.</summary>
    public const int Apex = 3;
}
