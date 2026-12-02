using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>A strike effect drawn as a shader quad, which plays its shader's progress from 0 to 1 as it moves.</summary>
internal sealed class ShaderVfx : IBoardVfx
{
    private readonly MeshInstance3D _mesh;
    private readonly VfxMaterial _material;
    private readonly VfxMotion _motion;
    private readonly float _maxLifetime;
    private float _lifetime;

    public ShaderVfx(MeshInstance3D mesh, VfxMaterial material, float duration, VfxMotion motion)
    {
        _mesh = mesh;
        _material = material;
        _motion = motion;
        _lifetime = duration;
        _maxLifetime = duration;
    }

    public bool IsFinished => _lifetime <= 0.0f;

    public void Advance(float dt)
    {
        _lifetime -= dt;
        if (IsFinished)
        {
            return;
        }

        float progress = 1.0f - Mathf.Clamp(_lifetime / _maxLifetime, 0.0f, 1.0f);
        _material.ShowProgress(progress);

        if (_motion.Flight is (Vector3 from, Vector3 to))
        {
            // Darts arc slightly as they fly.
            Vector3 pos = from.Lerp(to, progress);
            pos.Y += Mathf.Sin(progress * Mathf.Pi) * 0.08f;
            _mesh.Position = pos;
        }

        if (!Mathf.IsEqualApprox(_motion.StartScale, _motion.EndScale))
        {
            float scale = Mathf.Lerp(_motion.StartScale, _motion.EndScale, progress);
            _mesh.Scale = Vector3.One * scale;
        }
    }

    public void Free() => _mesh.QueueFree();
}
