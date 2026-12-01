namespace AstralBreach.Domain.Meta;

/// <summary>How a finished run ended: won or lost, how far it got, and what it beat on the way.</summary>
/// <param name="Victory">Whether the run was won.</param>
/// <param name="ActReached">The act the run ended in.</param>
/// <param name="BattlesWon">The battles the run won, elites included.</param>
/// <param name="ElitesDefeated">The elites the run defeated.</param>
public sealed record RunOutcome(bool Victory, int ActReached, int BattlesWon, int ElitesDefeated);
