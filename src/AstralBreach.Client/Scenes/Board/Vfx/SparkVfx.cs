using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>One spark of a burst: thrown up and out, it tumbles, falls back under gravity, shrinks and fades.</summary>
internal sealed class SparkVfx : IBoardVfx
{
    private const float Gravity = 9.8f;
    private const float Drag = 1.8f;

    private readonly MeshInstance3D _mesh;
    private readonly StandardMaterial3D _material;
    private readonly Color _color;
    private readonly Vector3 _spin;
    private readonly float _baseScale;
    private readonly float _maxLifetime;
    private Vector3 _velocity;
    private float _lifetime;

    private SparkVfx(MeshInstance3D mesh, StandardMaterial3D material, Color color, Vector3 velocity, Vector3 spin, float baseScale, float lifetime)
    {
        _mesh = mesh;
        _material = material;
        _color = color;
        _velocity = velocity;
        _spin = spin;
        _baseScale = baseScale;
        _lifetime = lifetime;
        _maxLifetime = lifetime;
    }

    public bool IsFinished => _lifetime <= 0.0f;

    /// <summary>
    /// Throws one spark of <paramref name="burst"/>. Its heading, speed, size, lifetime and tumble come from
    /// <paramref name="rng"/>, drawn in a fixed order so a seeded generator throws the same sparks every run.
    /// </summary>
    public static SparkVfx Throw(Node3D layer, Mesh mesh, Random rng, SparkBurstCue burst)
    {
        var material = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            AlbedoColor = burst.Color
        };

        float angle = ((float)rng.NextDouble()) * Mathf.Tau;
        float horiz = (1.6f + ((float)rng.NextDouble() * 2.4f)) * burst.SpeedScale;
        float vert = (1.8f + ((float)rng.NextDouble() * 2.8f)) * burst.SpeedScale;
        float baseScale = 0.75f + ((float)rng.NextDouble() * 0.65f);
        float lifetime = 0.30f + ((float)rng.NextDouble() * 0.22f);

        var node = new MeshInstance3D
        {
            Mesh = mesh,
            MaterialOverride = material,
            Position = burst.Origin,
            Rotation = new Vector3(
                (float)rng.NextDouble() * Mathf.Pi,
                (float)rng.NextDouble() * Mathf.Pi,
                (float)rng.NextDouble() * Mathf.Pi),
            Scale = Vector3.One * baseScale
        };
        layer.AddChild(node);

        var velocity = new Vector3(Mathf.Cos(angle) * horiz, vert, Mathf.Sin(angle) * horiz);
        return new SparkVfx(node, material, burst.Color, velocity, Tumble(rng), baseScale, lifetime);
    }

    public void Advance(float dt)
    {
        _lifetime -= dt;
        if (IsFinished)
        {
            return;
        }

        _velocity.Y -= Gravity * dt;
        _velocity *= Mathf.Max(0.0f, 1.0f - (Drag * dt));
        _mesh.Position += _velocity * dt;
        _mesh.Rotation += _spin * dt;

        float ratio = Mathf.Clamp(_lifetime / _maxLifetime, 0.0f, 1.0f);
        _mesh.Scale = Vector3.One * (_baseScale * (0.25f + (0.75f * ratio)));
        _material.AlbedoColor = AstralPalette.WithAlpha(_color, ratio);
    }

    public void Free() => _mesh.QueueFree();

    private static Vector3 Tumble(Random rng) => new(
        ((float)rng.NextDouble() - 0.5f) * 14.0f,
        ((float)rng.NextDouble() - 0.5f) * 14.0f,
        ((float)rng.NextDouble() - 0.5f) * 14.0f);
}
