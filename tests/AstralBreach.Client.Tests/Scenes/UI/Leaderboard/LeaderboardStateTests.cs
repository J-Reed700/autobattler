using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Leaderboard;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Leaderboard;

public sealed class LeaderboardStateTests
{
    [Fact]
    public void OpenSelectsHighlightedRunOrFirstEntryAndResetsFilters()
    {
        MetaSnapshot meta = SampleMeta();
        var state = new LeaderboardState();

        state.Open(meta, ShippedContent.Catalog, new RunId("selene-d3"));

        Assert.Equal(LeaderboardTab.Rankings, state.Tab);
        Assert.Equal(new RunId("selene-d3"), state.SelectedRunId);
        Assert.False(state.Filter.HasActiveFilters);
    }

    [Fact]
    public void FilterByCommanderSwitchesToRankingsAndSelectsMatchingRun()
    {
        var state = new LeaderboardState();
        state.Open(SampleMeta(), ShippedContent.Catalog, null);
        state.SelectTab(LeaderboardTab.Commanders);

        state.FilterByCommander(new CommanderDefId("vexia"));

        Assert.Equal(LeaderboardTab.Rankings, state.Tab);
        Assert.Equal(new CommanderDefId("vexia"), state.Filter.Commander);
        Assert.Equal(new RunId("vexia-d1"), state.SelectedRunId);
    }

    [Fact]
    public void InspectRunClearsConflictingFiltersSoRunIsGuaranteedVisible()
    {
        var state = new LeaderboardState();
        state.Open(SampleMeta(), ShippedContent.Catalog, null);
        state.FilterByCommander(new CommanderDefId("vexia"));
        state.SelectTab(LeaderboardTab.Records);

        state.InspectRun(new RunId("selene-d3"));

        Assert.Equal(LeaderboardTab.Rankings, state.Tab);
        Assert.False(state.Filter.HasActiveFilters);
        Assert.Equal(new RunId("selene-d3"), state.SelectedRunId);
    }

    internal static MetaSnapshot SampleMeta()
    {
        IReadOnlyList<LeaderboardEntrySnapshot> ranked = LeaderboardFilterEngineTests.SampleEntries();
        IReadOnlyList<RunHistorySnapshot> recent = [.. ranked.Select(static e => e.Run).OrderByDescending(static r => r.CompletedAtUtc)];
        IReadOnlyList<CommanderStandingSnapshot> standings =
        [
            new(new("vaelis"), "Vaelis, The Aegis-Conduit", 1, 1, 5, new(ranked[0].Run.Score.TotalScore, ranked[0].Run.Score.Grade), new(15, 3)),
            new(new("selene"), "Selene, The Eclipse Weaver", 1, 1, 3, new(ranked[1].Run.Score.TotalScore, ranked[1].Run.Score.Grade), new(14, 5)),
            new(new("vexia"), "Vexia, The Chrono-Weaver", 1, 0, null, new(ranked[2].Run.Score.TotalScore, ranked[2].Run.Score.Grade), new(6, 1))
        ];
        return new MetaSnapshot(
            new RunRecordsSnapshot(
                3,
                2,
                5,
                new Dictionary<CommanderDefId, int> { [new("vaelis")] = 5, [new("selene")] = 3 },
                ranked[0].Run.Score.TotalScore,
                ranked[0].Run.Score.Grade,
                new WinStreakSnapshot(1, 2)),
            recent,
            ranked,
            standings,
            new MetaLimitsSnapshot(20, 50, 3),
            HeroCosmeticsSnapshot.Empty);
    }
}
