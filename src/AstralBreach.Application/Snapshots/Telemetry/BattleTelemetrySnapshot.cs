using System.Collections.Immutable;

namespace AstralBreach.Application.Snapshots.Telemetry;

/// <summary>Immutable causal battle recount snapshot for live recount bars and post-battle debrief.</summary>
public sealed record BattleTelemetrySnapshot(
    ImmutableArray<UnitTelemetrySnapshot> Units,
    ImmutableArray<PulseTelemetrySnapshot> Pulses,
    TurningPointSnapshot? TurningPoint,
    TeamTelemetrySnapshot PlayerTotals);
