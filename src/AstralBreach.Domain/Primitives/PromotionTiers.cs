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

    /// <summary>
    /// Whether a unit or a deck card can start at <paramref name="tier"/>: Base, Veteran or Apex. A tier past Apex is only
    /// ever reached by promotion in battle.
    /// </summary>
    public static bool IsStartingTier(int tier) => tier is >= Base and <= Apex;

    /// <summary>Builds the standard exception for an invalid starting tier.</summary>
    public static ArgumentOutOfRangeException InvalidStartingTier(int tier, string paramName) =>
        new(paramName, tier, $"A starting tier is {Base} to {Apex}.");

    /// <summary>Validates that <paramref name="tier"/> is a legal starting tier, throwing otherwise.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tier"/> is outside Base..Apex.</exception>
    public static void RequireStartingTier(int tier, string paramName)
    {
        if (!IsStartingTier(tier))
        {
            throw InvalidStartingTier(tier, paramName);
        }
    }

    /// <summary>Whether <paramref name="tier"/> is above the base tier, so the unit or card has been promoted at least once.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tier"/> is below the base tier.</exception>
    public static bool IsPromoted(int tier) => StageOf(tier).IsPromoted();

    /// <summary>Whether a deck unit card at <paramref name="tier"/> can still ascend to a higher starting tier.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tier"/> is not a valid starting tier.</exception>
    public static bool CanAscendFrom(int tier)
    {
        RequireStartingTier(tier, nameof(tier));
        return tier < Apex;
    }

    /// <summary>Whether <paramref name="tier"/> is the Apex tier.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tier"/> is below <see cref="Base"/>.</exception>
    public static bool IsApexTier(int tier)
    {
        RequireUnitTier(tier, nameof(tier));
        return tier == Apex;
    }

    /// <summary>The starting tier a deck unit card at <paramref name="tier"/> ascends to.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tier"/> is not a tier a deck unit card can ascend from.</exception>
    public static int AscendedFrom(int tier)
    {
        if (!CanAscendFrom(tier))
        {
            throw new ArgumentOutOfRangeException(nameof(tier), tier, $"A deck unit at tier {tier} can't ascend further.");
        }

        return tier + 1;
    }

    /// <summary>The tier a unit at <paramref name="currentTier"/> reaches when promoted by one tier in battle.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="currentTier"/> is below <see cref="Base"/>.</exception>
    public static int Next(int currentTier)
    {
        RequireUnitTier(currentTier, nameof(currentTier));
        return currentTier + 1;
    }

    /// <summary>
    /// The tier a unit at <paramref name="currentTier"/> reaches when promoted by a unit card whose starting tier is
    /// <paramref name="cardStartingTier"/>: at least one tier higher, and at least the combined tiers up to
    /// <see cref="Apex"/> so a Veteran or Apex card is never wasted on a lower-tier copy.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="currentTier"/> is below <see cref="Base"/>, or <paramref name="cardStartingTier"/> is not a
    /// valid starting tier.
    /// </exception>
    public static int TierAfterCardPromotion(int currentTier, int cardStartingTier)
    {
        RequireUnitTier(currentTier, nameof(currentTier));
        RequireStartingTier(cardStartingTier, nameof(cardStartingTier));
        return Math.Max(currentTier + 1, Math.Min(Apex, currentTier + cardStartingTier));
    }

    /// <summary>The stage a unit of <paramref name="tier"/> stands at.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tier"/> is below the base tier.</exception>
    public static PromotionStage StageOf(int tier)
    {
        RequireUnitTier(tier, nameof(tier));
        return tier switch
        {
            Base => PromotionStage.Base,
            Veteran => PromotionStage.Veteran,
            Apex => PromotionStage.Apex,
            _ => PromotionStage.PastApex
        };
    }

    private static void RequireUnitTier(int tier, string paramName)
    {
        if (tier < Base)
        {
            throw new ArgumentOutOfRangeException(paramName, tier, $"A unit's tier starts at {Base}.");
        }
    }
}
