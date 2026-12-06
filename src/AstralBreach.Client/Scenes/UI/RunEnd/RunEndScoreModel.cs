using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>Score, grade, depth multiplier, optional leaderboard rank badge, and feat tags for a finished run.</summary>
internal sealed record RunEndScoreModel(
    RunId RunId,
    RunGrade Grade,
    string ScoreText,
    string MultiplierText,
    string? RankText,
    bool IsNewTopRecord,
    IReadOnlyList<(string BadgeText, string Tooltip)> Feats);
