namespace AstralBreach.Application.Snapshots;

/// <summary>Live countdown timers on a unit in simulation ticks, plus its current basic-attack cadence interval.</summary>
public sealed record UnitCooldownsSnapshot(
    double AttackTicksRemaining,
    double AttackIntervalTicks,
    int MoveTicksRemaining,
    int DashTicksRemaining,
    int BlinkRecoveryTicksRemaining,
    int FreezeTicksRemaining);
