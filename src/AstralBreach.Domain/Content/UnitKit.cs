namespace AstralBreach.Domain.Content;

/// <summary>What a unit brings into battle besides its stats.</summary>
/// <param name="InnateTriggers">
/// The triggers every unit of this kind listens with from the moment it is placed; empty for a unit with none.
/// </param>
/// <param name="ActiveAbility">The ability the unit casts; null for a unit without one.</param>
/// <param name="CommandPhaseEnergyBonus">The Energy the unit adds to each command phase while it is on the board.</param>
/// <param name="BossPhases">Ordered HP-threshold phases the unit shifts through in battle; null or empty for single-phase units.</param>
public sealed record UnitKit(
    IReadOnlyList<TriggerDefinition> InnateTriggers,
    AbilityDefinition? ActiveAbility = null,
    int CommandPhaseEnergyBonus = 0,
    IReadOnlyList<BossPhaseDefinition>? BossPhases = null)
{
    /// <summary>The boss phases in trigger order; empty when the unit has none.</summary>
    public IReadOnlyList<BossPhaseDefinition> Phases => BossPhases ?? [];
}
