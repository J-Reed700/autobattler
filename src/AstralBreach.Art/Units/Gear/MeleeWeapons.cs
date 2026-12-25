using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Gear;

/// <summary>Blades, polearms and hammers, authored along local +Y from the gripping hand.</summary>
public static class MeleeWeapons
{
    public static void Sword(SculptBuilder g, float bladeLength, float bladeWidth)
    {
        ArgumentNullException.ThrowIfNull(g);
        g.Add(new CylinderShape(0.024f, 0.085f, 0.006f), Vector3.Zero, MaterialSlot.Cloth)
         .Add(new RoundBoxShape(new Vector3(bladeWidth * 1.85f, 0.028f, 0.036f), 0.01f), new Vector3(0f, 0.095f, 0f), MaterialSlot.Trim)
         .Add(new RoundBoxShape(new Vector3(bladeWidth * 0.9f, bladeLength * 0.42f, 0.016f), 0.005f), new Vector3(0f, 0.12f + (bladeLength * 0.42f), 0f), MaterialSlot.Plate)
         .Add(new TaperedBoxShape(new Vector3(bladeWidth * 0.85f, bladeLength * 0.14f, 0.015f), 0.18f, 0.004f), new Vector3(0f, 0.12f + (bladeLength * 0.94f), 0f), MaterialSlot.Plate)
         .Add(new RoundBoxShape(new Vector3(bladeWidth * 0.24f, bladeLength * 0.4f, 0.02f), 0.003f), new Vector3(0f, 0.12f + (bladeLength * 0.46f), 0f), MaterialSlot.Energy)
         .Add(new SphereShape(0.034f), new Vector3(0f, -0.095f, 0f), MaterialSlot.Trim);
    }

    public static void Greatsword(SculptBuilder g)
    {
        ArgumentNullException.ThrowIfNull(g);
        g.Add(new CapsuleShape(new Vector3(0f, -0.14f, 0f), new Vector3(0f, 0.10f, 0f), 0.024f), Vector3.Zero, MaterialSlot.Cloth)
         .Add(new RoundBoxShape(new Vector3(0.15f, 0.032f, 0.042f), 0.012f), new Vector3(0f, 0.10f, 0f), MaterialSlot.Trim)
         .Add(new PolygonExtrudeShape(WeaponProfiles.Greatblade, 0.020f, 0.006f), Vector3.Zero, MaterialSlot.Plate)
         .Add(new RoundBoxShape(new Vector3(0.018f, 0.36f, 0.024f), 0.004f), new Vector3(0f, 0.56f, 0f), MaterialSlot.Energy)
         .Add(new SphereShape(0.040f), new Vector3(0f, -0.15f, 0f), MaterialSlot.Trim);
    }

    public static void TwinBlades(SculptBuilder main, SculptBuilder off)
    {
        ArgumentNullException.ThrowIfNull(main);
        ArgumentNullException.ThrowIfNull(off);
        foreach (SculptBuilder g in new[] { main, off })
        {
            g.Add(new CylinderShape(0.02f, 0.05f, 0.006f), Vector3.Zero, MaterialSlot.Cloth)
             .Add(new TaperedBoxShape(new Vector3(0.035f, 0.17f, 0.01f), 0.2f, 0.004f), new Vector3(0f, 0.22f, 0f), MaterialSlot.Energy, Rotations.AboutZ(8f))
             .Add(new RoundBoxShape(new Vector3(0.05f, 0.015f, 0.025f), 0.01f), new Vector3(0f, 0.05f, 0f), MaterialSlot.Trim);
        }
    }

    public static void Lance(SculptBuilder g, float length)
    {
        ArgumentNullException.ThrowIfNull(g);
        g.Add(new CapsuleShape(new Vector3(0f, -0.55f, 0f), new Vector3(0f, length, 0f), 0.022f), Vector3.Zero, MaterialSlot.Gunmetal)
         .Add(new OctahedronShape(new Vector3(0.06f, 0.20f, 0.025f)), new Vector3(0f, length + 0.18f, 0f), MaterialSlot.Energy)
         .Add(new RoundBoxShape(new Vector3(0.08f, 0.025f, 0.03f), 0.012f), new Vector3(0f, length - 0.01f, 0f), MaterialSlot.Trim)
         .Add(new TorusShape(0.035f, 0.012f), new Vector3(0f, 0.3f, 0f), MaterialSlot.Trim)
         .Pair(new TaperedBoxShape(new Vector3(0.02f, 0.08f, 0.01f), 0.2f, 0.004f), new Vector3(0.07f, length + 0.06f, 0f), MaterialSlot.Plate, Rotations.AboutZ(-35f));
    }

    public static void Scythe(SculptBuilder g, float length)
    {
        ArgumentNullException.ThrowIfNull(g);
        g.Add(new CapsuleShape(new Vector3(0f, -0.55f, 0f), new Vector3(0f, length, 0f), 0.022f), Vector3.Zero, MaterialSlot.Bone)
         .Add(new RoundBoxShape(new Vector3(0.05f, 0.035f, 0.035f), 0.01f), new Vector3(0f, length, 0f), MaterialSlot.Gunmetal)
         .Add(new PolygonExtrudeShape(WeaponProfiles.CurvedScythe, 0.016f, 0.006f), new Vector3(0f, length, 0f), MaterialSlot.Plate)
         .Add(new SphereShape(0.032f), new Vector3(0.46f, length - 0.14f, 0f), MaterialSlot.Energy);
    }

    public static void Hammer(SculptBuilder g, float headSize)
    {
        ArgumentNullException.ThrowIfNull(g);
        float scale = MathF.Max(headSize / 0.10f, 0.85f);
        g.Add(new CapsuleShape(new Vector3(0f, -0.14f, 0f), new Vector3(0f, 0.56f, 0f), 0.026f), Vector3.Zero, MaterialSlot.Gunmetal)
         .Add(new PolygonExtrudeShape(WeaponProfiles.WarhammerHead, 0.10f * scale, 0.018f), new Vector3(0f, 0.62f, 0f), MaterialSlot.Plate)
         .Add(new RoundBoxShape(new Vector3(0.04f, 0.11f, 0.11f * scale), 0.012f), new Vector3(0.18f, 0.62f, 0f), MaterialSlot.Trim)
         .Add(new CylinderShape(headSize * 0.45f, 0.012f, 0.004f), new Vector3(0f, 0.62f, (0.10f * scale) + 0.008f), MaterialSlot.Energy, Rotations.AboutX(90f));
    }

    public static void Gauntlet(ModelBuilder model, Vector3 hand, float size)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Add(new RoundBoxShape(new Vector3(size, size * 0.9f, size), size * 0.45f), hand, MaterialSlot.Plate)
             .Add(new RoundBoxShape(new Vector3(size * 1.05f, size * 0.25f, size * 1.05f), size * 0.2f), hand + new Vector3(0f, size * 0.7f, 0f), MaterialSlot.Trim)
             .Add(new SphereShape(size * 0.3f), hand + new Vector3(0f, 0f, size * 0.95f), MaterialSlot.Energy);
    }
}
