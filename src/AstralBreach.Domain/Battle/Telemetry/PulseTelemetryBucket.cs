namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>One clash pulse's aggregated combat flow for the pulse-by-pulse timeline sparkline.</summary>
public sealed record PulseTelemetryBucket(
    int PulseNumber,
    int PlayerEffectiveDamage,
    int EnemyEffectiveDamage,
    int PlayerCausalImpact);
