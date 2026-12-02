using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>A kind of unit: its stats, how it moves and picks targets, and what it does in battle.</summary>
/// <param name="Id">The unit's ID.</param>
/// <param name="Name">The name the unit is shown by.</param>
/// <param name="Profile">What kind of unit it is, and how it moves and picks targets.</param>
/// <param name="BaseStats">The unit's stats before any bonus.</param>
/// <param name="Reforming">
/// Whether the unit's card goes to the discard pile when the unit dies, to be drawn again, rather than fracturing
/// for the rest of the battle.
/// </param>
/// <param name="Kit">What the unit brings into battle besides its stats.</param>
/// <param name="Promotion">What the unit gains on reaching tier 2, and what its tiers are said to add.</param>
public sealed record UnitDefinition(
    UnitDefId Id,
    string Name,
    UnitProfile Profile,
    UnitStats BaseStats,
    bool Reforming,
    UnitKit Kit,
    UnitPromotionPath Promotion = default);
