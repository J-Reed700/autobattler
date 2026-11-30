using AstralBreach.Client.Scenes.Board.Effects.Cues;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>A brief point light that dims to nothing.</summary>
internal sealed class FlashVfx : IBoardVfx
{
    private readonly OmniLight3D _light;
    private readonly FlashCue _cue;
    private float _lifetime;

    private FlashVfx(OmniLight3D light, FlashCue cue)
    {
        _light = light;
        _cue = cue;
        _lifetime = cue.Duration;
    }

    public bool IsFinished => _lifetime <= 0.0f;

    public static FlashVfx Spawn(Node3D layer, FlashCue cue)
    {
        var light = new OmniLight3D
        {
            Position = cue.Position,
            LightColor = cue.Color,
            LightEnergy = cue.Energy,
            OmniRange = 3.8f
        };
        layer.AddChild(light);
        return new FlashVfx(light, cue);
    }

    public void Advance(float dt)
    {
        _lifetime -= dt;
        if (IsFinished)
        {
            return;
        }

        float alpha = Mathf.Clamp(_lifetime / _cue.Duration, 0.0f, 1.0f);
        _light.LightEnergy = _cue.Energy * alpha;
    }

    public void Free() => _light.QueueFree();
}
