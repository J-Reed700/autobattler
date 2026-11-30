using AstralBreach.Client.Scenes.Board.Effects.Cues;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>Text that rises over the board and fades. It has no node: the overlay draws it where it projects.</summary>
internal sealed class FloatingTextVfx : IBoardVfx
{
    private const float RiseSpeed = 1.05f;

    private readonly FloatingTextCue _cue;
    private float _lifetime;

    public FloatingTextVfx(FloatingTextCue cue)
    {
        _cue = cue;
        Position = cue.Position;
        _lifetime = cue.Duration;
    }

    public Vector3 Position { get; private set; }

    public string Text => _cue.Text;

    public Color Color => _cue.Color;

    public int FontSize => _cue.FontSize;

    /// <summary>How opaque the text still is, from 1 when it appears to 0 when it is gone.</summary>
    public float Opacity => Mathf.Clamp(_lifetime / _cue.Duration, 0.0f, 1.0f);

    public bool IsFinished => _lifetime <= 0.0f;

    public void Advance(float dt)
    {
        _lifetime -= dt;
        Position += new Vector3(0.0f, RiseSpeed * dt, 0.0f);
    }

    public void Free()
    {
        // Nothing to take off the board: the text lives only in the overlay's draw calls.
    }
}
