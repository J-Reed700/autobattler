namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Formatted career metrics for a single commander card.</summary>
internal sealed record LeaderboardCommanderMetricsModel(
    int Runs,
    float WinFillRatio,
    string WinRateText,
    string BestScoreText,
    string BestDepthText,
    string CombatSummary);
