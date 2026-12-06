using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Leaderboard;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Leaderboard;

public sealed class LeaderboardFilterEngineTests
{
    [Fact]
    public void FiltersByCommanderModeOutcomeAndDepthCombined()
    {
        IReadOnlyList<LeaderboardEntrySnapshot> entries = SampleEntries();
        var filter = new LeaderboardFilter(
            Commander: new CommanderDefId("selene"),
            Mode: BattleModeKind.TacticalClash,
            Outcome: LeaderboardOutcomeFilter.Victories,
            BreachDepth: 3,
            LeaderboardSortKind.Score);

        IReadOnlyList<LeaderboardEntrySnapshot> result = LeaderboardFilterEngine.FilterAndSort(entries, filter);

        LeaderboardEntrySnapshot match = Assert.Single(result);
        Assert.Equal("selene", match.Run.CommanderId.Value);
    }

    [Theory]
    [InlineData("Score", "vaelis-d5")]
    [InlineData("Depth", "vaelis-d5")]
    [InlineData("Elites", "selene-d3")]
    [InlineData("HullPercent", "vaelis-d5")]
    [InlineData("Recent", "vexia-d1")]
    public void SortsEntriesByRequestedSortKind(string sortName, string expectedFirstRunId)
    {
        LeaderboardSortKind sort = Enum.Parse<LeaderboardSortKind>(sortName);
        IReadOnlyList<LeaderboardEntrySnapshot> result =
            LeaderboardFilterEngine.FilterAndSort(SampleEntries(), LeaderboardFilter.Default with { Sort = sort });

        Assert.Equal(expectedFirstRunId, result[0].Run.Settings.RunId.Value);
    }

    [Fact]
    public void RejectsOutOfRangeEnums()
    {
        IReadOnlyList<LeaderboardEntrySnapshot> entries = SampleEntries();
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            LeaderboardFilterEngine.FilterAndSort(entries, LeaderboardFilter.Default with { Outcome = (LeaderboardOutcomeFilter)99 }));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            LeaderboardFilterEngine.FilterAndSort(entries, LeaderboardFilter.Default with { Sort = (LeaderboardSortKind)99 }));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            LeaderboardFilterEngine.SortCommanders([], (LeaderboardCommanderSortKind)99));
    }

    [Fact]
    public void SortsCommandersByEachSortKind()
    {
        CommanderStandingSnapshot lowRateHighScore = new(new("vaelis"), "Vaelis", Runs: 10, Victories: 2, HighestDepthCleared: 2, new(4500, RunGrade.S), new(50, 10));
        CommanderStandingSnapshot highRateLowScore = new(new("selene"), "Selene", Runs: 2, Victories: 2, HighestDepthCleared: 4, new(2800, RunGrade.A), new(20, 4));

        Assert.Equal("vaelis", LeaderboardFilterEngine.SortCommanders([highRateLowScore, lowRateHighScore], LeaderboardCommanderSortKind.BestScore)[0].CommanderId.Value);
        Assert.Equal("selene", LeaderboardFilterEngine.SortCommanders([lowRateHighScore, highRateLowScore], LeaderboardCommanderSortKind.WinRate)[0].CommanderId.Value);
        Assert.Equal("selene", LeaderboardFilterEngine.SortCommanders([lowRateHighScore, highRateLowScore], LeaderboardCommanderSortKind.BestDepth)[0].CommanderId.Value);
        Assert.Equal("vaelis", LeaderboardFilterEngine.SortCommanders([highRateLowScore, lowRateHighScore], LeaderboardCommanderSortKind.Runs)[0].CommanderId.Value);
    }

    internal static IReadOnlyList<LeaderboardEntrySnapshot> SampleEntries()
    {
        var t0 = new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);
        return
        [
            new(1, Reevaluated(BaseRun("vaelis-d5", "vaelis", BattleModeKind.RealtimeBlitz, 5, true, t0.AddHours(1)), elites: 3, hpDelta: 0, salvage: 280, upgrades: 4)),
            new(2, Reevaluated(BaseRun("selene-d3", "selene", BattleModeKind.TacticalClash, 3, true, t0.AddHours(2)), elites: 5, hpDelta: 15, salvage: 140, upgrades: 2)),
            new(3, Reevaluated(BaseRun("vexia-d1", "vexia", BattleModeKind.TacticalClash, 1, false, t0.AddHours(3)), elites: 1, hpDelta: 0, salvage: 50, upgrades: 1))
        ];
    }

    private static RunHistorySnapshot BaseRun(
        string runId,
        string commanderKey,
        BattleModeKind mode,
        int depth,
        bool victory,
        DateTimeOffset completedAt)
    {
        CommanderDefinition cmd = ShippedContent.Catalog.GetCommander(new CommanderDefId(commanderKey));
        int maxHp = ShippedContent.Catalog.GetUnit(cmd.UnitDefId).BaseStats.MaxHp;
        var settings = new RunSettingsSnapshot(new RunId(runId), 100UL, mode, depth);
        var outcome = new RunOutcomeSnapshot(victory, victory ? 3 : 2, victory ? 14 : 6, 1, victory ? 20 : 10);
        var telemetry = new RunTelemetrySnapshot(
            new RunPerformanceSnapshot(victory ? maxHp : 0, maxHp, 0, cmd.StartingKit.DeckCardIds.Count, 0, 0, 2),
            new RunBuildSnapshot([cmd.StartingKit.RelicId], cmd.StartingKit.DeckCardIds));
        return new RunHistorySnapshot(settings, cmd.Id, cmd.Name, outcome, telemetry, RunScoreEvaluator.Evaluate(settings, cmd.Id, outcome, telemetry), completedAt);
    }

    private static RunHistorySnapshot Reevaluated(RunHistorySnapshot run, int elites, int hpDelta, int salvage, int upgrades)
    {
        RunOutcomeSnapshot outcome = run.Outcome with { ElitesDefeated = elites };
        RunTelemetrySnapshot telemetry = run.Telemetry with
        {
            Performance = run.Telemetry.Performance with
            {
                RemainingHp = run.Outcome.Victory ? run.Telemetry.Performance.MaxHp - hpDelta : 0,
                FinalSalvage = salvage,
                UpgradedCards = upgrades,
                EnchantedCards = run.Outcome.Victory ? 1 : 0
            }
        };
        return run with { Outcome = outcome, Telemetry = telemetry, Score = RunScoreEvaluator.Evaluate(run.Settings, run.CommanderId, outcome, telemetry) };
    }
}
