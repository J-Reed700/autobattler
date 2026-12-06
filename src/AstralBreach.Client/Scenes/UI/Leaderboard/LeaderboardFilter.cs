using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Active filter and sort state for the Breach Leaderboard rankings view.</summary>
internal sealed record LeaderboardFilter(
    CommanderDefId? Commander,
    BattleModeKind? Mode,
    LeaderboardOutcomeFilter Outcome,
    int? BreachDepth,
    LeaderboardSortKind Sort)
{
    public static LeaderboardFilter Default { get; } = new(null, null, LeaderboardOutcomeFilter.All, null, LeaderboardSortKind.Score);

    public bool HasActiveFilters =>
        Commander.HasValue || Mode.HasValue || Outcome != LeaderboardOutcomeFilter.All || BreachDepth.HasValue;
}
