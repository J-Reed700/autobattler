namespace AstralBreach.Application.Snapshots;

/// <summary>A living unit's live combat readout projected from the Domain's single-owner rules.</summary>
public sealed record UnitCombatSnapshot(
    UnitCooldownsSnapshot Cooldowns,
    UnitTargetSnapshot? Target,
    double EffectiveHaste,
    int EffectiveAttackDamage,
    bool CanCastAbility,
    bool IsTaunted,
    double CommanderThreat);
