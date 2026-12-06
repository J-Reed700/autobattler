using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Row view-model for a single entry in the Rankings tab.</summary>
internal sealed record LeaderboardRowModel(
    RunId RunId,
    int Rank,
    RunGrade Grade,
    UnitDefId CommanderUnitId,
    string CommanderLabel,
    string FeatsTag,
    LeaderboardRowFiguresModel Figures);
