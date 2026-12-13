using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots.Telemetry;

/// <summary>Complete ranked telemetry row for a single battle participant.</summary>
public sealed record UnitTelemetrySnapshot(
    UnitTelemetryIdentitySnapshot Identity,
    UnitDamageSnapshot Damage,
    UnitCausalSnapshot Causal,
    UnitDefenseSnapshot Defense,
    int TankedScore,
    UnitAwardKind? Award);
