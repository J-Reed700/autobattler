using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Stored expedition score and leaderboard rank of a recorded run.</summary>
public sealed record RunStandingSnapshot(
    RunId RunId,
    RunScoreSnapshot Score,
    int? LeaderboardRank);
