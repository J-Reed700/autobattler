namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The player's progress across runs: their lifetime records, their latest finished runs (newest first), the number of
/// acts every run has, and their Hero cosmetics.
/// </summary>
public sealed record MetaSnapshot(
    RunRecordsSnapshot Records,
    IReadOnlyList<RunHistorySnapshot> RecentRuns,
    int TotalActs,
    HeroCosmeticsSnapshot Cosmetics);
