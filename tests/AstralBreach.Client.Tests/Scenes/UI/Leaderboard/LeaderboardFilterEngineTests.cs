using AstralBreach.Application.Rules;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Leaderboard;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Leaderboard;

public sealed class LeaderboardFilterEngineTests
{
    private static readonly DateTimeOffset BaseTime = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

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
    [InlineData("Score", "vaelis")]
    [InlineData("Depth", "vaelis")]
    [InlineData("Elites", "selene")]
    [InlineData("HullPercent", "vaelis")]
    [InlineData("Recent", "vexia")]
    public void SortsEntriesByRequestedSortKind(string sortName, string expectedCommander)
    {
        LeaderboardSortKind sort = Enum.Parse<LeaderboardSortKind>(sortName);
        IReadOnlyList<LeaderboardEntrySnapshot> result =
            LeaderboardFilterEngine.FilterAndSort(SampleEntries(), LeaderboardFilter.Default with { Sort = sort });

        Assert.Equal(expectedCommander, result[0].Run.CommanderId.Value);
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
        CommanderStandingSnapshot lowRateHighScore = new(
            new("vaelis"), "Vaelis", Runs: 10, Victories: 2, new(2, [2]), new(4500, RunGrade.S), new(50, 10));
        CommanderStandingSnapshot highRateLowScore = new(
            new("selene"), "Selene", Runs: 2, Victories: 2, new(4, [4]), new(2800, RunGrade.A), new(20, 4));

        Assert.Equal("vaelis", LeaderboardFilterEngine.SortCommanders([highRateLowScore, lowRateHighScore], LeaderboardCommanderSortKind.BestScore)[0].CommanderId.Value);
        Assert.Equal("selene", LeaderboardFilterEngine.SortCommanders([lowRateHighScore, highRateLowScore], LeaderboardCommanderSortKind.WinRate)[0].CommanderId.Value);
        Assert.Equal("selene", LeaderboardFilterEngine.SortCommanders([lowRateHighScore, highRateLowScore], LeaderboardCommanderSortKind.BestDepth)[0].CommanderId.Value);
        Assert.Equal("vaelis", LeaderboardFilterEngine.SortCommanders([highRateLowScore, lowRateHighScore], LeaderboardCommanderSortKind.Runs)[0].CommanderId.Value);
    }

    [Theory]
    [InlineData("BestScore")]
    [InlineData("WinRate")]
    public void ACommanderYetToPlayRanksBelowOneWhoLostEveryRun(string sortName)
    {
        LeaderboardCommanderSortKind sort = Enum.Parse<LeaderboardCommanderSortKind>(sortName);
        // Aria sorts first by name, so only the sort itself can put her last.
        CommanderStandingSnapshot yetToPlay = Standing("Aria", runs: 0, victories: 0, highestCleared: null, bestScore: null);
        CommanderStandingSnapshot lostEveryRun = Standing("Brann", runs: 3, victories: 0, highestCleared: null, bestScore: 40);

        IReadOnlyList<CommanderStandingSnapshot> ordered = LeaderboardFilterEngine.SortCommanders([yetToPlay, lostEveryRun], sort);

        Assert.Equal(["Brann", "Aria"], ordered.Select(static standing => standing.CommanderName));
    }

    [Fact]
    public void ACommanderWhoClearedTheShallowestDepthRanksAboveOneWhoNeverWon()
    {
        // Aria sorts first by name and by score, so only her missing depth can put her last.
        CommanderStandingSnapshot neverWon = Standing("Aria", runs: 2, victories: 0, highestCleared: null, bestScore: 1500);
        CommanderStandingSnapshot shallowest = Standing("Brann", runs: 1, victories: 1, highestCleared: BreachDepthModifiers.MinBreachDepth, bestScore: 900);

        IReadOnlyList<CommanderStandingSnapshot> ordered =
            LeaderboardFilterEngine.SortCommanders([neverWon, shallowest], LeaderboardCommanderSortKind.BestDepth);

        Assert.Equal(["Brann", "Aria"], ordered.Select(static standing => standing.CommanderName));
    }

    [Fact]
    public void CommandersTiedOnTheSortRankByBestScoreThenByName()
    {
        CommanderStandingSnapshot cora = Standing("Cora", runs: 4, victories: 1, highestCleared: 1, bestScore: 1200);
        CommanderStandingSnapshot brann = Standing("Brann", runs: 4, victories: 0, highestCleared: null, bestScore: 1200);
        CommanderStandingSnapshot dax = Standing("Dax", runs: 4, victories: 2, highestCleared: 2, bestScore: 1800);

        IReadOnlyList<CommanderStandingSnapshot> ordered =
            LeaderboardFilterEngine.SortCommanders([cora, brann, dax], LeaderboardCommanderSortKind.Runs);

        Assert.Equal(["Dax", "Brann", "Cora"], ordered.Select(static standing => standing.CommanderName));
    }

    internal static IReadOnlyList<LeaderboardEntrySnapshot> SampleEntries() => SampleMeta().Leaderboard;

    internal static MetaSnapshot SampleMeta()
    {
        RecordedRunInput[] runs =
        [
            SampleRun(new("vaelis", BattleModeKind.RealtimeBlitz, 5, Victory: true, Elites: 3, HpDelta: 0, Salvage: 280), upgrades: 4, BaseTime.AddHours(1), 1UL),
            SampleRun(new("selene", BattleModeKind.TacticalClash, 3, Victory: true, Elites: 5, HpDelta: 15, Salvage: 140), upgrades: 2, BaseTime.AddHours(2), 2UL),
            SampleRun(new("vexia", BattleModeKind.TacticalClash, 1, Victory: false, Elites: 1, HpDelta: 0, Salvage: 50), upgrades: 1, BaseTime.AddHours(3), 3UL)
        ];
        return MetaProgression.UnsavedFromRuns(ShippedContent.Catalog, runs).GetSnapshot();
    }

    internal static RunId RunIdForCommander(MetaSnapshot meta, string commanderKey) =>
        meta.Leaderboard.Single(e => e.Run.CommanderId.Value == commanderKey).Run.Settings.RunId;

    internal static RecordedRunInput SampleRun(
        SampleRunSpec spec,
        int upgrades,
        DateTimeOffset completedAt,
        ulong seed)
    {
        CommanderDefinition cmd = ShippedContent.Catalog.GetCommander(new CommanderDefId(spec.CommanderKey));
        int maxHp = ShippedContent.Catalog.GetUnit(cmd.UnitDefId).BaseStats.MaxHp;
        var stamp = new Guid(0xE0000000, 0, 0x4000, 0x80, 0, 0, 0, 0, 0, 0, (byte)(seed & 0xFF));
        var outcome = new RunOutcomeSnapshot(
            spec.Victory,
            spec.Victory ? RuleFigures.Current.Run.LastAct : 2,
            spec.Victory ? 14 : 6,
            spec.Elites,
            spec.Victory ? 20 : 10);
        var perf = new RunPerformanceInput(
            spec.Victory ? maxHp - spec.HpDelta : 0,
            maxHp,
            spec.Salvage,
            cmd.StartingKit.DeckCardIds.Count,
            upgrades,
            EnchantedCards: spec.Victory ? 1 : 0,
            EquippedGearCount: 2);
        return new RecordedRunInput(
            seed,
            stamp,
            cmd.Id,
            spec.Mode,
            spec.Depth,
            new RecordedRunDetailsInput(
                outcome,
                perf,
                new RunBuildSnapshot([cmd.StartingKit.RelicId], cmd.StartingKit.DeckCardIds),
                completedAt));
    }

    private static CommanderStandingSnapshot Standing(string name, int runs, int victories, int? highestCleared, int? bestScore) => new(
        new CommanderDefId(name.ToLowerInvariant()),
        name,
        runs,
        victories,
        new CommanderDepthRecordSnapshot(highestCleared, highestCleared is int depth ? [depth] : []),
        new CommanderScoreBestSnapshot(bestScore, bestScore.HasValue ? RunGrade.B : null),
        new CommanderCombatTotalsSnapshot(TotalBattlesWon: 0, TotalElitesDefeated: 0));

    internal sealed record SampleRunSpec(
        string CommanderKey,
        BattleModeKind Mode,
        int Depth,
        bool Victory,
        int Elites,
        int HpDelta,
        int Salvage);
}
