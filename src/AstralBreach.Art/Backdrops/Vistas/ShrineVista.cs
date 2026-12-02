using System.Numerics;
using PixelForge.Scenery;
using PixelForge.Sdf;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>
/// A symmetrical eclipse ring gate at the top of a centered stair, framed by symmetrical foreground crystal altars
/// and bone lantern pillars.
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
        foreach (float side in new[] { -1f, 1f })
        {
            var altar = new Vector3(side * 11.8f, 0f, 1f);
            model.Add(new RoundBoxShape(new Vector3(1.5f, 0.85f, 0.85f), 0.06f), altar + new Vector3(0f, 0.85f, 0f), MaterialSlot.Stone)
                 .Add(new RoundBoxShape(new Vector3(1.65f, 0.12f, 0.95f), 0.03f), altar + new Vector3(0f, 1.78f, 0f), MaterialSlot.Trim)
                 .Add(new RoundBoxShape(new Vector3(0.85f, 0.28f, 0.06f), 0.02f), altar + new Vector3(0f, 0.85f, 0.87f), MaterialSlot.Energy);
            VistaKit.Crystals(model, altar + new Vector3(0f, 1.84f, 0f), 1.0f, 37u);
            foreach (float x in new[] { side * 14.6f, side * 9.0f })
            {
                model.Add(new CylinderShape(0.18f, 0.65f, 0.02f), new Vector3(x, 0.65f, 1.6f), MaterialSlot.Bone)
                     .Add(new CylinderShape(0.24f, 0.08f, 0.02f), new Vector3(x, 1.32f, 1.6f), MaterialSlot.Trim)
                     .Add(new SphereShape(0.16f), new Vector3(x, 1.56f, 1.6f), MaterialSlot.Energy);
            }
        }

        return model.Build();
    }
}
