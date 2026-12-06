using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Filter, sort, and selection actions inside the leaderboard views.</summary>
internal sealed record LeaderboardQuerySignals(
    Action<LeaderboardFilter> ChangeFilter,
    Action ResetFilters,
    Action<RunId> SelectRun,
    Action<LeaderboardCommanderSortKind> SortCommanders);
