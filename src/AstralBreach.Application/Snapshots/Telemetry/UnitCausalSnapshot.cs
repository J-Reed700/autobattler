namespace AstralBreach.Application.Snapshots.Telemetry;

/// <summary>Causal value enabled by one unit through Overload, granted shields, Blight denial, Bulwark peel, and freezes.</summary>
public sealed record UnitCausalSnapshot(
    int OverloadDamageEnabled,
    int ShieldMitigationEnabled,
    int BlightHealingDenied,
    int PeelDamageAbsorbed,
    int FreezesTriggered,
    int FreezeValue,
    int TotalEnabled);
