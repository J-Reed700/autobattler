namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>One scoring weight, feat bonus, or grade threshold line displayed in the scoring rubric.</summary>
internal sealed record LeaderboardRubricItemModel(string Name, string Points, string Detail);
