using System.Numerics;
using PixelForge.Scenery;
using PixelForge.Sdf;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>Symmetrical floating shards and upright ruined monolith walls flanking the astral breach.</summary>
public static class BreachVista
{
    public static VistaScene Build() => new(Far(), Near());

    private static SdfModel Far()
    {
        var model = new ModelBuilder();
        VistaKit.FarPlain(model);
        foreach (float side in new[] { -1f, 1f })
        {
            Island(model, new Vector3(side * 9.6f, 8.8f, -8.5f), 1.45f, ruin: true);
            Island(model, new Vector3(side * 5.0f, 11.2f, -9.5f), 0.80f, ruin: false);
            Island(model, new Vector3(side * 13.4f, 6.2f, -9.5f), 0.72f, ruin: false);
            Wall(model, new Vector3(side * 6.8f, 0f, -9f), 1.4f);
            Wall(model, new Vector3(side * 10.6f, 0f, -9f), 2.3f);
            Wall(model, new Vector3(side * 14.0f, 0f, -9f), 1.8f);
        }

        return model.Build();
    }

    private static void Wall(ModelBuilder model, Vector3 foot, float halfHeight)
    {
        model.Add(new RoundBoxShape(new Vector3(1.05f, halfHeight, 0.38f), 0.04f), foot + new Vector3(0f, halfHeight, 0f), MaterialSlot.Armor)
             .Add(new RoundBoxShape(new Vector3(1.12f, 0.14f, 0.44f), 0.02f), foot + new Vector3(0f, halfHeight * 1.92f, 0f), MaterialSlot.Trim)
             .Add(new RoundBoxShape(new Vector3(0.14f, halfHeight * 0.7f, 0.06f), 0.01f), foot + new Vector3(0f, halfHeight, 0.39f), MaterialSlot.Energy);
    }

    /// <summary>A floating bastion rock with a flat upper terrace, tapered crag underneath and optional straight tower.</summary>
    private static void Island(ModelBuilder model, Vector3 top, float size, bool ruin)
    {
        model.Add(new TaperedBoxShape(new Vector3(1.3f, 1.35f, 1.0f) * size, 0.12f, 0.08f * size),
                top + new Vector3(0f, -1.35f * size, 0f), Rotations.AboutX(180f), MaterialSlot.Stone)
             .Add(new RoundBoxShape(new Vector3(1.38f, 0.16f, 1.06f) * size, 0.06f * size),
                 top + new Vector3(0f, 0.08f * size, 0f), MaterialSlot.Hide)
             .Add(new HexPrismShape(0.18f * size, 0.35f * size),
                 top + new Vector3(0f, -2.75f * size, 0f), MaterialSlot.Crystal);
        if (ruin)
        {
            VistaKit.Tower(model, top + new Vector3(0f, 0.2f * size, 0f), 0.32f * size, 1.7f * size);
        }
    }

    private static SdfModel Near()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Stone, MaterialSlot.PlinthTrim);
        foreach (float side in new[] { -1f, 1f })
        {
            Shard(model, new Vector3(side * 14.4f, 0f, 0.6f), 8.2f);
            Pylon(model, new Vector3(side * 11.2f, 0f, 0.8f));
            VistaKit.Crystals(model, new Vector3(side * 8.4f, 0f, 1.5f), 1.25f, 7u);
        }

        return model.Build();
    }

    /// <summary>An upright faceted obsidian spar rising cleanly from the foreground edge.</summary>
    private static void Shard(ModelBuilder model, Vector3 foot, float height)
    {
        model.Add(new TaperedBoxShape(new Vector3(1.05f, height * 0.5f, 0.85f), 0.32f, 0.05f),
            foot + new Vector3(0f, height * 0.5f, 0f), MaterialSlot.Stone);
    }

    /// <summary>An upright symmetrical containment pylon holding an energy core.</summary>
    private static void Pylon(ModelBuilder model, Vector3 foot)
    {
        model.Add(new HexPrismShape(0.75f, 0.25f), foot + new Vector3(0f, 0.25f, 0f), MaterialSlot.Gunmetal)
             .Add(new RoundBoxShape(new Vector3(0.24f, 1.45f, 0.24f), 0.04f), foot + new Vector3(-0.36f, 1.7f, 0f), MaterialSlot.Plate)
             .Add(new RoundBoxShape(new Vector3(0.24f, 1.45f, 0.24f), 0.04f), foot + new Vector3(0.36f, 1.7f, 0f), MaterialSlot.Plate)
             .Add(new RoundBoxShape(new Vector3(0.65f, 0.14f, 0.3f), 0.03f), foot + new Vector3(0f, 3.18f, 0f), MaterialSlot.Trim)
             .Add(new SphereShape(0.32f), foot + new Vector3(0f, 2.15f, 0f), MaterialSlot.Energy);
    }
}
