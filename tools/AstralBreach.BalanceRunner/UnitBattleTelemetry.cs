using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner;

/// <summary>
/// Mutable per-battle telemetry accumulator for a single player <see cref="UnitDefId"/>.
/// </summary>
internal sealed class UnitBattleTelemetry
{
    public UnitBattleTelemetry(UnitDefId unitDefId)
    {
        UnitDefId = unitDefId;
    }

    public UnitDefId UnitDefId { get; }
    public int Deployments { get; set; }
    public long TotalDamageDealt { get; set; }
    public int TotalKills { get; set; }
    public int TotalAbilityCasts { get; set; }
    public long TotalShieldGranted { get; set; }
    public long TotalHealApplied { get; set; }
    public int TotalBlightApplied { get; set; }
    public int TotalStasisApplied { get; set; }
    public int TotalRiftBleedApplied { get; set; }
    public int TotalBurnApplied { get; set; }
    public long TotalDamageTaken { get; set; }
    public int Deaths { get; set; }

    public void AddFrom(UnitBattleTelemetry other)
    {
        Deployments += other.Deployments;
        TotalDamageDealt += other.TotalDamageDealt;
        TotalKills += other.TotalKills;
        TotalAbilityCasts += other.TotalAbilityCasts;
        TotalShieldGranted += other.TotalShieldGranted;
        TotalHealApplied += other.TotalHealApplied;
        TotalBlightApplied += other.TotalBlightApplied;
        TotalStasisApplied += other.TotalStasisApplied;
        TotalRiftBleedApplied += other.TotalRiftBleedApplied;
        TotalBurnApplied += other.TotalBurnApplied;
        TotalDamageTaken += other.TotalDamageTaken;
        Deaths += other.Deaths;
    }
}
