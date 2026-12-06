namespace AstralBreach.Application.Snapshots;

/// <summary>One ranked entry on the Breach Leaderboard with its 1-based overall rank.</summary>
public sealed record LeaderboardEntrySnapshot(int OverallRank, RunHistorySnapshot Run);
