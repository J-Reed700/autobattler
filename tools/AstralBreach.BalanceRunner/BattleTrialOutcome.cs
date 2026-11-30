namespace AstralBreach.BalanceRunner;

internal sealed record BattleTrialOutcome(
    bool Won,
    int HpLeft,
    int MaxHp,
    double HpLeftPercent,
    int Pulses,
    BattleTelemetryCollector Telemetry);
