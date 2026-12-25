using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Gear;

/// <summary>Staves, orbs and shields.</summary>
public static class ArcaneGear
{
    public static void Staff(SculptBuilder g, float length, uint seed)
    {
        ArgumentNullException.ThrowIfNull(g);
        g.Add(new RoundConeShape(new Vector3(0f, -0.6f, 0f), new Vector3(0f, length, 0f), 0.018f, 0.026f), Vector3.Zero, MaterialSlot.Gunmetal);
        Vector3 head = new(0f, length + 0.14f, 0f);
        if ((seed & 1u) == 0)
        {
            g.Add(new OctahedronShape(new Vector3(0.06f, 0.11f, 0.06f)), head, MaterialSlot.Crystal)
             .Pair(new RoundConeShape(Vector3.Zero, new Vector3(0.02f, 0.2f, 0f), 0.025f, 0.006f), new Vector3(0.06f, length - 0.04f, 0f), MaterialSlot.Trim, Rotations.AboutZ(-12f));
        }
        else
        {
            g.Add(new SphereShape(0.065f), head, MaterialSlot.Energy)
             .Add(new TorusShape(0.11f, 0.014f), head, MaterialSlot.Trim, Rotations.AboutX(70f))
             .Add(new TorusShape(0.09f, 0.012f), head, MaterialSlot.Trim, Rotations.AboutZ(60f));
        }

        g.Add(new TorusShape(0.04f, 0.014f), new Vector3(0f, length - 0.06f, 0f), MaterialSlot.Trim);
    }

    public static void Orb(ModelBuilder model, Vector3 palm)
    {
        ArgumentNullException.ThrowIfNull(model);
        Vector3 center = palm + new Vector3(0f, 0.16f, 0.02f);
        model.Add(new SphereShape(0.07f), center, MaterialSlot.Energy)
             .Add(new TorusShape(0.11f, 0.012f), center, Rotations.Euler(65f, 0f, 25f), MaterialSlot.Trim);
    }

    /// <summary>A kite shield on its forearm frame (+Z its face, +Y its point-up axis), with a metal rim and a glowing sigil.</summary>
    public static void Shield(SculptBuilder g, float size)
    {
        ArgumentNullException.ThrowIfNull(g);
        g.Add(new TaperedBoxShape(new Vector3(size * 0.55f, size, 0.035f), 1.25f, 0.03f), new Vector3(0f, 0f, 0f), MaterialSlot.Armor)
         .Add(new TaperedBoxShape(new Vector3(size * 0.62f, size * 1.06f, 0.025f), 1.22f, 0.03f), new Vector3(0f, 0f, -0.02f), MaterialSlot.Trim)
         .Add(new RoundBoxShape(new Vector3(size * 0.1f, size * 0.62f, 0.02f), 0.01f), new Vector3(0f, 0.02f, 0.035f), MaterialSlot.Plate)
         .Add(new OctahedronShape(new Vector3(size * 0.2f, size * 0.26f, 0.03f)), new Vector3(0f, size * 0.2f, 0.045f), MaterialSlot.Energy);
    }

    /// <summary>A hexagonal hard-light barrier projected from an emitter on the forearm, faced along the frame's +Z.</summary>
    public static void EnergyBarrier(SculptBuilder g, float size)
    {
        ArgumentNullException.ThrowIfNull(g);
        Quaternion flat = Rotations.AboutX(90f) * Rotations.AboutY(30f);
        g.Add(new HexPrismShape(size, 0.012f), Vector3.Zero, MaterialSlot.Crystal, flat)
         .Add(new HexPrismShape(size * 0.35f, 0.02f), Vector3.Zero, MaterialSlot.Energy, flat)
         .Add(new RoundBoxShape(new Vector3(0.05f, 0.08f, 0.03f), 0.015f), new Vector3(0f, 0f, -0.05f), MaterialSlot.Gunmetal);
    }
}
