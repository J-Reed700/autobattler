namespace AstralBreach.Application.Snapshots.Telemetry;

/// <summary>Direct offensive output for one unit, splitting effective damage from overkill.</summary>
public sealed record UnitDamageSnapshot(
    int EffectiveDamage,
    int OverkillDamage,
    int AttackDamage,
    int AbilityDamage,
    int StatusDamage,
    int CritBonusDamage,
    int Kills);
