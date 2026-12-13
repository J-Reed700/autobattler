namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>Named tuning weights and turning-point significance scores for causal battle telemetry.</summary>
public static class TelemetryTuning
{
    public const int EffectiveDamageWeight = 1;
    public const int CausalImpactWeight = 1;
    public const int EffectiveHealingWeight = 1;
    public const int ArmorMitigatedWeight = 1;
    public const int ShieldAbsorbedDivisor = 2;
    public const int FreezeSwingValue = 25;
    public const int OverloadBurstSignificanceFloor = 15;
    public const int BulwarkPeelSignificanceFloor = 25;

    public const int BossPhaseBreakBaseScore = 180;
    public const int BossPhaseBreakPerPhaseScore = 20;
    public const int OverloadBurstBaseScore = 100;
    public const int BulwarkPeelBaseScore = 90;
    public const int BossKillingBlowBaseScore = 300;
    public const int KillingBlowBaseScore = 80;
}
