using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The player's lifetime run records: runs finished and won, the deepest Breach Depth they have won a run at (null until
/// they win one), and each commander's deepest win (a commander without a win is absent).
/// </summary>
public sealed record RunRecordsSnapshot(
    int TotalRuns,
    int TotalVictories,
    int? HighestBreachDepthCleared,
    IReadOnlyDictionary<CommanderDefId, int> HighestDepthByCommander);
