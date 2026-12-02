using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.RunEnd;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.RunEnd;

public sealed class RunEndStateTests
{
    private readonly RunEndSamples _runs = new();

    [Fact]
    public void BeforeASummaryThereIsNothingToShowButTheBreachsBackdrop()
    {
        var state = new RunEndState();

        Assert.False(state.Summarised);
        Assert.Throws<InvalidOperationException>(() => state.Shown);
        Assert.Throws<InvalidOperationException>(() => state.Catalog);
        Assert.Same(HeroCosmeticsSnapshot.Empty, state.Cosmetics);
        Assert.Equal("bg_astral_breach", state.BackdropKey);
    }

    [Fact]
    public void TheLatestSummaryIsShownWithItsCatalogAndCosmeticsUntilTheCommanderIsDressed()
    {
        IContentCatalog catalog = _runs.Content.Catalog;
        RunEndModel summary = RunEndMapper.Map(_runs.Ended(RunPhase.Victory, 3), fatalSummary: null, fatalLog: []);
        HeroCosmeticsSnapshot given = HeroCosmeticsSnapshot.Empty with { };
        HeroCosmeticsSnapshot dressed = HeroCosmeticsSnapshot.Empty with { };
        var state = new RunEndState();

        state.Summarise(RunEndMapper.Map(_runs.Ended(RunPhase.Defeat, 2), fatalSummary: null, fatalLog: []), catalog, HeroCosmeticsSnapshot.Empty);
        state.Summarise(summary, catalog, given);
        Assert.True(state.Summarised);
        Assert.Same(summary, state.Shown);
        Assert.Same(catalog, state.Catalog);
        Assert.Same(given, state.Cosmetics);
        Assert.Equal("bg_title_citadel", state.BackdropKey);

        state.Dress(dressed);
        Assert.Same(dressed, state.Cosmetics);
        Assert.Same(summary, state.Shown);
    }
}
