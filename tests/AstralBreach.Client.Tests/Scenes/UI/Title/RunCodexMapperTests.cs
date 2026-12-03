using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Title;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Title;

public sealed class RunCodexMapperTests
{
    [Fact]
    public void TheButtonTalliesTheRunsOnceThereAreAny()
    {
        Assert.Equal("RUN CODEX", RunCodexMapper.ButtonText(Records(runs: 0, victories: 0)));
        Assert.Equal("RUN CODEX (0W / 2)", RunCodexMapper.ButtonText(Records(runs: 2, victories: 0)));
        Assert.Equal("RUN CODEX (2W / 3)", RunCodexMapper.ButtonText(Records(runs: 3, victories: 2)));
    }

    [Fact]
    public void TheFiguresReadTheRecords()
    {
        RunCodexModel codex = RunCodexMapper.Map(Meta(Records(runs: 3, victories: 2, bestDepth: 3), []));

        Assert.Equal(new CodexKpisModel("3", "2", "67%", "DEPTH 3"), codex.Kpis);
    }

    [Fact]
    public void AnEmptyArchiveHasNoWinRateAndNoBestDepth()
    {
        RunCodexModel codex = RunCodexMapper.Map(Meta(Records(runs: 0, victories: 0), []));

        Assert.Equal(new CodexKpisModel("0", "0", "0%", "NONE"), codex.Kpis);
        Assert.Empty(codex.Runs);
    }

    [Fact]
    public void TheWinRateRoundsToTheNearestPercentAndAHalfToTheEvenOne()
    {
        (int Victories, int Runs, string WinRate)[] table =
        [
            (1, 3, "33%"),
            (2, 3, "67%"),
            (1, 8, "12%"),
            (3, 8, "38%"),
            (5, 5, "100%"),
        ];

        foreach ((int victories, int runs, string winRate) in table)
        {
            Assert.Equal(winRate, RunCodexMapper.Map(Meta(Records(runs, victories), [])).Kpis.WinRate);
        }
    }

    [Fact]
    public void TheHistoryHeadingSaysHowManyRunsTheArchiveKeeps()
    {
        Assert.Equal("RECENT EXPEDITIONS (UP TO 20)", RunCodexMapper.Map(Meta(Records(0, 0), [])).HistoryHeading);
        Assert.Equal("RECENT EXPEDITIONS (UP TO 5)", RunCodexMapper.Map(Meta(Records(0, 0), [], maxRecentRuns: 5)).HistoryHeading);
    }

    [Fact]
    public void EachRunIsARowOfItsOutcomeItsCommanderAndItsFigures()
    {
        RunHistorySnapshot won = Run(
            new RunSettingsSnapshot(new RunId("run-1"), 424242UL, BattleModeKind.TacticalClash, 2),
            "Vaelis, The Aegis-Conduit",
            new RunOutcomeSnapshot(Victory: true, ActReached: 3, BattlesWon: 9, ElitesDefeated: 2));
        RunHistorySnapshot lost = Run(
            new RunSettingsSnapshot(new RunId("run-2"), 7UL, BattleModeKind.RealtimeBlitz, 0),
            "Selene, The Eclipse Weaver",
            new RunOutcomeSnapshot(Victory: false, ActReached: 1, BattlesWon: 2, ElitesDefeated: 0));

        RunCodexModel codex = RunCodexMapper.Map(Meta(Records(2, 1), [won, lost]));

        Assert.Equal(
            [
                new CodexRunRowModel(
                    true,
                    "VICTORY",
                    "Vaelis, The Aegis-Conduit",
                    new CodexRunFiguresModel("DEPTH 2", "ACT 3/3", "CLASH", "9W (2E)", "SEED 424242")),
                new CodexRunRowModel(
                    false,
                    "DEFEAT",
                    "Selene, The Eclipse Weaver",
                    new CodexRunFiguresModel("DEPTH 0", "ACT 1/3", "BLITZ", "2W (0E)", "SEED 7")),
            ],
            codex.Runs);
    }

    private static RunRecordsSnapshot Records(int runs, int victories, int? bestDepth = null) =>
        new(runs, victories, bestDepth, new Dictionary<CommanderDefId, int>());

    private static MetaSnapshot Meta(RunRecordsSnapshot records, IReadOnlyList<RunHistorySnapshot> runs, int maxRecentRuns = 20) =>
        new(records, runs, maxRecentRuns, TotalActs: 3, HeroCosmeticsSnapshot.Empty);

    private static RunHistorySnapshot Run(RunSettingsSnapshot settings, string commanderName, RunOutcomeSnapshot outcome) =>
        new(settings, new CommanderDefId("vaelis"), commanderName, outcome, DateTimeOffset.UnixEpoch);
}
