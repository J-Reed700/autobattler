using AstralBreach.Domain.Battle.Telemetry;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;

namespace AstralBreach.Domain.Battle.Damage;

/// <summary>Downstream reactions a landed hit feeds into: deaths, threat buildup, telemetry, and surviving-hit callbacks.</summary>
internal sealed record DamageSinks(
    UnitDeaths Deaths,
    ThreatTable Threat,
    BattleTelemetryLedger Telemetry,
    Action<Unit, Unit?> OnDamageSurvived);
