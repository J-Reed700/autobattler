namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The player's progress across runs: lifetime records, latest runs, top ranked leaderboard entries,
/// per-commander lifetime standings, retention limits, and Hero cosmetics.
/// </summary>
public sealed record MetaSnapshot(
    RunRecordsSnapshot Records,
    IReadOnlyList<RunHistorySnapshot> RecentRuns,
    IReadOnlyList<LeaderboardEntrySnapshot> Leaderboard,
    IReadOnlyList<CommanderStandingSnapshot> CommanderStandings,
    MetaLimitsSnapshot Limits,
    HeroCosmeticsSnapshot Cosmetics);
