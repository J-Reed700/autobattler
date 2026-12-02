using System.Numerics;
using PixelForge.Scenery;
using PixelForge.Sdf;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>Straight symmetrical obsidian monoliths and arcane crystal pedestals framing the singularity dais.</summary>
public static class SingularityVista
{
    public static VistaScene Build() => new(Far(), Near());

    private static SdfModel Far()
    {
        var model = new ModelBuilder();
        VistaKit.FarPlain(model);
        (float OffsetX, float Height)[] pylons = [(6.6f, 5.4f), (10.4f, 8.6f), (14.0f, 6.8f)];
        foreach (var (offsetX, height) in pylons)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Monolith(model, new Vector3(side * offsetX, 0f, -9f), height);
            }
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

    private static void Monolith(ModelBuilder model, Vector3 foot, float height)
    {
        model.Add(new TaperedBoxShape(new Vector3(0.8f, height * 0.5f, 0.45f), 0.55f, 0.03f),
                foot + new Vector3(0f, height * 0.5f, 0f), MaterialSlot.Gunmetal)
             .Add(new RoundBoxShape(new Vector3(0.08f, height * 0.36f, 0.48f), 0.01f),
                 foot + new Vector3(0f, height * 0.5f, 0f), MaterialSlot.Energy);
    }

    /// <summary>Symmetrical obsidian shards suspended in the upper singularity pull.</summary>
    private static void Debris(ModelBuilder model)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            model.Add(new OctahedronShape(new Vector3(0.45f, 0.32f, 0.32f)), new Vector3(side * 5.8f, 9.6f, -9f), MaterialSlot.Stone)
                 .Add(new OctahedronShape(new Vector3(0.32f, 0.24f, 0.24f)), new Vector3(side * 3.6f, 12.2f, -10f), MaterialSlot.Stone)
                 .Add(new OctahedronShape(new Vector3(0.38f, 0.28f, 0.28f)), new Vector3(side * 8.6f, 12.6f, -9f), MaterialSlot.Stone);
        }
    }

    private static SdfModel Near()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Gunmetal, MaterialSlot.Energy);
        foreach (float side in new[] { -1f, 1f })
        {
            Monolith(model, new Vector3(side * 14.2f, 0f, 0.8f), 11.6f);
            var dais = new Vector3(side * 10.4f, 0f, 1.5f);
            model.Add(new HexPrismShape(1.25f, 0.32f), dais + new Vector3(0f, 0.32f, 0f), MaterialSlot.Gunmetal)
                 .Add(new TorusShape(1.18f, 0.05f), dais + new Vector3(0f, 0.64f, 0f), MaterialSlot.Energy);
            VistaKit.Crystals(model, dais + new Vector3(0f, 0.64f, 0f), 1.05f, 29u);
        }

        return model.Build();
    }
}
