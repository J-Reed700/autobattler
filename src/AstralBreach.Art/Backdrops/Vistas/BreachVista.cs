using System.Numerics;
using PixelForge.Scenery;
using PixelForge.Sdf;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>Shattered ground torn loose into floating islands around the breach, with ruined walls below.</summary>
public static class BreachVista
{
    public static VistaScene Build() => new(Far(), Near());

    private static SdfModel Far()
    {
        var model = new ModelBuilder();
        VistaKit.FarPlain(model);
        Island(model, new Vector3(-9.5f, 8.6f, -8f), 1.6f, ruin: true);
        Island(model, new Vector3(-4.2f, 11.2f, -9f), 0.8f, ruin: false);
        Island(model, new Vector3(8.8f, 9.8f, -8f), 1.3f, ruin: true);
        Island(model, new Vector3(13.2f, 6.4f, -9f), 0.7f, ruin: false);
        Island(model, new Vector3(4.6f, 4.4f, -10f), 0.55f, ruin: false);
        float[] walls = [-14f, -11.2f, -6.8f, 6.4f, 10.6f, 14.2f];
        for (int i = 0; i < walls.Length; i++)
        {
            float height = 1.4f + (0.9f * (i % 3));
            model.Add(new RoundBoxShape(new Vector3(1.1f, height, 0.35f), 0.05f), new Vector3(walls[i], height, -9f), Rotations.AboutZ((i % 2 == 0 ? 1 : -1) * 4f), MaterialSlot.Armor)
                 .Carve(new RoundBoxShape(new Vector3(0.6f, 0.5f, 0.6f), 0.1f), new Vector3(walls[i] + 0.7f, height * 2f, -9f), Rotations.AboutZ(35f));
        }

        return model.Build();
    }

    /// <summary>A slab of ground ripped loose: flat top, a rocky cone hanging underneath, sometimes a ruin on top.</summary>
    private static void Island(ModelBuilder model, Vector3 top, float size, bool ruin)
    {
        model.Add(new OctahedronShape(new Vector3(1.35f, 2.3f, 1.05f) * size), top + new Vector3(0f, -0.1f * size, 0f), Rotations.Euler(0f, 25f, 6f), MaterialSlot.Stone)
             .Add(new OctahedronShape(new Vector3(0.6f, 1.2f, 0.5f) * size), top + new Vector3(0.7f * size, -0.6f * size, 0.2f), Rotations.Euler(0f, -20f, -14f), MaterialSlot.Stone)
             .Carve(new RoundBoxShape(new Vector3(2.5f, 2.5f, 2.5f) * size, 0f), top + new Vector3(0f, 2.55f * size, 0f), Quaternion.Identity)
             .Add(new RoundBoxShape(new Vector3(1.0f, 0.12f, 0.75f) * size, 0.08f * size), top + new Vector3(0f, 0.02f, 0f), Rotations.AboutY(25f), MaterialSlot.Hide, 0.06f)
             .Add(new OctahedronShape(new Vector3(0.12f, 0.3f, 0.12f) * size), top + new Vector3(0.1f * size, -2.6f * size, 0.2f), MaterialSlot.Crystal);
        if (ruin)
        {
            VistaKit.Tower(model, top + new Vector3(-0.4f * size, 0.2f * size, 0f), 0.28f * size, 1.6f * size);
        }
    }

    private static SdfModel Near()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Stone, MaterialSlot.PlinthTrim);
        Shard(model, new Vector3(-14.6f, 0f, 0.6f), 9.5f, -8f);
        Shard(model, new Vector3(-12.2f, 0f, 1.4f), 5.5f, 14f);
        Shard(model, new Vector3(14.4f, 0f, 0.8f), 7.5f, 10f);
        VistaKit.Crystals(model, new Vector3(-9.6f, 0f, 1.6f), 1.3f, 7u);
        VistaKit.Crystals(model, new Vector3(11.2f, 0f, 1.8f), 1.6f, 9u);
        VistaKit.Rocks(model, new Vector3(9f, 0f, 1.2f), 1.4f, 13u);
        Pylon(model, new Vector3(12.6f, 0f, -0.6f));
        return model.Build();
    }

    /// <summary>A tall jagged spar of rock heaved up out of the ground.</summary>
    private static void Shard(ModelBuilder model, Vector3 foot, float height, float lean)
    {
        model.Add(new TaperedBoxShape(new Vector3(1.1f, height * 0.5f, 0.9f), 0.25f, 0.06f), foot + new Vector3(0f, height * 0.45f, 0f), Rotations.Euler(0f, 30f, lean), MaterialSlot.Stone)
             .Carve(new RoundBoxShape(new Vector3(0.9f, 0.3f, 1.2f), 0f), foot + new Vector3(0.5f, height * 0.62f, 0f), Rotations.AboutZ(-30f));
    }

    /// <summary>A broken containment pylon still bleeding energy from its core.</summary>
    private static void Pylon(ModelBuilder model, Vector3 foot)
    {
        model.Add(new HexPrismShape(0.7f, 0.25f), foot + new Vector3(0f, 0.25f, 0f), MaterialSlot.Gunmetal)
             .Add(new RoundBoxShape(new Vector3(0.3f, 1.6f, 0.3f), 0.05f), foot + new Vector3(-0.35f, 1.8f, 0f), Rotations.AboutZ(6f), MaterialSlot.Plate)
             .Add(new RoundBoxShape(new Vector3(0.3f, 1.1f, 0.3f), 0.05f), foot + new Vector3(0.45f, 1.3f, 0f), Rotations.AboutZ(-14f), MaterialSlot.Plate)
             .Add(new SphereShape(0.32f), foot + new Vector3(0.05f, 2.2f, 0.1f), MaterialSlot.Energy);
    }
}
