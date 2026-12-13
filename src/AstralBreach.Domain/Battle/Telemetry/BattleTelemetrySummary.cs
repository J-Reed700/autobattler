using System.Collections.Immutable;

namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>Immutable causal battle recount summary computed read-only by <see cref="BattleTelemetryLedger"/>.</summary>
public sealed record BattleTelemetrySummary(
    ImmutableArray<UnitTelemetrySummary> Units,
    ImmutableArray<PulseTelemetryBucket> Pulses,
    TurningPointRecord? TurningPoint,
    TeamTelemetryTotals PlayerTotals);
