namespace AstralBreach.Application.Snapshots;

/// <summary>Retention caps for recent runs and leaderboard entries alongside total campaign acts.</summary>
public sealed record MetaLimitsSnapshot(int MaxRecentRuns, int MaxLeaderboardRuns, int TotalActs);
