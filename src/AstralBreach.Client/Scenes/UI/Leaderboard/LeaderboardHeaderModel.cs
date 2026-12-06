using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Career KPI summary displayed across the leaderboard header bar.</summary>
internal sealed record LeaderboardHeaderModel(
    string BestScore,
    RunGrade? BestGrade,
    string WinRate,
    string BestDepth,
    string StreakText,
    string TotalRuns);
