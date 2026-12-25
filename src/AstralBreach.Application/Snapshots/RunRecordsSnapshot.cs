using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The player's lifetime run records: runs finished and won, the deepest Breach Depth won (null until a win),
/// each commander's deepest win, best score/grade (null until a run finishes), and consecutive win streaks.
/// </summary>
public sealed record RunRecordsSnapshot(
    int TotalRuns,
    int TotalVictories,
    int? HighestBreachDepthCleared,
    IReadOnlyDictionary<CommanderDefId, int> HighestDepthByCommander,
    int? BestScore,
    RunGrade? BestGrade,
    WinStreakSnapshot Streaks)
{
    public int WinRatePercent => WinRate.Percent(TotalVictories, TotalRuns);
}
