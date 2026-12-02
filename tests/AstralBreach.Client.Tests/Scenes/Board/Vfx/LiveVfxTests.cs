using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Client.Scenes.Board.Vfx;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Vfx;

// Floating text is the one kind of effect with no node, so it is the kind these tests can play.
public sealed class LiveVfxTests
{
    private const float Tolerance = 1e-5f;

    private readonly LiveVfx _vfx = new();
    private readonly FloatingTextVfx _text = new(new FloatingTextCue(new Vector3(1.0f, 2.0f, 3.0f), "-12", Colors.White, 24, 1.0f));

    public LiveVfxTests() => _vfx.Texts.Add(_text);

    [Fact]
    public void AdvancingAgesTheFloatingText()
    {
        _vfx.Advance(0.25f);

        Assert.Equal([_text], _vfx.Texts.Items);
        Assert.Equal(2.2625f, _text.Position.Y, Tolerance);
        Assert.Equal(0.75f, _text.Opacity, Tolerance);
    }

    [Fact]
    public void FloatingTextIsGoneOnceItsTimeIsUp()
    {
        _vfx.Advance(0.5f);
        _vfx.Advance(0.5f);

        Assert.Empty(_vfx.Texts.Items);
    }

    [Fact]
    public void ClearingTakesTheFloatingTextOff()
    {
        _vfx.Clear();

        Assert.Empty(_vfx.Texts.Items);
    }
}
