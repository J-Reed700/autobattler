using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// What a unit gains on reaching tier 2, and what its tiers are said to add; the default is a unit that follows its
/// movement archetype's path and is described by the standard text.
/// </summary>
/// <param name="Tier2UnlockTriggerId">
/// The augment the unit gains on reaching tier 2; null for a unit that gains its movement archetype's.
/// </param>
/// <param name="Tier2BonusSummary">What reaching tier 2 adds, in words; null for the standard text.</param>
/// <param name="Tier3BonusSummary">What reaching tier 3 adds, in words; null for the standard text.</param>
public readonly record struct UnitPromotionPath(
    AugmentDefId? Tier2UnlockTriggerId = null,
    string? Tier2BonusSummary = null,
    string? Tier3BonusSummary = null);
