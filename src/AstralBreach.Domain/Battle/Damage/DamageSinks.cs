using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;

namespace AstralBreach.Domain.Battle.Damage;

/// <summary>Downstream reactions a landed hit feeds into: deaths, threat buildup, and surviving-hit callbacks.</summary>
internal sealed record DamageSinks(
    UnitDeaths Deaths,
    ThreatTable Threat,
    Action<Unit, Unit?> OnDamageSurvived);
