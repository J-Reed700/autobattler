namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Combined navigation and query signals passed to leaderboard components.</summary>
internal sealed record LeaderboardSignals(
    LeaderboardNavigationSignals Navigation,
    LeaderboardQuerySignals Query);
