namespace AstralBreach.Domain.Content;

/// <summary>What a unit brings into battle besides its stats.</summary>
/// <param name="InnateTriggers">
/// The triggers every unit of this kind listens with from the moment it is placed; empty for a unit with none.
/// </param>
/// <param name="ActiveAbility">The ability the unit casts; null for a unit without one.</param>
/// <param name="CommandPhaseEnergyBonus">The Energy the unit adds to each command phase while it is on the board.</param>
public sealed record UnitKit(
    IReadOnlyList<TriggerDefinition> InnateTriggers,
    AbilityDefinition? ActiveAbility = null,
    int CommandPhaseEnergyBonus = 0);
