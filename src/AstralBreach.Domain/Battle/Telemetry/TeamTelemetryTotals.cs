namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>Player-side headline telemetry totals.</summary>
public sealed record TeamTelemetryTotals(
    int EffectiveDamage,
    int OverkillDamage,
    int CausalImpact,
    int DamageMitigated);
