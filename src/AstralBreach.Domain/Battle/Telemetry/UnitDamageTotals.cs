namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>Direct offensive output of one unit, separating effective damage from wasted overkill.</summary>
public sealed record UnitDamageTotals(
    int EffectiveDamage,
    int OverkillDamage,
    int AttackDamage,
    int AbilityDamage,
    int StatusDamage,
    int CritBonusDamage,
    int Kills);
