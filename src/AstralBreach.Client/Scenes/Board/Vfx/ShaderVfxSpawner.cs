using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Camera;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>Spawns the strike effects drawn as shader quads: slash arcs, beams, bolts and impact bursts.</summary>
internal sealed class ShaderVfxSpawner : IShaderVfxStage
{
    // Past this many live strike effects, the oldest makes way for the newest.
    private const int MaxActive = 64;

    private readonly Node3D _layer;
    private readonly VfxShaders _shaders;
    private readonly BoardCamera _camera;
    private readonly ActiveVfx<ShaderVfx> _active;

    public ShaderVfxSpawner(Node3D layer, VfxShaders shaders, BoardCamera camera, ActiveVfx<ShaderVfx> active)
    {
        _layer = layer;
        _shaders = shaders;
        _camera = camera;
        _active = active;
    }

    /// <summary>Spawns a Hades-style 2.5D crescent slash arc over the target impact zone (plus X-cross on crit).</summary>
    public void SlashArc(SlashArcCue cue) => Slash(cue.AttackerPosition, cue.TargetPosition, cue.Color, cue.IsCritical, flipDir: false);

    /// <summary>Spawns a camera-oriented 2.5D energy/rail/chrono ribbon beam stretched from source to target.</summary>
    public void Beam(BeamCue cue)
    {
        Vector3 delta = cue.To - cue.From;
        float length = delta.Length();
        if (length < 0.05f)
        {
            return;
        }

        Vector3 mid = (cue.From + cue.To) * 0.5f;
        Basis basis = RibbonBasis.Facing(_camera.Eye, mid, delta / length);

        VfxMaterial material = RibbonMaterial(cue.Color, coreLightening: 0.65f, isBolt: false, pulseSpeed: 12.0f);

        var mesh = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(length, cue.Width) },
            MaterialOverride = material.Material,
            Transform = new Transform3D(basis, mid)
        };
        Add(mesh, material, cue.Duration, VfxMotion.Still);
    }

    /// <summary>Spawns a fast, velocity-aligned directional bio-dart or needle bolt between source and target.</summary>
    public void Bolt(BoltCue cue)
    {
        Vector3 delta = cue.To - cue.From;
        float dist = delta.Length();
        if (dist < 0.05f)
        {
            return;
        }

        float actualLength = Mathf.Min(cue.Length, Mathf.Max(0.55f, dist * 0.85f));
        Basis basis = RibbonBasis.Facing(_camera.Eye, cue.From, delta / dist);

        VfxMaterial material = RibbonMaterial(cue.Color, coreLightening: 0.60f, isBolt: true, pulseSpeed: 16.0f);

        var mesh = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(actualLength, cue.Width) },
            MaterialOverride = material.Material,
            Transform = new Transform3D(basis, cue.From)
        };
        Add(mesh, material, cue.Duration, VfxMotion.Flying(cue.From, cue.To));
    }

    /// <summary>Spawns a stylized 2.5D impact starburst, bioluminescent spore burst or hex shield ripple.</summary>
    public void ImpactBurst(ImpactBurstCue cue)
    {
        VfxMaterial material = VfxMaterial.Create(_shaders.ImpactBurst, cue.Color, renderPriority: 12);
        if (material.Shader is not null)
        {
            material.Shader.SetShaderParameter("progress", 0.0f);
            material.Shader.SetShaderParameter("burst_color", cue.Color);
            material.Shader.SetShaderParameter("core_color", cue.Color.Lightened(0.65f));
            material.Shader.SetShaderParameter("burst_style", (float)cue.Style);
        }

        var mesh = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(cue.Scale, cue.Scale) },
            MaterialOverride = material.Material,
            Position = cue.Position,
            RotationDegrees = new Vector3(-34.0f, 0.0f, 0.0f)
        };
        Add(mesh, material, cue.Duration, VfxMotion.Still);
    }

    private void Slash(Vector3 attackerPos, Vector3 targetPos, Color color, bool isCritical, bool flipDir)
    {
        Vector3 toAttacker = attackerPos - targetPos;
        toAttacker.Y = 0.0f;
        Vector3 offsetDir = toAttacker.LengthSquared() > 1e-5f ? toAttacker.Normalized() : Vector3.Left;

        Vector3 impactPos = targetPos + (offsetDir * 0.18f) + new Vector3(0.0f, 0.85f, 0.0f);
        float quadSize = isCritical ? 2.35f : 1.85f;
        float duration = isCritical ? 0.26f : 0.20f;

        VfxMaterial material = VfxMaterial.Create(_shaders.SlashArc, color, renderPriority: 10);
        if (material.Shader is not null)
        {
            Color coreCol = flipDir
                ? AstralPalette.Gold.Lightened(0.45f)
                : (isCritical ? Colors.White : color.Lightened(0.65f));
            material.Shader.SetShaderParameter("progress", 0.0f);
            material.Shader.SetShaderParameter("slash_color", color);
            material.Shader.SetShaderParameter("core_color", coreCol);
            material.Shader.SetShaderParameter("flip_dir", flipDir ? -1.0f : 1.0f);
        }

        Vector3 strikeDir = -offsetDir;
        float yawRad = Mathf.Clamp(strikeDir.X * 0.28f, -0.35f, 0.35f);
        float strikeRollRad = Mathf.Atan2(-strikeDir.Z, strikeDir.X) + (flipDir ? -0.65f : 0.35f);

        var mesh = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(quadSize, quadSize) },
            MaterialOverride = material.Material,
            Position = impactPos,
            Rotation = new Vector3(Mathf.DegToRad(-28.0f), yawRad, 0.0f)
        };
        mesh.RotateObjectLocal(Vector3.Back, strikeRollRad);
        Add(mesh, material, duration, VfxMotion.Swelling(0.90f, 1.08f));

        if (isCritical && !flipDir)
        {
            Slash(attackerPos, targetPos, AstralPalette.Gold, isCritical: true, flipDir: true);
        }
    }

    // Beams and bolts are both ribbons of the energy beam shader: a bolt is drawn as a dart, with a faster pulse.
    private VfxMaterial RibbonMaterial(Color color, float coreLightening, bool isBolt, float pulseSpeed)
    {
        VfxMaterial material = VfxMaterial.Create(_shaders.EnergyBeam, color, renderPriority: 10);
        if (material.Shader is not null)
        {
            material.Shader.SetShaderParameter("progress", 0.0f);
            material.Shader.SetShaderParameter("beam_color", color);
            material.Shader.SetShaderParameter("core_color", color.Lightened(coreLightening));
            material.Shader.SetShaderParameter("is_bolt", isBolt ? 1.0f : 0.0f);
            material.Shader.SetShaderParameter("pulse_speed", pulseSpeed);
        }

        return material;
    }

    private void Add(MeshInstance3D mesh, VfxMaterial material, float duration, VfxMotion motion)
    {
        if (_active.Count >= MaxActive)
        {
            _active.EvictOldest();
        }

        mesh.Scale = Vector3.One * motion.StartScale;
        _layer.AddChild(mesh);
        _active.Add(new ShaderVfx(mesh, material, duration, motion));
    }
}
