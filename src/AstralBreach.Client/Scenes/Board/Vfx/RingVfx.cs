using AstralBreach.Client.Scenes.Board.Effects.Cues;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>A flat glowing ring that spreads over the floor and fades.</summary>
internal sealed class RingVfx : IBoardVfx
{
    private readonly MeshInstance3D _mesh;
    private readonly StandardMaterial3D _material;
    private readonly RingCue _cue;
    private float _lifetime;

    private RingVfx(MeshInstance3D mesh, StandardMaterial3D material, RingCue cue)
    {
        _mesh = mesh;
        _material = material;
        _cue = cue;
        _lifetime = cue.Duration;
    }

    public bool IsFinished => _lifetime <= 0.0f;

    public static RingVfx Spawn(Node3D layer, RingCue cue)
    {
        var mat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            AlbedoColor = cue.Color
        };

        var torus = new TorusMesh
        {
            InnerRadius = 0.78f,
            OuterRadius = 0.92f,
            Rings = 24,
            RingSegments = 8
        };

        var mesh = new MeshInstance3D
        {
            Mesh = torus,
            MaterialOverride = mat,
            Position = cue.Center,
            Scale = new Vector3(cue.StartScale, 1.0f, cue.StartScale)
        };
        layer.AddChild(mesh);
        return new RingVfx(mesh, mat, cue);
    }

    public void Advance(float dt)
    {
        _lifetime -= dt;
        if (IsFinished)
        {
            return;
        }

        float t = 1.0f - Mathf.Clamp(_lifetime / _cue.Duration, 0.0f, 1.0f);
        float scale = Mathf.Lerp(_cue.StartScale, _cue.EndScale, t);
        _mesh.Scale = new Vector3(scale, 1.0f, scale);
        _material.AlbedoColor = new Color(_cue.Color.R, _cue.Color.G, _cue.Color.B, (1.0f - t) * 0.9f);
    }

    public void Free() => _mesh.QueueFree();
}
