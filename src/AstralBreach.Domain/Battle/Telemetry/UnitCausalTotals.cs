namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>
/// Causal impact this unit enabled for its side through debuffs, shields, anti-heal, Bulwark peeling, and freezes.
/// </summary>
public sealed record UnitCausalTotals(
    int OverloadDamageEnabled,
    int ShieldMitigationEnabled,
    int BlightHealingDenied,
    int PeelDamageAbsorbed,
    int FreezesTriggered)
{
    /// <summary>Weighted causal impact contributed by Stasis freezes.</summary>
    public int FreezeValue => FreezesTriggered * TelemetryTuning.FreezeSwingValue;

    /// <summary>Total numeric damage amplified, blocked via granted shields, denied via Blight, peeled, or freeze-weighted.</summary>
    public int TotalEnabled =>
        OverloadDamageEnabled + ShieldMitigationEnabled + BlightHealingDenied + PeelDamageAbsorbed + FreezeValue;
}
