using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots.Telemetry;

/// <summary>Stable identity of a unit recorded in battle telemetry.</summary>
public sealed record UnitTelemetryIdentitySnapshot(
    UnitId Id,
    string Name,
    Faction Faction);
