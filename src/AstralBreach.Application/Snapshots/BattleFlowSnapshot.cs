using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Where the battle stands: its mode, phase and outcome, tick, clash pulse, polarity, whether cards may be played, and whether polarity is active.</summary>
public sealed record BattleFlowSnapshot(
    BattleModeKind Mode,
    BattlePhase Phase,
    BattleOutcome Outcome,
    int CurrentTick,
    BattlePulseSnapshot Pulse,
    BattlePolarity Polarity,
    bool CanPlayCards)
{
    /// <summary>Whether polarity is active in this battle, driving both HUD polarity readings and board lighting.</summary>
    public bool IsPolarityActive { get; init; }
}
