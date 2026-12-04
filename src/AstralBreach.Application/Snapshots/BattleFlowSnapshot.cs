using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Where the battle stands: its mode, phase and outcome, the tick it has reached, its clash pulse, the current polarity, and whether its mode lets the player play cards now.</summary>
public sealed record BattleFlowSnapshot(
    BattleModeKind Mode,
    BattlePhase Phase,
    BattleOutcome Outcome,
    int CurrentTick,
    BattlePulseSnapshot Pulse,
    BattlePolarity Polarity,
    bool CanPlayCards);
