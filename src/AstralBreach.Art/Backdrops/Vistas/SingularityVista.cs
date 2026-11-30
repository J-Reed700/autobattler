using System.Numerics;
using PixelForge.Scenery;
using PixelForge.Sdf;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>Obsidian monoliths and torn debris spiralling toward the black hole above a stepped throne dais.</summary>
public static class SingularityVista
{
    public static VistaScene Build() => new(Far(), Near());

    private static SdfModel Far()
    {
        var model = new ModelBuilder();
        VistaKit.FarPlain(model);
        float[] xs = [-14f, -10.5f, -6.8f, 7f, 10.8f, 14.4f];
        float[] heights = [6.5f, 9.5f, 4.5f, 5f, 10f, 7f];
        for (int i = 0; i < xs.Length; i++)
        {
            float lean = (xs[i] < 0f ? 1f : -1f) * (4f + (3f * (i % 2)));
            Monolith(model, new Vector3(xs[i], 0f, -9f + (i % 3)), heights[i], lean);
        }

        var dais = new Vector3(0f, 0f, -7f);
        for (int step = 0; step < 3; step++)
        {
            model.Add(new HexPrismShape(3.6f - step, 0.35f), dais + new Vector3(0f, 0.35f + (step * 0.7f), 0f), MaterialSlot.Gunmetal)
                 .Add(new TorusShape(3.45f - step, 0.04f), dais + new Vector3(0f, 0.7f + (step * 0.7f), 0f), MaterialSlot.Energy);
        }

        Debris(model);
        return model.Build();
    }

    private static void Monolith(ModelBuilder model, Vector3 foot, float height, float lean)
    {
        Quaternion tilt = Rotations.Euler(0f, 18f, lean);
        model.Add(new TaperedBoxShape(new Vector3(0.8f, height * 0.5f, 0.45f), 0.55f, 0.03f), foot + new Vector3(0f, height * 0.5f, 0f), tilt, MaterialSlot.Gunmetal)
             .Add(new RoundBoxShape(new Vector3(0.06f, height * 0.36f, 0.48f), 0.01f), foot + new Vector3(0f, height * 0.5f, 0f), tilt, MaterialSlot.Energy);
    }

    /// <summary>Chunks of rock caught mid-fall into the singularity.</summary>
    private static void Debris(ModelBuilder model)
    {
        Vector3[] chunks = [new(-5.5f, 9.6f, -9f), new(-3f, 12.2f, -10f), new(4.2f, 11.5f, -9f), new(6.4f, 8.2f, -10f), new(-8.2f, 12.6f, -9f), new(9.2f, 13f, -10f)];
        for (int i = 0; i < chunks.Length; i++)
        {
            float size = 0.25f + (0.12f * (i % 3));
            model.Add(new OctahedronShape(new Vector3(size * 1.4f, size, size)), chunks[i], Rotations.Euler(i * 31f, i * 47f, i * 29f), MaterialSlot.Stone);
        }
    }

    private static SdfModel Near()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Gunmetal, MaterialSlot.Energy);
        Monolith(model, new Vector3(-14.2f, 0f, 0.8f), 14f, 5f);
        Monolith(model, new Vector3(14.6f, 0f, 1f), 11f, -7f);
        model.Add(new TorusShape(1.6f, 0.08f), new Vector3(-10.5f, 0.05f, 1.6f), MaterialSlot.Energy)
             .Add(new TorusShape(1.1f, 0.05f), new Vector3(-10.5f, 0.05f, 1.6f), MaterialSlot.Trim);
        VistaKit.Crystals(model, new Vector3(-10.5f, 0f, 1.6f), 1.2f, 29u);
        VistaKit.Rocks(model, new Vector3(11f, 0f, 1.6f), 1.6f, 31u);
        return model.Build();
    }
}
