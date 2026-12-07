using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>
/// Builds a lightweight ring <see cref="GpuParticles3D"/> emitter tailored to an aura style, cleanly outside the
/// 0.726m large pedestal.
/// </summary>
internal static class AuraParticles
{
    private const float RingInnerRadius = 0.84f;
    private const float RingOuterRadius = 1.00f;
    private const float GlowShoulder = 0.35f;

    public static GpuParticles3D Build(CosmeticStyle style, CosmeticPaint paint)
    {
        Spec spec = SpecFor(style);
        var process = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Ring,
            EmissionRingAxis = Vector3.Up,
            EmissionRingHeight = 0.05f,
            EmissionRingRadius = RingOuterRadius,
            EmissionRingInnerRadius = RingInnerRadius,
            Gravity = new Vector3(0.0f, spec.Lift, 0.0f),
            InitialVelocityMin = spec.Speed * 0.6f,
            InitialVelocityMax = spec.Speed,
            TangentialAccelMin = spec.Swirl,
            TangentialAccelMax = spec.Swirl,
            ScaleMin = spec.Scale * 0.65f,
            ScaleMax = spec.Scale,
            Color = paint.Primary,
            ColorRamp = LifetimeRamp()
        };
        var drawMat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
            AlbedoTexture = GlowTexture(),
            AlbedoColor = new Color(paint.Secondary.R * 1.95f, paint.Secondary.G * 1.95f, paint.Secondary.B * 1.95f, 0.82f)
        };
        return new GpuParticles3D
        {
            Name = "CosmeticAuraParticles",
            Amount = spec.Amount,
            Lifetime = spec.Lifetime,
            Preprocess = 1.0f,
            Emitting = true,
            ProcessMaterial = process,
            DrawPass1 = new QuadMesh { Size = new Vector2(0.085f, 0.085f), Material = drawMat },
            Position = new Vector3(0.0f, 0.05f, 0.0f)
        };
    }

    private static Spec SpecFor(CosmeticStyle style) => style switch
    {
        CosmeticStyle.HexShards => new(Amount: 14, Lifetime: 2.2f, Lift: 0.24f, Speed: 0.14f, Swirl: 0.18f, Scale: 0.90f),
        CosmeticStyle.CinderRing => new(Amount: 20, Lifetime: 1.8f, Lift: 0.56f, Speed: 0.30f, Swirl: 0.12f, Scale: 1.00f),
        CosmeticStyle.FrostOrbit => new(Amount: 16, Lifetime: 2.6f, Lift: 0.16f, Speed: 0.10f, Swirl: 0.28f, Scale: 0.85f),
        CosmeticStyle.SporeMotes => new(Amount: 18, Lifetime: 2.4f, Lift: 0.32f, Speed: 0.18f, Swirl: -0.22f, Scale: 0.95f),
        CosmeticStyle.CoronaRings => new(Amount: 20, Lifetime: 2.0f, Lift: 0.44f, Speed: 0.24f, Swirl: 0.34f, Scale: 1.05f),
        CosmeticStyle.KineticBands => new(Amount: 22, Lifetime: 1.5f, Lift: 0.68f, Speed: 0.36f, Swirl: 0.52f, Scale: 0.92f),
        CosmeticStyle.HaloTorus or CosmeticStyle.TriSpire or CosmeticStyle.EmberCrest
            or CosmeticStyle.CrescentHorns or CosmeticStyle.LaurelArc or CosmeticStyle.OrbitDiadem
            or CosmeticStyle.BrassBevel or CosmeticStyle.PrismFoil or CosmeticStyle.MoltenRim
            or CosmeticStyle.LunarRim or CosmeticStyle.HazardRim or CosmeticStyle.JadeRim
            or CosmeticStyle.WingPinions or CosmeticStyle.ClockBlades or CosmeticStyle.AnvilShoulders
            or CosmeticStyle.BoneSpines or CosmeticStyle.MoonArcs or CosmeticStyle.JetFins =>
            throw new InvalidOperationException($"No aura particles exist for the style '{style}'."),
        _ => throw new ArgumentOutOfRangeException(nameof(style), style, "Not a cosmetic style."),
    };

    private static GradientTexture2D GlowTexture()
    {
        var gradient = new Gradient();
        gradient.SetColor(0, Colors.White);
        gradient.SetColor(1, new Color(1.0f, 1.0f, 1.0f, 0.0f));
        gradient.AddPoint(GlowShoulder, new Color(1.0f, 1.0f, 1.0f, 0.42f));
        return new GradientTexture2D
        {
            Width = 32,
            Height = 32,
            Fill = GradientTexture2D.FillEnum.Radial,
            FillFrom = new Vector2(0.5f, 0.5f),
            FillTo = new Vector2(0.5f, 0.0f),
            Gradient = gradient
        };
    }

    private static GradientTexture1D LifetimeRamp()
    {
        var gradient = new Gradient();
        gradient.SetColor(0, new Color(1.0f, 1.0f, 1.0f, 0.0f));
        gradient.SetColor(1, new Color(1.0f, 1.0f, 1.0f, 0.0f));
        gradient.AddPoint(0.18f, Colors.White);
        gradient.AddPoint(0.72f, Colors.White);
        return new GradientTexture1D { Width = 64, Gradient = gradient };
    }

    private readonly record struct Spec(int Amount, float Lifetime, float Lift, float Speed, float Swirl, float Scale);
}
