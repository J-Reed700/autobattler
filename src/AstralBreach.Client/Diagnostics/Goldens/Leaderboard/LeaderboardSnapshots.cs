using System.Collections.Frozen;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Leaderboard;

/// <summary>Deterministic empty and populated meta snapshots for the Leaderboard golden scene.</summary>
internal static class LeaderboardSnapshots
{
    private static readonly DateTimeOffset BaseTime = new(2026, 11, 20, 12, 0, 0, TimeSpan.Zero);

    public static MetaSnapshot Empty(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return MetaProgression.Unsaved(catalog).GetSnapshot();
    }

    public static MetaSnapshot Populated(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        List<RunHistorySnapshot> runs =
        [
            WithTuning(catalog, BaseRun(catalog, "vaelis", BattleModeKind.RealtimeBlitz, 5, 5005UL, BaseTime.AddHours(-1), victory: true), extraRelics: 5, hullLost: 0, salvage: 310, upgrades: 5, enchants: 2),
            WithTuning(catalog, BaseRun(catalog, "selene", BattleModeKind.TacticalClash, 3, 3003UL, BaseTime.AddHours(-4), victory: true), extraRelics: 3, hullLost: 12, salvage: 185, upgrades: 4, enchants: 1),
            WithTuning(catalog, BaseRun(catalog, "kaelen", BattleModeKind.RealtimeBlitz, 2, 2002UL, BaseTime.AddHours(-8), victory: true), extraRelics: 2, hullLost: 20, salvage: 120, upgrades: 2, enchants: 1),
            WithTuning(catalog, BaseRun(catalog, "vexia", BattleModeKind.TacticalClash, 1, 1001UL, BaseTime.AddHours(-12), victory: false), extraRelics: 1, hullLost: 0, salvage: 65, upgrades: 1, enchants: 0)
        ];

        List<LeaderboardEntrySnapshot> ranked =
        [
            .. runs.OrderByDescending(static r => r.Score.TotalScore)
                .Select(static (r, i) => new LeaderboardEntrySnapshot(i + 1, r))
        ];

        RunHistorySnapshot top = ranked[0].Run;
        Dictionary<CommanderDefId, int> bestDepths = new()
        {
            [new("vaelis")] = 5,
            [new("selene")] = 3,
            [new("kaelen")] = 2
        };

        return new MetaSnapshot(
            new RunRecordsSnapshot(4, 3, 5, bestDepths.ToFrozenDictionary(), top.Score.TotalScore, top.Score.Grade, new WinStreakSnapshot(3, 3)),
            RecentRuns: runs,
            Leaderboard: ranked,
            CommanderStandings: BuildStandings(catalog, runs),
            Limits: new MetaLimitsSnapshot(20, 50, 3),
            HeroCosmeticsSnapshot.Empty);
    }

    private static IReadOnlyList<CommanderStandingSnapshot> BuildStandings(IContentCatalog catalog, List<RunHistorySnapshot> runs)
    {
        List<CommanderStandingSnapshot> list = [];
        foreach (CommanderDefinition cmd in catalog.Commanders.Values.OrderBy(static c => c.RosterOrder))
        {
            List<RunHistorySnapshot> matching = [.. runs.Where(r => r.CommanderId == cmd.Id)];
            if (matching.Count == 0)
            {
                list.Add(new CommanderStandingSnapshot(cmd.Id, cmd.Name, 0, 0, null, new(0, null), new(0, 0)));
                continue;
            }

            RunHistorySnapshot best = matching.OrderByDescending(static r => r.Score.TotalScore).First();
            int? bestDepth = matching.Where(static r => r.Outcome.Victory).Select(static r => (int?)r.Settings.BreachDepth).Max();
            list.Add(new CommanderStandingSnapshot(
                cmd.Id,
                cmd.Name,
                matching.Count,
                matching.Count(static r => r.Outcome.Victory),
                bestDepth,
                new(best.Score.TotalScore, best.Score.Grade),
                new(matching.Sum(static r => r.Outcome.BattlesWon), matching.Sum(static r => r.Outcome.ElitesDefeated))));
        }

        return list;
    }

    private static RunHistorySnapshot BaseRun(
        IContentCatalog catalog,
        string commanderKey,
        BattleModeKind mode,
        int depth,
        ulong seed,
        DateTimeOffset completedAt,
        bool victory)
    {
        CommanderDefinition cmd = catalog.GetCommander(new CommanderDefId(commanderKey));
        int maxHp = catalog.GetUnit(cmd.UnitDefId).BaseStats.MaxHp;
        var settings = new RunSettingsSnapshot(new RunId($"golden-lb-{commanderKey}-{depth}"), seed, mode, depth);
        var outcome = victory
            ? new RunOutcomeSnapshot(true, 3, 12 + depth, 2 + (depth / 2), 18 + (depth / 2))
            : new RunOutcomeSnapshot(false, 2, 6, 1, 10);
        var telemetry = new RunTelemetrySnapshot(
            new RunPerformanceSnapshot(victory ? maxHp : 0, maxHp, 0, cmd.StartingKit.DeckCardIds.Count, 0, 0, 0),
            new RunBuildSnapshot([cmd.StartingKit.RelicId], cmd.StartingKit.DeckCardIds));
        RunScoreSnapshot score = RunScoreEvaluator.Evaluate(settings, cmd.Id, outcome, telemetry);
        return new RunHistorySnapshot(settings, cmd.Id, cmd.Name, outcome, telemetry, score, completedAt);
    }

    private static RunHistorySnapshot WithTuning(
        IContentCatalog catalog,
        RunHistorySnapshot run,
        int extraRelics,
        int hullLost,
        int salvage,
        int upgrades,
        int enchants)
    {
        CommanderDefinition cmd = catalog.GetCommander(run.CommanderId);
        List<RelicDefId> relics =
        [
            cmd.StartingKit.RelicId,
            .. catalog.Relics.Values.Where(r => r.Id != cmd.StartingKit.RelicId).OrderBy(static r => r.Id.Value, StringComparer.Ordinal).Take(extraRelics).Select(static r => r.Id)
        ];
        RunPerformanceSnapshot perf = run.Telemetry.Performance with
        {
            RemainingHp = run.Outcome.Victory ? run.Telemetry.Performance.MaxHp - hullLost : 0,
            FinalSalvage = salvage,
            UpgradedCards = upgrades,
            EnchantedCards = enchants,
            EquippedGearCount = upgrades
        };
        RunTelemetrySnapshot telemetry = new(perf, run.Telemetry.Build with { RelicIds = relics });
        RunScoreSnapshot score = RunScoreEvaluator.Evaluate(run.Settings, run.CommanderId, run.Outcome, telemetry);
        return run with { Telemetry = telemetry, Score = score };
    }
}
