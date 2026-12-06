using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Grade histogram bar row on the Records analytics dashboard.</summary>
internal sealed record LeaderboardGradeBarModel(
    RunGrade Grade,
    string Label,
    int Count,
    string ShareText,
    float FillRatio);
