using AstralBreach.Client.Scenes.UI.Barks;

namespace AstralBreach.Client.Tests.Scenes.UI.Barks;

public sealed class BarkTimelineTests
{
    private readonly BarkTimeline _timeline = new();

    [Fact]
    public void NoBarkRunsUntilOneStarts() => Assert.False(_timeline.IsRunning);

    [Fact]
    public void ABarkWithoutADelayShowsAtOnce()
    {
        _timeline.Start(0.0f);

        Assert.True(_timeline.IsRunning);
        Assert.False(_timeline.IsWaiting);
        Assert.Equal(0.0f, _timeline.Elapsed);
    }

    [Fact]
    public void ANegativeDelayIsNoDelay()
    {
        _timeline.Start(-1.0f);

        Assert.False(_timeline.IsWaiting);
    }

    [Fact]
    public void ABarkWaitsOutItsDelayBeforeItsTimeOnScreenStarts()
    {
        _timeline.Start(0.45f);

        _timeline.Advance(0.2f);

        Assert.True(_timeline.IsWaiting);
        Assert.Equal(0.0f, _timeline.Elapsed);
    }

    [Fact]
    public void TheFrameItsDelayRunsOutInCountsWholeTowardItsTimeOnScreen()
    {
        _timeline.Start(0.45f);
        _timeline.Advance(0.2f);

        _timeline.Advance(0.3f);

        Assert.False(_timeline.IsWaiting);
        Assert.Equal(0.3f, _timeline.Elapsed);
    }

    [Fact]
    public void ABarkIsOverOnceItHasShownForItsDisplayTime()
    {
        _timeline.Start(0.0f);

        _timeline.Advance(3.0f);
        Assert.False(_timeline.IsOver);

        _timeline.Advance(0.5f);
        Assert.True(_timeline.IsOver);
    }

    [Fact]
    public void StoppingEndsTheBark()
    {
        _timeline.Start(0.45f);
        _timeline.Advance(0.6f);

        _timeline.Stop();

        Assert.False(_timeline.IsRunning);
        Assert.False(_timeline.IsWaiting);
        Assert.Equal(0.0f, _timeline.Elapsed);
    }
}
