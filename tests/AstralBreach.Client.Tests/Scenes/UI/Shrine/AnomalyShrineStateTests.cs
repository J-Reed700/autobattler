using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Shrine;

namespace AstralBreach.Client.Tests.Scenes.UI.Shrine;

public sealed class AnomalyShrineStateTests
{
    [Fact]
    public void BeforeARefreshThereIsNothingToShow()
    {
        var state = new AnomalyShrineState();

        Assert.False(state.Refreshed);
        Assert.Throws<InvalidOperationException>(() => state.Shown);
    }

    [Fact]
    public void TheLatestRefreshIsShown()
    {
        var readout = HullSalvageMapper.For(60, 75, 120);
        var latest = new AnomalyShrineModel(readout, "Latest", "Latest.", []);
        var state = new AnomalyShrineState();

        state.Refresh(new AnomalyShrineModel(readout, "First", "First.", []));
        state.Refresh(latest);

        Assert.True(state.Refreshed);
        Assert.Same(latest, state.Shown);
    }
}
