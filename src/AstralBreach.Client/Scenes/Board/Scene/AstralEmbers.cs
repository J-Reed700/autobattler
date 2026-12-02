using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>Rising astral dust embers drifting up through the board.</summary>
internal static class AstralEmbers
{
    public static void AddTo(SubViewport viewport)
    {
        var emberMat = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box,
            EmissionBoxExtents = new Vector3(7.5f, 0.4f, 5.2f),
            Gravity = new Vector3(0.0f, 0.34f, 0.0f),
            InitialVelocityMin = 0.12f,
            InitialVelocityMax = 0.40f,
            ScaleMin = 0.6f,
            ScaleMax = 1.4f,
            Color = BoardPalette.EmberGlow
        };
        var emberDrawMat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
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
                Size = new Vector2(0.08f, 0.08f),
                Material = emberDrawMat
            },
            Position = new Vector3(0.0f, -0.3f, 0.0f)
        };
        viewport.AddChild(embers);
    }
}
