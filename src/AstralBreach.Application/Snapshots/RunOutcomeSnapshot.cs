using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Snapshots;

/// <summary>How a finished run ended: won or lost, the act it reached, battles won, elites slain, and floors cleared.</summary>
public sealed record RunOutcomeSnapshot(
    bool Victory,
    int ActReached,
    int BattlesWon,
    int ElitesDefeated,
    int FloorsCleared)
{
    /// <summary>Whether the run won by clearing the Act 4 Mythic Breach rather than extracting after Act 3.</summary>
    public bool IsMythicVictory => Victory && RunActs.IsMythicBreach(ActReached);
}
