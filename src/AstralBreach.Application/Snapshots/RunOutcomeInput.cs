namespace AstralBreach.Application.Snapshots;

/// <summary>Outcome inputs of a recorded expedition fixture: whether it won, how far it got, and what it beat.</summary>
public sealed record RunOutcomeInput(
    bool Victory,
    int ActReached,
    int BattlesWon,
    int ElitesDefeated,
    int FloorsCleared);
