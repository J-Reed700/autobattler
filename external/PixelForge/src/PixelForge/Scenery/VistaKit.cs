using System.Numerics;
using PixelForge.Sky;
using PixelForge.Sdf;

namespace PixelForge.Scenery;

/// <summary>
/// Building blocks shared by the vistas. World units: the frame spans x in [-16, 16]; the ground is y = 0;
/// the far layer stands around z = -8 and the near layer around z = 1.
/// </summary>
public static class VistaKit
{
    /// <summary>The foreground ledge: a slab whose top is the ground and whose front face fills the bottom of the frame.</summary>
    public static void NearGround(ModelBuilder model, MaterialSlot top, MaterialSlot lip)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Add(new RoundBoxShape(new Vector3(19f, 2.5f, 2.6f), 0.15f), new Vector3(0f, -2.5f, 1f), top)
             .Add(new RoundBoxShape(new Vector3(19f, 0.12f, 0.12f), 0.04f), new Vector3(0f, -0.55f, 3.62f), lip);
        for (float x = -17f; x <= 17f; x += 2.6f)
        {
            model.Carve(new RoundBoxShape(new Vector3(0.06f, 0.05f, 2.8f), 0f), new Vector3(x, 0f, 1f), Quaternion.Identity)
                 .Carve(new RoundBoxShape(new Vector3(0.07f, 2f, 0.1f), 0f), new Vector3(x + 1.3f, -2.6f, 3.6f), Quaternion.Identity);
        }

        model.Carve(new RoundBoxShape(new Vector3(19f, 0.05f, 0.06f), 0f), new Vector3(0f, 0f, 2.2f), Quaternion.Identity)
             .Add(new RoundBoxShape(new Vector3(19f, 0.025f, 0.04f), 0f), new Vector3(0f, -0.04f, 2.2f), MaterialSlot.Energy);
    }

    /// <summary>The distant plain the far skyline stands on; the haze pass swallows its base.</summary>
    public static void FarPlain(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Add(new RoundBoxShape(new Vector3(26f, 1.5f, 6f), 0.3f), new Vector3(0f, -1.5f, -8f), MaterialSlot.Stone);
    }

    /// <summary>A square tower with a pyramid cap, a trim band and a lit window strip facing the viewer.</summary>
    public static void Tower(ModelBuilder model, Vector3 foot, float halfWidth, float height)
    {
        ArgumentNullException.ThrowIfNull(model);
        float half = height * 0.5f;
        model.Add(new RoundBoxShape(new Vector3(halfWidth, half, halfWidth), halfWidth * 0.08f), foot + new Vector3(0f, half, 0f), MaterialSlot.Armor)
             .Add(new TaperedBoxShape(new Vector3(halfWidth * 1.15f, halfWidth * 0.9f, halfWidth * 1.15f), 0.1f, 0.02f), foot + new Vector3(0f, height + (halfWidth * 0.9f), 0f), MaterialSlot.Plate)
             .Add(new RoundBoxShape(new Vector3(halfWidth * 1.08f, 0.1f, halfWidth * 1.08f), 0.02f), foot + new Vector3(0f, height * 0.72f, 0f), MaterialSlot.Trim)
             .Add(new RoundBoxShape(new Vector3(halfWidth * 0.18f, half * 0.6f, 0.04f), 0.01f), foot + new Vector3(0f, half, halfWidth), MaterialSlot.Energy);
    }

    /// <summary>A fluted column with a capital and base, banded with trim and a glowing conduit up its face.</summary>
    public static void Column(ModelBuilder model, Vector3 foot, float radius, float height)
    {
        ArgumentNullException.ThrowIfNull(model);
        float half = height * 0.5f;
        model.Add(new CylinderShape(radius, half, radius * 0.1f), foot + new Vector3(0f, half, 0f), MaterialSlot.Armor)
             .Add(new RoundBoxShape(new Vector3(radius * 1.45f, 0.3f, radius * 1.45f), 0.06f), foot + new Vector3(0f, 0.3f, 0f), MaterialSlot.Stone)
             .Add(new RoundBoxShape(new Vector3(radius * 1.4f, 0.25f, radius * 1.4f), 0.06f), foot + new Vector3(0f, height, 0f), MaterialSlot.Stone)
             .Add(new RoundBoxShape(new Vector3(radius * 0.16f, half * 0.8f, 0.05f), 0.02f), foot + new Vector3(0f, half, radius * 0.98f), MaterialSlot.Energy);
        for (float y = 1.6f; y < height - 0.6f; y += 2.4f)
        {
            model.Add(new TorusShape(radius * 1.02f, 0.07f), foot + new Vector3(0f, y, 0f), MaterialSlot.Trim);
        }
    }

    /// <summary>A symmetrical cluster of chunky faceted hexagonal crystals anchored in a beveled stone collar.</summary>
    public static void Crystals(ModelBuilder model, Vector3 root, float scale, uint seed)
    {
        ArgumentNullException.ThrowIfNull(model);
        _ = seed;
        model.Add(new HexPrismShape(0.65f * scale, 0.16f * scale), root + new Vector3(0f, 0.16f * scale, 0f), MaterialSlot.Stone);
        HexCrystal(model, root + new Vector3(0f, 0.14f * scale, 0f), 0.28f * scale, 1.35f * scale, Quaternion.Identity);
        foreach (float side in new[] { -1f, 1f })
        {
            HexCrystal(model, root + new Vector3(side * 0.38f * scale, 0.14f * scale, 0.08f * scale),
                0.20f * scale, 0.92f * scale, Rotations.AboutZ(-side * 22f));
            HexCrystal(model, root + new Vector3(side * 0.24f * scale, 0.12f * scale, 0.34f * scale),
                0.15f * scale, 0.62f * scale, Rotations.Euler(14f, 0f, -side * 12f));
        }
    }

    private static void HexCrystal(ModelBuilder model, Vector3 foot, float radius, float height, Quaternion tilt)
    {
        float shaft = height * 0.68f;
        Vector3 up = Vector3.Transform(Vector3.UnitY, tilt);
        model.Add(new HexPrismShape(radius, shaft * 0.5f), foot + (up * (shaft * 0.5f)), tilt, MaterialSlot.Crystal)
             .Add(new TaperedBoxShape(new Vector3(radius * 0.88f, (height - shaft) * 0.5f, radius * 0.88f), 0.1f, 0.02f),
                 foot + (up * ((shaft + height) * 0.5f)), tilt * Rotations.AboutY(30f), MaterialSlot.Crystal);
    }

    /// <summary>A heap of tumbled boulders; <paramref name="spread"/> is the heap's half-width.</summary>
    public static void Rocks(ModelBuilder model, Vector3 centre, float spread, uint seed)
    {
        ArgumentNullException.ThrowIfNull(model);
        for (int i = 0; i < 5; i++)
        {
            float size = 0.25f + (0.45f * ValueNoise.Hash(i, 5, seed));
            float x = (ValueNoise.Hash(i, 6, seed) - 0.5f) * 2f * spread;
            float z = (ValueNoise.Hash(i, 7, seed) - 0.5f) * 1.2f;
            var halfExtents = new Vector3(size, size * 0.7f, size * 0.85f);
            model.Add(new RoundBoxShape(halfExtents, size * 0.3f), centre + new Vector3(x, size * 0.45f, z), Rotations.Euler(i * 23f, i * 61f, i * 17f), MaterialSlot.Stone, 0.05f);
        }
    }
}
