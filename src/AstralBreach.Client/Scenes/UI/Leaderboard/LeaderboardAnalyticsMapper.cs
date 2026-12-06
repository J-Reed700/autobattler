using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Title;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Computes career KPIs, commander cards, personal records, conquest matrix, grade histogram, and mode splits.</summary>
internal static class LeaderboardAnalyticsMapper
{
    public static LeaderboardHeaderModel Header(MetaSnapshot meta)
    {
        ArgumentNullException.ThrowIfNull(meta);
        RunRecordsSnapshot records = meta.Records;
        int winPercent = WholePercent(records.TotalVictories, records.TotalRuns);
        return new LeaderboardHeaderModel(
            records.TotalRuns > 0 ? RunScoreText.FormatScore(records.BestScore) : "0",
            records.BestGrade,
            string.Create(CultureInfo.InvariantCulture, $"{winPercent}% ({records.TotalVictories}/{records.TotalRuns})"),
            records.HighestBreachDepthCleared is int bestDepth ? BreachDepthText.Badge(bestDepth) : "NONE",
            string.Create(CultureInfo.InvariantCulture, $"{records.Streaks.Current} / {records.Streaks.Best} BEST"),
            records.TotalRuns.ToString(CultureInfo.InvariantCulture));
    }

    public static IReadOnlyList<LeaderboardCommanderCardModel> Commanders(
        IReadOnlyList<CommanderStandingSnapshot> standings,
        IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(standings);
        ArgumentNullException.ThrowIfNull(catalog);
        return [.. standings.Select(s => CommanderCard(s, catalog.GetCommander(s.CommanderId)))];
    }

    public static IReadOnlyList<LeaderboardRecordPlaqueModel> RecordPlaques(MetaSnapshot meta)
    {
        ArgumentNullException.ThrowIfNull(meta);
        List<RunHistorySnapshot> runs = DistinctRuns(meta);
        List<RunHistorySnapshot> wins = [.. runs.Where(static r => r.Outcome.Victory)];

        return
        [
            ScorePlaque(runs),
            DepthPlaque(wins),
            StreakPlaque(meta.Records.Streaks),
            ElitesPlaque(runs),
            CleanHullPlaque(wins),
            LeanDeckPlaque(wins),
            RelicsPlaque(runs),
            SalvagePlaque(runs)
        ];
    }

    public static IReadOnlyList<LeaderboardMatrixRowModel> ConquestMatrix(MetaSnapshot meta, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(meta);
        ArgumentNullException.ThrowIfNull(catalog);
        List<RunHistorySnapshot> wins = [.. DistinctRuns(meta).Where(static r => r.Outcome.Victory)];
        List<LeaderboardMatrixRowModel> rows = [];

        foreach (CommanderDefinition commander in CommanderRoster.Order(catalog))
        {
            meta.Records.HighestDepthByCommander.TryGetValue(commander.Id, out int highestCleared);
            bool hasAnyWin = meta.Records.HighestDepthByCommander.ContainsKey(commander.Id);
            bool[] cleared = new bool[BreachDepthModifiers.MaxBreachDepth - BreachDepthModifiers.MinBreachDepth + 1];
            for (int depth = BreachDepthModifiers.MinBreachDepth; depth <= BreachDepthModifiers.MaxBreachDepth; depth++)
            {
                cleared[depth] = (hasAnyWin && depth == highestCleared)
                    || wins.Any(w => w.CommanderId == commander.Id && w.Settings.BreachDepth == depth);
            }

            rows.Add(new LeaderboardMatrixRowModel(commander.Id, commander.Name, commander.FactionTag, cleared, cleared.Count(static c => c)));
        }

        return rows;
    }

    public static IReadOnlyList<LeaderboardGradeBarModel> GradeDistribution(IReadOnlyList<LeaderboardEntrySnapshot> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        int total = entries.Count;
        int maxCount = total == 0 ? 0 : RunGrades.AllDescending.Max(g => entries.Count(e => e.Run.Score.Grade == g));

        List<LeaderboardGradeBarModel> bars = [];
        foreach (RunGrade grade in RunGrades.AllDescending)
        {
            int count = entries.Count(e => e.Run.Score.Grade == grade);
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

    public static IReadOnlyList<LeaderboardModeSplitModel> ModeSplits(IReadOnlyList<LeaderboardEntrySnapshot> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        return
        [
            ModeSplit(BattleModeKind.TacticalClash, entries),
            ModeSplit(BattleModeKind.RealtimeBlitz, entries)
        ];
    }

    private static LeaderboardCommanderCardModel CommanderCard(CommanderStandingSnapshot s, CommanderDefinition commander)
    {
        float ratio = s.Runs > 0 ? (float)s.Victories / s.Runs : 0.0f;
        int winPct = WholePercent(s.Victories, s.Runs);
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
                s.Runs > 0 ? RunScoreText.FormatScore(s.Best.Score) : "—",
                s.HighestDepthCleared is int bestDepth ? BreachDepthText.Badge(bestDepth) : "NONE",
                string.Create(CultureInfo.InvariantCulture, $"{s.Runs} RUNS · {s.Combat.TotalBattlesWon}W · {s.Combat.TotalElitesDefeated} ELITES")));
    }

    private static LeaderboardModeSplitModel ModeSplit(BattleModeKind mode, IReadOnlyList<LeaderboardEntrySnapshot> entries)
    {
        List<RunHistorySnapshot> matching = [.. entries.Select(static e => e.Run).Where(r => r.Settings.Mode == mode)];
        int wins = matching.Count(static r => r.Outcome.Victory);
        int bestScore = matching.Count > 0 ? matching.Max(static r => r.Score.TotalScore) : 0;
        RunHistorySnapshot? deepestWin = matching.Where(static r => r.Outcome.Victory).MaxBy(static r => r.Settings.BreachDepth);

        return new LeaderboardModeSplitModel(
            mode,
            BattleModeText.NameCaps(mode),
            matching.Count,
            wins,
            string.Create(CultureInfo.InvariantCulture, $"{WholePercent(wins, matching.Count)}% ({wins}/{matching.Count})"),
            matching.Count > 0 ? RunScoreText.FormatScore(bestScore) : "—",
            deepestWin is not null ? BreachDepthText.Badge(deepestWin.Settings.BreachDepth) : "NONE");
    }

    private static List<RunHistorySnapshot> DistinctRuns(MetaSnapshot meta)
    {
        Dictionary<RunId, RunHistorySnapshot> byId = [];
        foreach (LeaderboardEntrySnapshot entry in meta.Leaderboard)
        {
            byId[entry.Run.Settings.RunId] = entry.Run;
        }

        foreach (RunHistorySnapshot recent in meta.RecentRuns)
        {
            byId.TryAdd(recent.Settings.RunId, recent);
        }

        return [.. byId.Values];
    }

    private static LeaderboardRecordPlaqueModel ScorePlaque(List<RunHistorySnapshot> runs)
    {
        RunHistorySnapshot? best = runs.OrderByDescending(static r => r.Score.TotalScore).ThenBy(static r => r.Settings.RunId.Value, StringComparer.Ordinal).FirstOrDefault();
        return best is null
            ? Unclaimed("HIGHEST SCORE")
            : Claimed("HIGHEST SCORE", RunScoreText.FormatScore(best.Score.TotalScore), best);
    }

    private static LeaderboardRecordPlaqueModel DepthPlaque(List<RunHistorySnapshot> wins)
    {
        RunHistorySnapshot? best = wins.OrderByDescending(static r => r.Settings.BreachDepth).ThenByDescending(static r => r.Score.TotalScore).FirstOrDefault();
        return best is null
            ? Unclaimed("DEEPEST VICTORY")
            : Claimed("DEEPEST VICTORY", BreachDepthText.Badge(best.Settings.BreachDepth), best);
    }

    private static LeaderboardRecordPlaqueModel StreakPlaque(WinStreakSnapshot streaks) =>
        streaks.Best > 0
            ? new LeaderboardRecordPlaqueModel(
                "BEST WIN STREAK",
                string.Create(CultureInfo.InvariantCulture, $"{streaks.Best} WINS"),
                string.Create(CultureInfo.InvariantCulture, $"CURRENT STREAK: {streaks.Current}"),
                HolderRunId: null,
                IsClaimed: true)
            : Unclaimed("BEST WIN STREAK");

    private static LeaderboardRecordPlaqueModel ElitesPlaque(List<RunHistorySnapshot> runs)
    {
        RunHistorySnapshot? best = runs.OrderByDescending(static r => r.Outcome.ElitesDefeated).ThenByDescending(static r => r.Score.TotalScore).FirstOrDefault();
        return best is null || best.Outcome.ElitesDefeated == 0
            ? Unclaimed("MOST ELITES SLAIN")
            : Claimed("MOST ELITES SLAIN", string.Create(CultureInfo.InvariantCulture, $"{best.Outcome.ElitesDefeated} ELITES"), best);
    }

    private static LeaderboardRecordPlaqueModel CleanHullPlaque(List<RunHistorySnapshot> wins)
    {
        RunHistorySnapshot? best = wins
            .OrderByDescending(static r => RunScoreEvaluator.HullIntegrityPercent(r.Telemetry.Performance))
            .ThenByDescending(static r => r.Score.TotalScore)
            .FirstOrDefault();
        return best is null
            ? Unclaimed("CLEANEST VICTORY")
            : Claimed("CLEANEST VICTORY", string.Create(CultureInfo.InvariantCulture, $"{RunScoreEvaluator.HullIntegrityPercent(best.Telemetry.Performance)}% HULL"), best);
    }

    private static LeaderboardRecordPlaqueModel LeanDeckPlaque(List<RunHistorySnapshot> wins)
    {
        RunHistorySnapshot? best = wins.OrderBy(static r => r.Telemetry.Performance.DeckSize).ThenByDescending(static r => r.Score.TotalScore).FirstOrDefault();
        return best is null
            ? Unclaimed("LEANEST VICTORY")
            : Claimed("LEANEST VICTORY", string.Create(CultureInfo.InvariantCulture, $"{best.Telemetry.Performance.DeckSize} CARDS"), best);
    }

    private static LeaderboardRecordPlaqueModel RelicsPlaque(List<RunHistorySnapshot> runs)
    {
        RunHistorySnapshot? best = runs.OrderByDescending(static r => r.Telemetry.Build.RelicIds.Count).ThenByDescending(static r => r.Score.TotalScore).FirstOrDefault();
        return best is null || best.Telemetry.Build.RelicIds.Count == 0
            ? Unclaimed("BIGGEST RELIC HOARD")
            : Claimed("BIGGEST RELIC HOARD", string.Create(CultureInfo.InvariantCulture, $"{best.Telemetry.Build.RelicIds.Count} RELICS"), best);
    }

    private static LeaderboardRecordPlaqueModel SalvagePlaque(List<RunHistorySnapshot> runs)
    {
        RunHistorySnapshot? best = runs.OrderByDescending(static r => r.Telemetry.Performance.FinalSalvage).ThenByDescending(static r => r.Score.TotalScore).FirstOrDefault();
        return best is null || best.Telemetry.Performance.FinalSalvage == 0
            ? Unclaimed("HIGHEST SALVAGE")
            : Claimed("HIGHEST SALVAGE", SalvageAmountText.For(best.Telemetry.Performance.FinalSalvage), best);
    }

    private static LeaderboardRecordPlaqueModel Claimed(string title, string value, RunHistorySnapshot holder) => new(
        title,
        value,
        string.Create(CultureInfo.InvariantCulture, $"{holder.CommanderName} · {BreachDepthText.Badge(holder.Settings.BreachDepth)}"),
        holder.Settings.RunId,
        IsClaimed: true);

    private static LeaderboardRecordPlaqueModel Unclaimed(string title) =>
        new(title, "UNCLAIMED", "Complete an expedition to claim", HolderRunId: null, IsClaimed: false);

    private static int WholePercent(int part, int whole) =>
        whole > 0 ? (int)Math.Round(part * 100.0 / whole) : 0;
}
