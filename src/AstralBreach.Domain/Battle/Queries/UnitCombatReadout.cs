namespace AstralBreach.Domain.Battle.Queries;

/// <summary>A living unit's live combat readout computed from the battle's real rules without mutating state.</summary>
/// <param name="Cooldowns">Current attack, move, dash, blink-recovery and freeze timers.</param>
/// <param name="Target">Current targeting decision and range check, or null when no opposing unit lives.</param>
/// <param name="EffectiveHaste">Attacks per second after Stasis slow and faction synergies.</param>
/// <param name="EffectiveAttackDamage">Raw basic-attack damage after Swarm and Forge synergies.</param>
/// <param name="CanCastAbility">Whether the unit can cast its active ability right now.</param>
/// <param name="IsTaunted">Whether an enemy taunt currently overrides the unit's target choice.</param>
/// <param name="CommanderThreat">Recent threat this unit has dealt to the opposing Commander (triggers Bulwark peel when positive).</param>
public sealed record UnitCombatReadout(
    UnitCooldownReadout Cooldowns,
    UnitTargetReadout? Target,
    double EffectiveHaste,
    int EffectiveAttackDamage,
    bool CanCastAbility,
    bool IsTaunted,
    double CommanderThreat);
