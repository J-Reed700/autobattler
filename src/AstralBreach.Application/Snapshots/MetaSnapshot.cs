namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The player's progress across runs: their lifetime records, their latest finished runs (newest first) and how many of
/// the latest the profile keeps, the number of acts every run has, and their Hero cosmetics.
/// </summary>
public sealed record MetaSnapshot(
    RunRecordsSnapshot Records,
    IReadOnlyList<RunHistorySnapshot> RecentRuns,
    int MaxRecentRuns,
    int TotalActs,
    HeroCosmeticsSnapshot Cosmetics);
