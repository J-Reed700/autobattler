namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>Defensive absorption, healing, overhealing, and shielding totals for one unit.</summary>
public sealed record UnitDefenseTotals(
    int ArmorMitigated,
    int ShieldAbsorbed,
    int EffectiveHealingDone,
    int OverhealDone,
    int ShieldGranted)
{
    /// <summary>Total damage mitigated by this unit's Armor and Shields.</summary>
    public int TotalMitigated => ArmorMitigated + ShieldAbsorbed;

    /// <summary>Total effective healing and shielding output granted by this unit.</summary>
    public int TotalSustain => EffectiveHealingDone + ShieldGranted;
}
