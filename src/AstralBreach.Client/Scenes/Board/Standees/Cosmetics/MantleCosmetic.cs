using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Motion;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>
/// Wide, camera-pitched 2.5D shader/energy wings extending past the commander's cutout silhouette in one of six
/// animated SDF styles, swaying and breathing with the card mount.
/// </summary>
internal sealed class MantleCosmetic
{
    // Card-mount local placement so wings span x = +-0.41..+-1.63m (clearly outside the 2.00m cutout) and y = ~0.72..1.68m.
    private const float LocalCenterX = 1.02f;
    private const float LocalCenterY = 0.34f;
    private const float LocalBackZ = -0.05f;
    private static readonly Vector2 WingSize = new(1.22f, 1.08f);

    private const float SwayDegrees = 3.2f;
    private const float SwaySpeed = 2.4f;

    private readonly Node3D _pivot = new() { Name = "CosmeticMantlePivot", Position = new Vector3(0.0f, LocalCenterY, LocalBackZ) };
    private readonly MeshInstance3D _leftWing;
    private readonly MeshInstance3D _rightWing;
    private readonly ShaderMaterial _leftMat;
    private readonly ShaderMaterial _rightMat;

    /// <summary>Builds shader wings of <paramref name="style"/> in <paramref name="paint"/> onto <paramref name="cardMount"/>.</summary>
    public MantleCosmetic(Node3D cardMount, CosmeticStyle style, CosmeticPaint paint)
    {
        int styleCode = StyleCodeOf(style);
        cardMount.AddChild(_pivot);
        _leftMat = WingMaterial(styleCode, paint, mirrored: true);
        _rightMat = WingMaterial(styleCode, paint, mirrored: false);
        _leftWing = AddWing(_pivot, side: -1, _leftMat);
        _rightWing = AddWing(_pivot, side: 1, _rightMat);
    }

    /// <summary>Maps a mantle <paramref name="style"/> to its shader style code (1..6). Throws for any non-mantle style.</summary>
    public static int StyleCodeOf(CosmeticStyle style) => style switch
    {
        CosmeticStyle.WingPinions => 1,
        CosmeticStyle.ClockBlades => 2,
        CosmeticStyle.AnvilShoulders => 3,
        CosmeticStyle.BoneSpines => 4,
        CosmeticStyle.MoonArcs => 5,
        CosmeticStyle.JetFins => 6,
        CosmeticStyle.HaloTorus or CosmeticStyle.TriSpire or CosmeticStyle.EmberCrest
            or CosmeticStyle.CrescentHorns or CosmeticStyle.LaurelArc or CosmeticStyle.OrbitDiadem
            or CosmeticStyle.HexShards or CosmeticStyle.CinderRing or CosmeticStyle.FrostOrbit
            or CosmeticStyle.SporeMotes or CosmeticStyle.CoronaRings or CosmeticStyle.KineticBands
            or CosmeticStyle.BrassBevel or CosmeticStyle.PrismFoil or CosmeticStyle.MoltenRim
            or CosmeticStyle.LunarRim or CosmeticStyle.HazardRim or CosmeticStyle.JadeRim =>
            throw new InvalidOperationException($"No mantle is drawn in the style '{style}'."),
        _ => throw new ArgumentOutOfRangeException(nameof(style), style, "Not a cosmetic style."),
    };

    /// <summary>Updates shader resonance intensity.</summary>
    public void ApplyResonance(float setResonance)
    {
        _leftMat.SetShaderParameter("set_resonance", setResonance);
        _rightMat.SetShaderParameter("set_resonance", setResonance);
    }

    /// <summary>Sways both wings gently to <paramref name="beat"/>.</summary>
    public void Animate(StandeeBeat beat)
    {
        float wave = beat.Wave(SwaySpeed);
        _leftWing.RotationDegrees = new Vector3(0.0f, 8.0f + (2.5f * wave), -SwayDegrees * wave);
        _rightWing.RotationDegrees = new Vector3(0.0f, -(8.0f + (2.5f * wave)), SwayDegrees * wave);
    }

    private static ShaderMaterial WingMaterial(int styleCode, CosmeticPaint paint, bool mirrored)
    {
        var material = new ShaderMaterial { Shader = ClientShaders.CosmeticMantle };
        material.SetShaderParameter("mantle_style", styleCode);
        material.SetShaderParameter("primary_color", paint.Primary);
        material.SetShaderParameter("secondary_color", paint.Secondary);
        material.SetShaderParameter("set_resonance", 0.0f);
        material.SetShaderParameter("mirrored", mirrored);
        return material;
    }

    private static MeshInstance3D AddWing(Node3D pivot, int side, ShaderMaterial material)
    {
        var wing = new MeshInstance3D
        {
            Name = side < 0 ? "LeftMantleWing" : "RightMantleWing",
            Mesh = new QuadMesh { Size = WingSize },
            MaterialOverride = material,
            Position = new Vector3(side * LocalCenterX, 0.0f, 0.0f),
            RotationDegrees = new Vector3(0.0f, -side * 8.0f, 0.0f)
        };
        pivot.AddChild(wing);
        return wing;
    }
}
