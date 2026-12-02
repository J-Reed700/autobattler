using AstralBreach.Client.Scenes.Board.Vfx;

namespace AstralBreach.Client.Tests.Scenes.Board.Vfx;

public sealed class ActiveVfxTests
{
    private readonly List<string> _log = [];
    private readonly ActiveVfx<FakeVfx> _active = new();
    private readonly FakeVfx _oldest;
    private readonly FakeVfx _middle;
    private readonly FakeVfx _newest;

    public ActiveVfxTests()
    {
        _oldest = new FakeVfx("oldest", 1.0f, _log);
        _middle = new FakeVfx("middle", 0.5f, _log);
        _newest = new FakeVfx("newest", 0.25f, _log);
        _active.Add(_oldest);
        _active.Add(_middle);
        _active.Add(_newest);
    }

    [Fact]
    public void AdvancingAgesEveryEffectNewestFirstAndFreesThoseItEnds()
    {
        _active.Advance(0.5f);

        Assert.Equal(["newest aged 0.5", "newest freed", "middle aged 0.5", "middle freed", "oldest aged 0.5"], _log);
        Assert.Equal([_oldest], _active.Items);
    }

    [Fact]
    public void AnEffectStillPlayingStaysUnfreed()
    {
        _active.Advance(0.125f);

        Assert.Equal(["newest aged 0.125", "middle aged 0.125", "oldest aged 0.125"], _log);
        Assert.Equal([_oldest, _middle, _newest], _active.Items);
    }

    [Fact]
    public void EvictingFreesOnlyTheOldest()
    {
        _active.EvictOldest();

        Assert.Equal(["oldest freed"], _log);
        Assert.Equal([_middle, _newest], _active.Items);
        Assert.Equal(2, _active.Count);
    }

    [Fact]
    public void ClearingFreesEveryEffectOldestFirst()
    {
        _active.Clear();

        Assert.Equal(["oldest freed", "middle freed", "newest freed"], _log);
        Assert.Empty(_active.Items);
    }
}
