namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The player's progress across runs: lifetime records, latest runs, top ranked leaderboard entries,
/// per-commander standings, career analytics, retention limits, and Hero cosmetics.
/// </summary>
public sealed record MetaSnapshot(
    RunRecordsSnapshot Records,
    IReadOnlyList<RunHistorySnapshot> RecentRuns,
    IReadOnlyList<LeaderboardEntrySnapshot> Leaderboard,
    IReadOnlyList<CommanderStandingSnapshot> CommanderStandings,
    LeaderboardAnalyticsSnapshot Analytics,
    MetaLimitsSnapshot Limits,
    HeroCosmeticsSnapshot Cosmetics);
