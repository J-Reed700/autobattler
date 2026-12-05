using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>Rising astral dust embers drifting up through the board.</summary>
internal static class AstralEmbers
{
    // Where along a mote's glow, from its middle to its edge, the glow has dimmed to a faint shoulder.
    private const float GlowShoulder = 0.35f;

    // How far through its life an ember has faded in, and when it starts to fade out.
    private const float FadedIn = 0.18f;
    private const float FadingOut = 0.72f;

    public static void AddTo(SubViewport viewport)
    {
        var emberMat = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box,
            EmissionBoxExtents = new Vector3(7.5f, 0.4f, 5.2f),
            Gravity = new Vector3(0.0f, 0.34f, 0.0f),
            InitialVelocityMin = 0.12f,
            InitialVelocityMax = 0.40f,
            ScaleMin = 0.45f,
            ScaleMax = 1.0f,
            Color = BoardPalette.EmberGlow,
            ColorRamp = EmberLifetimeRamp()
        };
        var emberDrawMat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
            AlbedoTexture = EmberGlowTexture(),
            AlbedoColor = BoardPalette.EmberSprite
        };
        var embers = new GpuParticles3D
        {
            Name = "AstralDustEmbers",
            Amount = 96,
            Lifetime = 5.5f,
            Preprocess = 2.0f,
            Emitting = true,
            ProcessMaterial = emberMat,
            DrawPass1 = new QuadMesh
            {
                Size = new Vector2(0.065f, 0.065f),
                Material = emberDrawMat
            },
            Position = new Vector3(0.0f, -0.3f, 0.0f)
        };
        viewport.AddChild(embers);
    }

    private static GradientTexture2D EmberGlowTexture()
    {
        var gradient = new Gradient();
        gradient.SetColor(0, Colors.White);
        gradient.SetColor(1, new Color(1.0f, 1.0f, 1.0f, 0.0f));
        gradient.AddPoint(GlowShoulder, new Color(1.0f, 1.0f, 1.0f, 0.35f));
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

    private static GradientTexture1D EmberLifetimeRamp()
    {
        var gradient = new Gradient();
        gradient.SetColor(0, new Color(1.0f, 1.0f, 1.0f, 0.0f));
        gradient.SetColor(1, new Color(1.0f, 1.0f, 1.0f, 0.0f));
        gradient.AddPoint(FadedIn, Colors.White);
        gradient.AddPoint(FadingOut, Colors.White);
        return new GradientTexture1D
        {
            Width = 64,
            Gradient = gradient
        };
    }
}
