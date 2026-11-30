namespace AstralBreach.Application.Snapshots;

/// <summary>How far the run has come: the act it is in, the battles it has won, and what its last anomaly event did.</summary>
public sealed record RunProgressSnapshot(
    int ActNumber,
    int TotalActs,
    int BattlesWon,
    int ElitesDefeated,
    string? LastEventSummary);
