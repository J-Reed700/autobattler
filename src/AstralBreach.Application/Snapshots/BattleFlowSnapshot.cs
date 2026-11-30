using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Where the battle stands: its mode, phase and outcome, the pulse and tick it has reached, and the current polarity.</summary>
public sealed record BattleFlowSnapshot(
    BattleModeKind Mode,
    BattlePhase Phase,
    BattleOutcome Outcome,
    int CurrentTick,
    int PulseNumber,
    int PulseTicksRemaining,
    BattlePolarity Polarity);
