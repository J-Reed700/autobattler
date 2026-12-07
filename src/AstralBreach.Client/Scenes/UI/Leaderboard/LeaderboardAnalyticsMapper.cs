using System.Collections.Immutable;
using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Formats Domain career KPIs, commander cards, lifetime milestones, conquest matrix, grade histogram, and mode splits.</summary>
internal static class LeaderboardAnalyticsMapper
{
    public static LeaderboardHeaderModel Header(MetaSnapshot meta)
    {
        ArgumentNullException.ThrowIfNull(meta);
        RunRecordsSnapshot records = meta.Records;
        int winPercent = WholePercent(records.TotalVictories, records.TotalRuns);
        return new LeaderboardHeaderModel(
            records.BestScore is int bestScore ? RunScoreText.FormatScore(bestScore) : "0",
            records.BestGrade,
            string.Create(CultureInfo.InvariantCulture, $"{winPercent}% ({records.TotalVictories}/{records.TotalRuns})"),
            records.HighestBreachDepthCleared is int bestDepth ? BreachDepthText.Badge(bestDepth) : "NONE",
            string.Create(CultureInfo.InvariantCulture, $"{records.Streaks.Current} / {records.Streaks.Best} BEST"),
            records.TotalRuns.ToString(CultureInfo.InvariantCulture));
    }

    public static IReadOnlyList<LeaderboardCommanderCardModel> Commanders(
        IReadOnlyList<CommanderStandingSnapshot> standings,
        IContentCatalog catalog) =>
        Commanders(standings, catalog, HeroCosmeticsSnapshot.Empty);

    public static IReadOnlyList<LeaderboardCommanderCardModel> Commanders(
        IReadOnlyList<CommanderStandingSnapshot> standings,
        IContentCatalog catalog,
        HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(standings);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(cosmetics);
        return [.. standings.Select(s => CommanderCard(s, catalog.GetCommander(s.CommanderId), catalog, cosmetics))];
    }

    public static IReadOnlyList<LeaderboardRecordPlaqueModel> RecordPlaques(MetaSnapshot meta)
    {
        ArgumentNullException.ThrowIfNull(meta);
        CareerRecordsSnapshot records = meta.Analytics.CareerRecords;
        return
        [
            MilestonePlaque("HIGHEST SCORE", records.HighestScore, static m => RunScoreText.FormatScore(m.Value)),
            MilestonePlaque("DEEPEST VICTORY", records.DeepestVictory, static m => BreachDepthText.Badge(m.Value)),
            StreakPlaque(meta.Records.Streaks),
            MilestonePlaque("MOST ELITES SLAIN", records.MostElites, static m => string.Create(CultureInfo.InvariantCulture, $"{m.Value} ELITES")),
            MilestonePlaque("CLEANEST VICTORY", records.CleanestVictory, static m => string.Create(CultureInfo.InvariantCulture, $"{m.Value}% HULL")),
            MilestonePlaque("LEANEST VICTORY", records.LeanestVictory, static m => string.Create(CultureInfo.InvariantCulture, $"{m.Value} CARDS")),
            MilestonePlaque("BIGGEST RELIC HOARD", records.BiggestRelicHoard, static m => string.Create(CultureInfo.InvariantCulture, $"{m.Value} RELICS")),
            MilestonePlaque("HIGHEST SALVAGE", records.HighestSalvage, static m => SalvageAmountText.For(m.Value))
        ];
    }

    public static IReadOnlyList<LeaderboardMatrixRowModel> ConquestMatrix(MetaSnapshot meta, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(meta);
        ArgumentNullException.ThrowIfNull(catalog);
        ImmutableArray<int> depths = BreachDepthModifiers.AllDepths;
        List<LeaderboardMatrixRowModel> rows = new(meta.CommanderStandings.Count);

        foreach (CommanderStandingSnapshot standing in meta.CommanderStandings)
        {
            CommanderDefinition commander = catalog.GetCommander(standing.CommanderId);
            bool[] cleared = new bool[depths.Length];
            for (int i = 0; i < depths.Length; i++)
            {
                cleared[i] = standing.Depths.ClearedDepths.Contains(depths[i]);
            }

            rows.Add(new LeaderboardMatrixRowModel(
                commander.Id,
                standing.CommanderName,
                commander.FactionTag,
                cleared,
                standing.Depths.ClearedDepths.Count));
        }

        return rows;
    }

    public static IReadOnlyList<LeaderboardGradeBarModel> GradeDistribution(IReadOnlyDictionary<RunGrade, int> counts)
    {
        ArgumentNullException.ThrowIfNull(counts);
        int total = counts.Values.Sum();
        int maxCount = total == 0 ? 0 : RunGrades.AllDescending.Max(grade => counts[grade]);

        List<LeaderboardGradeBarModel> bars = [];
        foreach (RunGrade grade in RunGrades.AllDescending)
        {
            int count = counts[grade];
            int pct = WholePercent(count, total);
            float fill = maxCount > 0 ? (float)count / maxCount : 0.0f;
            bars.Add(new LeaderboardGradeBarModel(
                grade,
                RunScoreText.GradeBadge(grade),
                count,
                string.Create(CultureInfo.InvariantCulture, $"{pct}%"),
                fill));
        }

        return bars;
    }

    public static IReadOnlyList<LeaderboardModeSplitModel> ModeSplits(IReadOnlyList<ModeStandingSnapshot> modes)
    {
        ArgumentNullException.ThrowIfNull(modes);
        return
        [
            .. modes.Select(static mode => new LeaderboardModeSplitModel(
                mode.Mode,
                BattleModeText.NameCaps(mode.Mode),
                mode.Runs,
                mode.Victories,
                string.Create(CultureInfo.InvariantCulture, $"{WholePercent(mode.Victories, mode.Runs)}% ({mode.Victories}/{mode.Runs})"),
                mode.BestScore is int best ? RunScoreText.FormatScore(best) : "—",
                mode.HighestDepthCleared is int depth ? BreachDepthText.Badge(depth) : "NONE"))
        ];
    }

    private static LeaderboardCommanderCardModel CommanderCard(
        CommanderStandingSnapshot s,
        CommanderDefinition commander,
        IContentCatalog catalog,
        HeroCosmeticsSnapshot cosmetics)
    {
        float ratio = s.Runs > 0 ? (float)s.Victories / s.Runs : 0.0f;
        int winPct = WholePercent(s.Victories, s.Runs);
        int wornCount = cosmetics.EquippedFor(s.CommanderId).Count;
        int slotCount = Enum.GetValues<CosmeticSlot>().Length;
        string trophyPip = wornCount > 0
            ? string.Create(CultureInfo.InvariantCulture, $"{wornCount}/{slotCount} WORN · {cosmetics.UnlockedIds.Count}/{catalog.Cosmetics.Count} TROPHIES")
            : string.Create(CultureInfo.InvariantCulture, $"{cosmetics.UnlockedIds.Count}/{catalog.Cosmetics.Count} TROPHIES");
        return new LeaderboardCommanderCardModel(
            s.CommanderId,
            commander.UnitDefId,
            commander.FactionTag,
            s.CommanderName,
            s.Best.Grade,
            new LeaderboardCommanderMetricsModel(
                s.Runs,
                ratio,
                string.Create(CultureInfo.InvariantCulture, $"{winPct}% ({s.Victories}/{s.Runs})"),
                s.Best.Score is int best ? RunScoreText.FormatScore(best) : "—",
                s.Depths.HighestCleared is int bestDepth ? BreachDepthText.Badge(bestDepth) : "NONE",
                string.Create(CultureInfo.InvariantCulture, $"{s.Runs} RUNS · {s.Combat.TotalBattlesWon}W · {s.Combat.TotalElitesDefeated} ELITES")),
            new LeaderboardCommanderCosmeticsModel(
                CommanderCosmeticLook.From(cosmetics, s.CommanderId, catalog),
                trophyPip));
    }

    private static LeaderboardRecordPlaqueModel MilestonePlaque(
        string title,
        MilestoneRecordSnapshot? milestone,
        Func<MilestoneRecordSnapshot, string> formatValue) =>
        milestone is null
            ? Unclaimed(title)
            : new LeaderboardRecordPlaqueModel(
                title,
                formatValue(milestone),
                string.Create(CultureInfo.InvariantCulture, $"{milestone.CommanderName} · {BreachDepthText.Badge(milestone.BreachDepth)}"),
                milestone.InspectableRunId,
                IsClaimed: true);

    private static LeaderboardRecordPlaqueModel StreakPlaque(WinStreakSnapshot streaks) =>
        streaks.Best > 0
            ? new LeaderboardRecordPlaqueModel(
                "BEST WIN STREAK",
                string.Create(CultureInfo.InvariantCulture, $"{streaks.Best} WINS"),
                string.Create(CultureInfo.InvariantCulture, $"CURRENT STREAK: {streaks.Current}"),
                HolderRunId: null,
                IsClaimed: true)
            : Unclaimed("BEST WIN STREAK");

    private static LeaderboardRecordPlaqueModel Unclaimed(string title) =>
        new(title, "UNCLAIMED", "Complete an expedition to claim", HolderRunId: null, IsClaimed: false);

    private static int WholePercent(int part, int whole) =>
        whole > 0 ? (int)Math.Round(part * 100.0 / whole) : 0;
}
