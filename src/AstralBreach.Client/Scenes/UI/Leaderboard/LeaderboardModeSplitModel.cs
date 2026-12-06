using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Performance comparison metrics for one combat mode (Tactical Clash or Real-Time Blitz).</summary>
internal sealed record LeaderboardModeSplitModel(
    BattleModeKind Mode,
    string Name,
    int Runs,
    int Victories,
    string WinRateText,
    string BestScoreText,
    string BestDepthText);
