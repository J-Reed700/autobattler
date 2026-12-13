namespace AstralBreach.Application.Snapshots.Telemetry;

/// <summary>Defensive absorption, effective healing, overheal, shield grants, and Domain-computed totals for one unit.</summary>
public sealed record UnitDefenseSnapshot(
    int ArmorMitigated,
    int ShieldAbsorbed,
    int TotalMitigated,
    int EffectiveHealingDone,
    int OverhealDone,
    int ShieldGranted,
    int TotalSustain);
