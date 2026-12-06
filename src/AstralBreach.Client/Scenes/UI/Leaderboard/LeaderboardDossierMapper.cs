using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Rules;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Maps a finished expedition snapshot to its full inspector dossier.</summary>
internal static class LeaderboardDossierMapper
{
    public static LeaderboardDossierModel Map(LeaderboardEntrySnapshot entry, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return Map(entry.Run, entry.OverallRank, catalog);
    }

    public static LeaderboardDossierModel Map(RunHistorySnapshot run, int? overallRank, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(catalog);

        CommanderDefinition commander = catalog.GetCommander(run.CommanderId);
        IReadOnlyList<CardDefinition> cards = [.. run.Telemetry.Build.DeckCardIds.Select(catalog.GetCard)];
        IReadOnlyList<LeaderboardDeckGroupModel> deckGroups = GroupDeck(cards);

        return new LeaderboardDossierModel(
            Header(run, overallRank, commander),
            Meta(run),
            Telemetry(run),
            DeckMixSummary(cards),
            [.. run.Score.Lines.Select(MapScoreLine)],
            [.. run.Score.Feats.Select(MapFeat)],
            new LeaderboardDossierBuildModel(
                run.CommanderId,
                run.Settings.Mode,
                run.Settings.BreachDepth,
                [.. run.Telemetry.Build.RelicIds.Select(id => RunTelemetryMapper.Relic(catalog.GetRelic(id)))],
                deckGroups));
    }

    private static LeaderboardDossierHeaderModel Header(
        RunHistorySnapshot run,
        int? overallRank,
        CommanderDefinition commander) => new(
        run.Settings.RunId,
        overallRank ?? 0,
        run.Score.Grade,
        RunScoreText.FormatScore(run.Score.TotalScore),
        run.CommanderName,
        commander.UnitDefId,
        commander.FactionTag);

    private static LeaderboardDossierMetaModel Meta(RunHistorySnapshot run)
    {
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(run.Settings.BreachDepth);
        return new LeaderboardDossierMetaModel(
            run.Outcome.Victory,
            run.Outcome.Victory ? "VICTORY" : "DEFEAT",
            BattleModeText.NameCaps(run.Settings.Mode),
            BreachDepthText.Named(depth),
            RunScoreText.FormatMultiplier(run.Score.DepthMultiplierPercent),
            run.CompletedAtUtc.UtcDateTime.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture),
            run.Settings.Seed);
    }

    private static LeaderboardDossierTelemetryModel Telemetry(RunHistorySnapshot run)
    {
        RunPerformanceSnapshot perf = run.Telemetry.Performance;
        int hullPercent = RunScoreEvaluator.HullIntegrityPercent(perf);
        return new LeaderboardDossierTelemetryModel(
            string.Create(CultureInfo.InvariantCulture, $"ACT {run.Outcome.ActReached}/{RuleFigures.Current.Run.LastAct}"),
            run.Outcome.FloorsCleared.ToString(CultureInfo.InvariantCulture),
            run.Outcome.BattlesWon.ToString(CultureInfo.InvariantCulture),
            run.Outcome.ElitesDefeated.ToString(CultureInfo.InvariantCulture),
            string.Create(CultureInfo.InvariantCulture, $"{perf.RemainingHp}/{perf.MaxHp} ({hullPercent}%)"),
            SalvageAmountText.For(perf.FinalSalvage),
            string.Create(CultureInfo.InvariantCulture, $"{perf.DeckSize} ({perf.UpgradedCards}U · {perf.EnchantedCards}E) / {perf.EquippedGearCount} GEAR"));
    }

    private static LeaderboardScoreLineModel MapScoreLine(RunScoreLineSnapshot line) => new(
        RunScoreText.LineLabel(line.Kind),
        RunScoreText.LineDetail(line),
        string.Create(CultureInfo.InvariantCulture, $"+{RunScoreText.FormatScore(line.Points)}"));

    private static LeaderboardFeatModel MapFeat(RunScoreFeatSnapshot feat) => new(
        RunScoreText.FeatName(feat.Kind),
        string.Create(CultureInfo.InvariantCulture, $"+{RunScoreText.FormatScore(feat.Points)}"),
        RunScoreText.FeatDescription(feat.Kind));

    private static IReadOnlyList<LeaderboardDeckGroupModel> GroupDeck(IReadOnlyList<CardDefinition> cards) =>
    [
        .. cards
            .GroupBy(static card => card.Id)
            .Select(group =>
            {
                CardDefinition sample = group.First();
                return new LeaderboardDeckGroupModel(
                    sample.Name,
                    group.Count(),
                    sample.Play.CardType,
                    sample.Rarity,
                    TypeBadge(sample.Play.CardType));
            })
            .OrderBy(entry => TypeOrder(entry.Type))
            .ThenByDescending(static entry => entry.Count)
            .ThenBy(static entry => entry.Name, StringComparer.Ordinal)
    ];

    private static string DeckMixSummary(IReadOnlyList<CardDefinition> cards)
    {
        CardType[] order = [CardType.Unit, CardType.Order, CardType.Augment, CardType.Banner];
        List<string> parts = [];
        foreach (CardType type in order)
        {
            int count = cards.Count(card => card.Play.CardType == type);
            if (count > 0)
            {
                parts.Add(string.Create(CultureInfo.InvariantCulture, $"{count} {TypeBadge(type)}{(count == 1 ? string.Empty : "S")}"));
            }
        }

        return parts.Count == 0 ? "0 CARDS" : string.Join(" · ", parts);
    }

    private static string TypeBadge(CardType type) => type switch
    {
        CardType.Unit => "UNIT",
        CardType.Order => "ORDER",
        CardType.Augment => "AUGMENT",
        CardType.Banner => "BANNER",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Not a card type.")
    };

    private static int TypeOrder(CardType type) => type switch
    {
        CardType.Unit => 0,
        CardType.Order => 1,
        CardType.Augment => 2,
        CardType.Banner => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Not a card type.")
    };
}
