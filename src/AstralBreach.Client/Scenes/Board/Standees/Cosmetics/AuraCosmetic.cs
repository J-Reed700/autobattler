using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Standees.Motion;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>
/// An aura circling cleanly outside the commander's 0.726m pedestal (r = 0.84..1.05m): a ground-plane additive
/// SDF sigil, orbiting 3D motes, and a style-specific particle ring, with an outer harmonic ring on set resonance.
/// </summary>
internal sealed class AuraCosmetic
{
    private const float MoteHeight = 0.12f;
    private const float SigilHeight = 0.032f;
    private const float SigilSize = 2.20f;
    private const int Motes = 6;
    private const float MoteRadius = 0.90f;
    private const float ShardHalfHeight = 0.105f;
    private const float ShardHalfWidth = 0.052f;
    private const float TurnSpeed = 42.0f;
    private const float Pulse = 0.04f;
    private const float PulseSpeed = 3.2f;
    private const float PrimaryEnergy = 2.20f;
    private const float SecondaryEnergy = 2.00f;

    private readonly Node3D _pivot = new() { Name = "CosmeticAuraPivot", Position = new Vector3(0.0f, MoteHeight, 0.0f) };
    private readonly ShaderMaterial _sigilMat;
    private readonly StandardMaterial3D _primaryMat;
    private readonly StandardMaterial3D _secondaryMat;

    /// <summary>Builds an aura of <paramref name="style"/> in <paramref name="paint"/> onto <paramref name="root"/>.</summary>
    public AuraCosmetic(Node3D root, CosmeticStyle style, CosmeticPaint paint)
    {
        int styleCode = StyleCodeOf(style);
        root.AddChild(_pivot);
        _sigilMat = SigilMaterial(styleCode, paint);
        root.AddChild(new MeshInstance3D
        {
            Name = "CosmeticAuraSigil",
            Mesh = new QuadMesh { Size = new Vector2(SigilSize, SigilSize) },
            MaterialOverride = _sigilMat,
            Position = new Vector3(0.0f, SigilHeight, 0.0f),
            RotationDegrees = new Vector3(-90.0f, 0.0f, 0.0f)
        });
        root.AddChild(AuraParticles.Build(style, paint));

        _primaryMat = paint.PrimaryMetal(PrimaryEnergy);
        _secondaryMat = paint.SecondaryMetal(SecondaryEnergy);
        AddStyleMotes(style);
    }

    /// <summary>Maps an aura <paramref name="style"/> to its sigil shader style code (1..6). Throws for any non-aura style.</summary>
    public static int StyleCodeOf(CosmeticStyle style) => style switch
    {
        CosmeticStyle.HexShards => 1,
        CosmeticStyle.CinderRing => 2,
        CosmeticStyle.FrostOrbit => 3,
        CosmeticStyle.SporeMotes => 4,
        CosmeticStyle.CoronaRings => 5,
        CosmeticStyle.KineticBands => 6,
        CosmeticStyle.HaloTorus or CosmeticStyle.TriSpire or CosmeticStyle.EmberCrest
            or CosmeticStyle.CrescentHorns or CosmeticStyle.LaurelArc or CosmeticStyle.OrbitDiadem
            or CosmeticStyle.BrassBevel or CosmeticStyle.PrismFoil or CosmeticStyle.MoltenRim
            or CosmeticStyle.LunarRim or CosmeticStyle.HazardRim or CosmeticStyle.JadeRim
            or CosmeticStyle.WingPinions or CosmeticStyle.ClockBlades or CosmeticStyle.AnvilShoulders
            or CosmeticStyle.BoneSpines or CosmeticStyle.MoonArcs or CosmeticStyle.JetFins =>
            throw new InvalidOperationException($"No aura is drawn in the style '{style}'."),
        _ => throw new ArgumentOutOfRangeException(nameof(style), style, "Not a cosmetic style."),
    };

    /// <summary>Activates or updates the sigil's outer harmonic resonance ring and mote brightness.</summary>
    public void ApplyResonance(float setResonance)
    {
        _sigilMat.SetShaderParameter("set_resonance", setResonance);
        _primaryMat.EmissionEnergyMultiplier = PrimaryEnergy + (setResonance * 0.35f);
        _secondaryMat.EmissionEnergyMultiplier = SecondaryEnergy + (setResonance * 0.35f);
    }

    /// <summary>Rotates and pulses the orbiting motes to <paramref name="beat"/> and <paramref name="setResonance"/>.</summary>
    public void Animate(StandeeBeat beat, float setResonance)
    {
        _pivot.RotationDegrees = new Vector3(0.0f, -beat.Spin(TurnSpeed), 0.0f);
        float amp = Pulse + (setResonance * 0.025f);
        float pulse = 1.0f + (amp * Mathf.Sin(beat.Time * PulseSpeed));
        _pivot.Scale = new Vector3(pulse, 1.0f, pulse);
    }

    private void AddStyleMotes(CosmeticStyle style)
    {
        switch (style)
        {
            case CosmeticStyle.HexShards or CosmeticStyle.FrostOrbit:
                AddMotes(Shard);
                break;
            case CosmeticStyle.CinderRing or CosmeticStyle.SporeMotes:
                AddMotes(Orb);
                break;
            case CosmeticStyle.CoronaRings or CosmeticStyle.KineticBands:
                AddMotes(Orb);
                AddOuterBand();
                break;
            case CosmeticStyle.HaloTorus or CosmeticStyle.TriSpire or CosmeticStyle.EmberCrest
                or CosmeticStyle.CrescentHorns or CosmeticStyle.LaurelArc or CosmeticStyle.OrbitDiadem
                or CosmeticStyle.BrassBevel or CosmeticStyle.PrismFoil or CosmeticStyle.MoltenRim
                or CosmeticStyle.LunarRim or CosmeticStyle.HazardRim or CosmeticStyle.JadeRim
                or CosmeticStyle.WingPinions or CosmeticStyle.ClockBlades or CosmeticStyle.AnvilShoulders
                or CosmeticStyle.BoneSpines or CosmeticStyle.MoonArcs or CosmeticStyle.JetFins:
                throw new InvalidOperationException($"No aura is drawn in the style '{style}'.");
            default:
                throw new ArgumentOutOfRangeException(nameof(style), style, "Not a cosmetic style.");
        }
    }

    private static ShaderMaterial SigilMaterial(int styleCode, CosmeticPaint paint)
    {
        var material = new ShaderMaterial { Shader = ClientShaders.CosmeticAuraSigil };
        material.SetShaderParameter("aura_style", styleCode);
        material.SetShaderParameter("primary_color", paint.Primary);
        material.SetShaderParameter("secondary_color", paint.Secondary);
        material.SetShaderParameter("set_resonance", 0.0f);
        return material;
    }

    private static Mesh Shard() => FaceMesh.Create(Bipyramid.Diamond(ShardHalfHeight, ShardHalfWidth));

    private static Mesh Orb() => new SphereMesh { Radius = 0.056f, Height = 0.112f, RadialSegments = 10, Rings = 6 };

    private void AddMotes(Func<Mesh> mesh)
    {
        for (int i = 0; i < Motes; i++)
        {
            float angle = (Mathf.Tau * i) / Motes;
            _pivot.AddChild(new MeshInstance3D
            {
                Mesh = mesh(),
                MaterialOverride = (i % 2 == 0) ? _primaryMat : _secondaryMat,
                Position = new Vector3(Mathf.Cos(angle) * MoteRadius, 0.06f + ((i % 2) * 0.08f), Mathf.Sin(angle) * MoteRadius),
                RotationDegrees = new Vector3(22.0f, Mathf.RadToDeg(angle), 18.0f)
            });
        }
    }

    private void AddOuterBand() =>
        _pivot.AddChild(new MeshInstance3D
        {
            Mesh = new TorusMesh { InnerRadius = 0.85f, OuterRadius = 0.89f, Rings = 28, RingSegments = 8 },
            MaterialOverride = _secondaryMat,
            Position = new Vector3(0.0f, -0.02f, 0.0f)
        });
}
