using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>Complete telemetry row for a single battle participant, with its impact score and tactical award if any.</summary>
public sealed record UnitTelemetrySummary(
    UnitTelemetryIdentity Identity,
    UnitDamageTotals Damage,
    UnitCausalTotals Causal,
    UnitDefenseTotals Defense,
    int ImpactScore,
    UnitAwardKind? Award)
{
    /// <summary>Total defensive contribution used for Iron Wall and Tanked recount ranking.</summary>
    public int TankedScore => Defense.TotalMitigated + Causal.PeelDamageAbsorbed;
}
