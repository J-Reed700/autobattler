using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Formats the Title Screen button label summarizing the player's top score.</summary>
internal static class LeaderboardButtonText
{
    public static string ForTitle(RunRecordsSnapshot records)
    {
        ArgumentNullException.ThrowIfNull(records);
        return records.BestScore is int bestScore
            ? $"LEADERBOARD · {RunScoreText.FormatScore(bestScore)}"
            : "LEADERBOARD";
    }
}
