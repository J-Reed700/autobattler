namespace AstralBreach.Application.Snapshots;

/// <summary>Retention caps for recent runs and leaderboard entries.</summary>
public sealed record MetaLimitsSnapshot(int MaxRecentRuns, int MaxLeaderboardRuns);
