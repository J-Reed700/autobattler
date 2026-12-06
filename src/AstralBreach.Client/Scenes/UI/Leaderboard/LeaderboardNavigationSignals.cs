using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Navigation and external actions emitted by the leaderboard overlay.</summary>
internal sealed record LeaderboardNavigationSignals(
    Action Close,
    Action<LeaderboardTab> SelectTab,
    Action<RunId> InspectRun,
    Action<CommanderDefId> FilterByCommander,
    Action<CommanderDefId, BattleModeKind, ulong, int> LoadSeed);
