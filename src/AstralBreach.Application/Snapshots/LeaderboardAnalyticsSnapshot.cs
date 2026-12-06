using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Lifetime career milestones, combat mode standings, and top-leaderboard grade counts computed by Domain.</summary>
public sealed record LeaderboardAnalyticsSnapshot(
    CareerRecordsSnapshot CareerRecords,
    IReadOnlyList<ModeStandingSnapshot> ModeStandings,
    IReadOnlyDictionary<RunGrade, int> LeaderboardGradeCounts);
