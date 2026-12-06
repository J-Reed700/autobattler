using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Maps ranked leaderboard snapshots to compact table rows.</summary>
internal static class LeaderboardRowMapper
{
    public static IReadOnlyList<LeaderboardRowModel> Map(
        IReadOnlyList<LeaderboardEntrySnapshot> entries,
        IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(catalog);
        return [.. entries.Select(entry => MapOne(entry, catalog))];
    }

    public static LeaderboardRowModel MapOne(LeaderboardEntrySnapshot entry, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(catalog);

        RunHistorySnapshot run = entry.Run;
        CommanderDefinition commander = catalog.GetCommander(run.CommanderId);
        int featCount = run.Score.Feats.Count;
        string featsTag = featCount switch
        {
            0 => "NO FEATS",
            1 => "1 FEAT",
            _ => string.Create(CultureInfo.InvariantCulture, $"{featCount} FEATS")
        };

        return new LeaderboardRowModel(
            run.Settings.RunId,
            entry.OverallRank,
            run.Score.Grade,
            commander.UnitDefId,
            run.CommanderName,
            featsTag,
            new LeaderboardRowFiguresModel(
                RunScoreText.FormatScore(run.Score.TotalScore),
                BreachDepthText.Badge(run.Settings.BreachDepth),
                BattleModeText.Badge(run.Settings.Mode),
                run.Outcome.Victory,
                RunScoreText.OutcomeShort(run.Outcome.Victory),
                string.Create(CultureInfo.InvariantCulture, $"{run.Outcome.BattlesWon}W/{run.Outcome.ElitesDefeated}E")));
    }
}
