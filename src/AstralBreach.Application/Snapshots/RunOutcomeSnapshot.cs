using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>How a finished run ended: won or lost, the act it reached, battles won, elites slain, floors cleared, and the victory tier it achieved.</summary>
public sealed record RunOutcomeSnapshot(
    bool Victory,
    int ActReached,
    int BattlesWon,
    int ElitesDefeated,
    int FloorsCleared,
    RunVictoryTier VictoryTier);
