namespace AstralBreach.Application.Snapshots.Telemetry;

/// <summary>Player-side headline telemetry totals.</summary>
public sealed record TeamTelemetrySnapshot(
    int EffectiveDamage,
    int OverkillDamage,
    int CausalImpact,
    int DamageMitigated);
