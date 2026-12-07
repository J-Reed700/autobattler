namespace AstralBreach.Domain.Primitives;

/// <summary>The tiers at which a promotion unlocks something, named once for the rules and the content that state them.</summary>
public static class PromotionTiers
{
    /// <summary>The tier a unit starts at.</summary>
    public const int Base = 1;

    /// <summary>The tier a unit reaches by its first promotion, which unlocks its archetype's augment.</summary>
    public const int Veteran = 2;

    /// <summary>The tier a unit reaches by its second promotion, which unlocks the apex augment.</summary>
    public const int Apex = 3;

    /// <summary>
    /// The tier a unit reaches by its third promotion, the first past Apex. A unit can be promoted further, and every
    /// later tier stands at this stage.
    /// </summary>
    public const int PastApex = 4;

    /// <summary>Whether a deck card can permanently carry <paramref name="tier"/>: Base (1), Veteran (2) or Apex (3).</summary>
    public static bool IsDeckStartingTier(int tier) => tier is >= Base and <= Apex;

    /// <summary>Whether a deck unit card at <paramref name="tier"/> can still ascend to a higher starting tier.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tier"/> is not a valid deck starting tier.</exception>
    public static bool CanAscendFrom(int tier)
    {
        if (!IsDeckStartingTier(tier))
        {
            throw new ArgumentOutOfRangeException(nameof(tier), tier, $"A deck unit's starting tier is {Base} to {Apex}.");
        }

        return tier < Apex;
    }

    /// <summary>The stage a unit of <paramref name="tier"/> stands at.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tier"/> is below the base tier.</exception>
    public static PromotionStage StageOf(int tier) => tier switch
    {
        < Base => throw new ArgumentOutOfRangeException(nameof(tier), tier, "A unit's tier starts at 1."),
        Base => PromotionStage.Base,
        Veteran => PromotionStage.Veteran,
        Apex => PromotionStage.Apex,
        _ => PromotionStage.PastApex
    };
}
