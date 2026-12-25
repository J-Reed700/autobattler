using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// What a unit gains on reaching tier 2; the default is a unit that follows its movement archetype's path.
/// </summary>
/// <param name="Tier2UnlockTriggerId">
/// The augment the unit gains on reaching tier 2; null for a unit that gains its movement archetype's.
/// </param>
public readonly record struct UnitPromotionPath(AugmentDefId? Tier2UnlockTriggerId = null);
