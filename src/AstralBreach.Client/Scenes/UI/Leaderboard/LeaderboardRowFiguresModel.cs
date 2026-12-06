namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Compact right-hand numeric columns for one row in the ranked table.</summary>
internal sealed record LeaderboardRowFiguresModel(
    string Score,
    string Depth,
    string Mode,
    bool Victory,
    string Outcome,
    string Record);
