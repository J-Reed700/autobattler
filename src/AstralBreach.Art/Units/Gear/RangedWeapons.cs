using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Gear;

/// <summary>Guns, authored along local +Y from the trigger hand.</summary>
public static class RangedWeapons
{
    public static void Rifle(SculptBuilder g, float length)
    {
        ArgumentNullException.ThrowIfNull(g);
        float extra = MathF.Max(0f, length - 0.35f);
        g.Add(new PolygonExtrudeShape(WeaponProfiles.SciFiRifle, 0.032f, 0.008f), Vector3.Zero, MaterialSlot.Gunmetal)
         .Add(new RoundBoxShape(new Vector3(0.032f, 0.10f, 0.038f), 0.01f), new Vector3(0.01f, -0.17f, 0f), MaterialSlot.Armor)
         .Add(new CylinderShape(0.020f, 0.12f + (extra * 0.5f), 0.006f), new Vector3(0.005f, 0.54f + (extra * 0.5f), 0f), MaterialSlot.Plate)
         .Add(new RoundBoxShape(new Vector3(0.028f, 0.09f, 0.036f), 0.008f), new Vector3(0.095f, 0.22f, 0f), MaterialSlot.Plate)
         .Add(new SphereShape(0.022f), new Vector3(0.105f, 0.31f, 0f), MaterialSlot.Energy)
         .Add(new RoundBoxShape(new Vector3(0.038f, 0.055f, 0.036f), 0.008f), new Vector3(-0.07f, 0.03f, 0f), MaterialSlot.Trim);
    }

    public static void Railgun(SculptBuilder g)
    {
        ArgumentNullException.ThrowIfNull(g);
        Rifle(g, 0.26f);
        var rail = new RoundBoxShape(new Vector3(0.024f, 0.32f, 0.014f), 0.006f);
        g.Add(rail, new Vector3(0.035f, 0.58f, 0.034f), MaterialSlot.Plate)
         .Add(rail, new Vector3(0.035f, 0.58f, -0.034f), MaterialSlot.Plate);
        for (int i = 0; i < 3; i++)
        {
            g.Add(new TorusShape(0.048f, 0.012f), new Vector3(0.005f, 0.42f + (i * 0.14f), 0f), MaterialSlot.Energy);
        }

        g.Add(new SphereShape(0.034f), new Vector3(0.005f, 0.92f, 0f), MaterialSlot.Energy);
    }

    public static void Carbine(SculptBuilder g)
    {
        ArgumentNullException.ThrowIfNull(g);
        Rifle(g, 0.20f);
        g.Add(new RoundBoxShape(new Vector3(0.03f, 0.05f, 0.06f), 0.01f), new Vector3(0f, 0.12f, -0.10f), MaterialSlot.Gunmetal)
         .Add(new CylinderShape(0.035f, 0.05f, 0.01f), new Vector3(0f, 0.30f, 0.04f), MaterialSlot.Armor);
    }

    /// <summary>A shoulder-mounted cannon: drum, barrel and a glowing muzzle, aimed forward over the shoulder.</summary>
    public static void ShoulderCannon(SculptBuilder g, float calibre)
    {
        ArgumentNullException.ThrowIfNull(g);
        g.Add(new RoundBoxShape(new Vector3(calibre * 1.3f, calibre * 1.4f, calibre * 1.2f), 0.03f), new Vector3(0f, 0f, 0f), MaterialSlot.Armor)
         .Add(new CylinderShape(calibre * 0.75f, 0.24f, 0.015f), new Vector3(0f, 0.30f, 0f), MaterialSlot.Gunmetal)
         .Add(new TorusShape(calibre * 0.85f, 0.018f), new Vector3(0f, 0.16f, 0f), MaterialSlot.Trim)
         .Add(new TorusShape(calibre * 0.85f, 0.018f), new Vector3(0f, 0.50f, 0f), MaterialSlot.Trim)
         .Add(new CylinderShape(calibre * 0.5f, 0.02f, 0.005f), new Vector3(0f, 0.545f, 0f), MaterialSlot.Energy)
         .Add(new RoundBoxShape(new Vector3(0.02f, calibre, calibre * 0.6f), 0.01f), new Vector3(calibre * 1.35f, 0f, 0f), MaterialSlot.Energy);
    }
}
