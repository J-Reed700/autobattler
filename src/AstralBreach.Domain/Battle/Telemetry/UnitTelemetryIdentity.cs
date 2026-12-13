using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>Stable identity of a unit that participated in a battle (retained even after the unit falls).</summary>
public sealed record UnitTelemetryIdentity(
    UnitId Id,
    string Name,
    Faction Faction);
