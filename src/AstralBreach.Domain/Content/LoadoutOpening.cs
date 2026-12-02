using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// What a piece of a unit's loadout, an item or its card's enchantment, gives the unit as a battle opens; the default
/// gives nothing.
/// </summary>
/// <param name="StartingShield">The Shield the unit starts the battle with.</param>
/// <param name="StartingManaPercent">The share, from 0 to 1, of its mana the unit starts with; a unit without a cast gains none.</param>
/// <param name="GrantedAugmentId">The augment attached to the unit; null for a piece that attaches none.</param>
public readonly record struct LoadoutOpening(
    int StartingShield = 0,
    double StartingManaPercent = 0.0,
    AugmentDefId? GrantedAugmentId = null);
