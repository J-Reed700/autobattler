using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>View-model for one commander row in the Commanders tab.</summary>
internal sealed record LeaderboardCommanderCardModel(
    CommanderDefId CommanderId,
    UnitDefId UnitId,
    FactionTag FactionTag,
    string Name,
    RunGrade? BestGrade,
    LeaderboardCommanderMetricsModel Metrics,
    LeaderboardCommanderCosmeticsModel Cosmetics);
