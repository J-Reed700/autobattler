namespace AstralBreach.Domain.Combat.ValueObjects;

public readonly record struct DamageResult(
    int RawAmount,
    int FinalAmount,
    int ShieldAbsorbed,
    int HpDamage,
    bool WasCritical,
    bool BrokeShield,
    bool KilledTarget);
