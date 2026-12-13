namespace AstralBreach.Application.Snapshots.Telemetry;

/// <summary>One clash pulse's aggregated combat flow for the pulse-by-pulse timeline sparkline.</summary>
public sealed record PulseTelemetrySnapshot(
    int PulseNumber,
    int PlayerEffectiveDamage,
    int EnemyEffectiveDamage,
    int PlayerCausalImpact);
