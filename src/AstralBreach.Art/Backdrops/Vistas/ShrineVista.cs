using System.Numerics;
using PixelForge.Scenery;
using PixelForge.Sdf;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>
/// A ring gate at the top of a stair, framing the eclipse, flanked by rune monoliths; in front, the ribs of
/// something vast half-buried in the ground.
/// </summary>
public static class ShrineVista
{
    public static VistaScene Build() => new(Far(), Near());

    private static SdfModel Far()
    {
        var model = new ModelBuilder();
        VistaKit.FarPlain(model);
        var gate = new Vector3(0f, 8.6f, -10f);
        model.Add(new TorusShape(4.6f, 0.5f), gate, Rotations.AboutX(90f), MaterialSlot.Stone)
             .Add(new TorusShape(4.05f, 0.08f), gate + new Vector3(0f, 0f, 0.2f), Rotations.AboutX(90f), MaterialSlot.Energy);
        for (int i = 0; i < 8; i++)
        {
            float angle = i * 45f * (MathF.PI / 180f);
            var stud = new Vector3(MathF.Cos(angle) * 4.6f, MathF.Sin(angle) * 4.6f, 0.45f);
            model.Add(new OctahedronShape(new Vector3(0.28f, 0.28f, 0.2f)), gate + stud, MaterialSlot.Crystal);
        }

        for (int step = 0; step < 4; step++)
        {
            model.Add(new RoundBoxShape(new Vector3(4.6f - (step * 0.7f), 0.3f, 1.2f), 0.04f), new Vector3(0f, 0.3f + (step * 0.6f), -8.2f - (step * 0.6f)), MaterialSlot.Stone);
        }

        foreach (float x in new[] { -9.5f, -6.4f, 6.4f, 9.5f })
        {
            float height = MathF.Abs(x) > 8f ? 6.5f : 8.5f;
            model.Add(new TaperedBoxShape(new Vector3(0.75f, height * 0.5f, 0.5f), 0.5f, 0.04f), new Vector3(x, height * 0.5f, -9f), MaterialSlot.Stone)
                 .Add(new RoundBoxShape(new Vector3(0.12f, height * 0.3f, 0.05f), 0.01f), new Vector3(x, height * 0.5f, -8.5f), MaterialSlot.Energy);
        }

        return model.Build();
    }

    private static SdfModel Near()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Stone, MaterialSlot.Energy);
        for (int i = 0; i < 4; i++)
        {
            float radius = 4.6f - (i * 0.6f);
            model.Add(new TorusShape(radius, 0.32f - (i * 0.04f)), new Vector3(12.8f, 0f, 2.2f - (i * 1.2f)), Rotations.Euler(90f, 14f, 0f), MaterialSlot.Bone);
        }

        model.Add(new CapsuleShape(new Vector3(-2f, 0f, 0f), new Vector3(4f, 0f, 0f), 0.45f), new Vector3(12.8f, 0.2f, -0.6f), Rotations.AboutY(70f), MaterialSlot.Bone);
        var altar = new Vector3(-12.4f, 0f, 1f);
        model.Add(new RoundBoxShape(new Vector3(1.6f, 0.9f, 0.9f), 0.08f), altar + new Vector3(0f, 0.9f, 0f), MaterialSlot.Stone)
             .Add(new RoundBoxShape(new Vector3(1.75f, 0.12f, 1f), 0.03f), altar + new Vector3(0f, 1.85f, 0f), MaterialSlot.Trim)
             .Add(new RoundBoxShape(new Vector3(0.9f, 0.3f, 0.06f), 0.02f), altar + new Vector3(0f, 0.9f, 0.92f), MaterialSlot.Energy);
        VistaKit.Crystals(model, altar + new Vector3(0f, 1.9f, 0f), 1.1f, 37u);
        foreach (float x in new[] { -15f, -9.6f })
        {
            model.Add(new CylinderShape(0.16f, 0.5f, 0.02f), new Vector3(x, 0.5f, 1.8f), MaterialSlot.Bone)
                 .Add(new SphereShape(0.13f), new Vector3(x, 1.12f, 1.8f), MaterialSlot.Energy);
        }

        return model.Build();
    }
}
