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
        MetaSnapshot meta = LeaderboardFilterEngineTests.SampleMeta();
        RunId seleneRunId = LeaderboardFilterEngineTests.RunIdForCommander(meta, "selene");
        var state = new LeaderboardState();

        state.Open(meta, ShippedContent.Catalog, seleneRunId);

        Assert.Equal(LeaderboardTab.Rankings, state.Tab);
        Assert.Equal(seleneRunId, state.SelectedRunId);
        Assert.False(state.Filter.HasActiveFilters);
    }

    [Fact]
    public void FilterByCommanderSwitchesToRankingsAndSelectsMatchingRun()
    {
        MetaSnapshot meta = LeaderboardFilterEngineTests.SampleMeta();
        RunId vexiaRunId = LeaderboardFilterEngineTests.RunIdForCommander(meta, "vexia");
        var state = new LeaderboardState();
        state.Open(meta, ShippedContent.Catalog, null);
        state.SelectTab(LeaderboardTab.Commanders);

        state.FilterByCommander(new CommanderDefId("vexia"));

        Assert.Equal(LeaderboardTab.Rankings, state.Tab);
        Assert.Equal(new CommanderDefId("vexia"), state.Filter.Commander);
        Assert.Equal(vexiaRunId, state.SelectedRunId);
    }

    [Fact]
    public void InspectRunClearsConflictingFiltersSoRunIsGuaranteedVisible()
    {
        MetaSnapshot meta = LeaderboardFilterEngineTests.SampleMeta();
        RunId seleneRunId = LeaderboardFilterEngineTests.RunIdForCommander(meta, "selene");
        var state = new LeaderboardState();
        state.Open(meta, ShippedContent.Catalog, null);
        state.FilterByCommander(new CommanderDefId("vexia"));
        state.SelectTab(LeaderboardTab.Records);

        state.InspectRun(seleneRunId);

        Assert.Equal(LeaderboardTab.Rankings, state.Tab);
        Assert.False(state.Filter.HasActiveFilters);
        Assert.Equal(seleneRunId, state.SelectedRunId);
    }

    [Fact]
    public void ResolveSelectedRunThrowsWhenSelectedRunIsNotPresent()
    {
        var state = new LeaderboardState();
        state.Open(LeaderboardFilterEngineTests.SampleMeta(), ShippedContent.Catalog, null);
        state.SelectRun(new RunId("missing-run-id"));

        Assert.Throws<InvalidOperationException>(() => state.ResolveSelectedRun());
    }

    [Fact]
    public void RefreshPreservesSelectedRecentRunNotOnLeaderboard()
    {
        MetaSnapshot meta = LeaderboardFilterEngineTests.SampleMeta();
        RunHistorySnapshot recentOnly = meta.RecentRuns[0];
        MetaSnapshot split = meta with { Leaderboard = [] };
        var state = new LeaderboardState();
        state.Open(split, ShippedContent.Catalog, recentOnly.Settings.RunId);

        state.Refresh(split, ShippedContent.Catalog);

        Assert.Equal(recentOnly.Settings.RunId, state.SelectedRunId);
    }
}
