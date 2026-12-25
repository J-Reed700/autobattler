using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>One commander's row of Depth 0..5 victory indicators in the Conquest Matrix.</summary>
internal sealed record LeaderboardMatrixRowModel(
    CommanderDefId CommanderId,
    string CommanderName,
    FactionTag FactionTag,
    IReadOnlyList<bool> ClearedDepths,
    int ClearedCount);
