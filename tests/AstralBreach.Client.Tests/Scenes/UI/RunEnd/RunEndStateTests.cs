using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.RunEnd;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.RunEnd;

public sealed class RunEndStateTests
{
    private readonly RunEndSamples _runs = new();

    [Fact]
    public void BeforeASummaryThereIsNothingToShow()
    {
        var state = new RunEndState();

        Assert.False(state.Summarised);
        Assert.Throws<InvalidOperationException>(() => state.Shown);
        Assert.Throws<InvalidOperationException>(() => state.Catalog);
        Assert.Same(HeroCosmeticsSnapshot.Empty, state.Cosmetics);
    }

    [Fact]
    public void TheLatestSummaryIsShownWithItsCatalogAndCosmeticsUntilTheCommanderIsDressed()
    {
        IContentCatalog catalog = _runs.Content.Catalog;
        RunSnapshot won = _runs.Ended(RunPhase.Victory, 3);
        RunSnapshot lost = _runs.Ended(RunPhase.Defeat, 2);
        RunEndModel summary = RunEndMapper.Map(won, fatalSummary: null, fatalLog: [], _runs.Standing(won, rank: 1));
        HeroCosmeticsSnapshot given = HeroCosmeticsSnapshot.Empty with { };
        HeroCosmeticsSnapshot dressed = HeroCosmeticsSnapshot.Empty with { };
        var state = new RunEndState();

        state.Summarise(RunEndMapper.Map(lost, fatalSummary: null, fatalLog: [], _runs.Standing(lost)), catalog, HeroCosmeticsSnapshot.Empty, []);
        state.Summarise(summary, catalog, given, []);
        Assert.True(state.Summarised);
        Assert.Same(summary, state.Shown);
        Assert.Same(catalog, state.Catalog);
        Assert.Same(given, state.Cosmetics);
        Assert.Equal("bg_title_citadel", state.Shown.BackdropKey);

        state.Dress(dressed);
        Assert.Same(dressed, state.Cosmetics);
        Assert.Same(summary, state.Shown);
    }
}
