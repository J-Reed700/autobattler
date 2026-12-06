using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>One personal-best milestone plaque on the Records tab.</summary>
internal sealed record LeaderboardRecordPlaqueModel(
    string Title,
    string Value,
    string HolderText,
    RunId? HolderRunId,
    bool IsClaimed);
