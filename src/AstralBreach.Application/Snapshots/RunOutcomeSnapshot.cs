namespace AstralBreach.Application.Snapshots;

/// <summary>How a finished run ended: won or lost, the act it reached, and the battles it won.</summary>
public sealed record RunOutcomeSnapshot(bool Victory, int ActReached, int BattlesWon, int ElitesDefeated);
