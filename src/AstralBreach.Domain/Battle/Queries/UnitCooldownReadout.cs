namespace AstralBreach.Domain.Battle.Queries;

/// <summary>Live countdown timers on a unit, in simulation ticks, plus its current basic-attack cadence interval.</summary>
/// <param name="AttackTicksRemaining">Ticks left until the unit's next basic attack may fire.</param>
/// <param name="AttackIntervalTicks">Ticks between basic attacks at the unit's current haste; zero when it cannot basic attack.</param>
/// <param name="MoveTicksRemaining">Ticks left until the unit may step again.</param>
/// <param name="DashTicksRemaining">Ticks left until a skirmisher may retreat-dash again.</param>
/// <param name="BlinkRecoveryTicksRemaining">Ticks left of post-blink recovery before the unit can act or cast.</param>
/// <param name="FreezeTicksRemaining">Ticks left of Stasis freeze; zero when unfrozen.</param>
public sealed record UnitCooldownReadout(
    double AttackTicksRemaining,
    double AttackIntervalTicks,
    int MoveTicksRemaining,
    int DashTicksRemaining,
    int BlinkRecoveryTicksRemaining,
    int FreezeTicksRemaining);
