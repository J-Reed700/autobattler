using System.Numerics;
using AstralBreach.Art.Units.Gear;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>
/// A serpent coiled on the plinth and rearing toward the viewer, built as a chain of segments along a rising
/// spiral. Machine factions get banded hull segments with glowing seams; others get soft hide with bone scutes.
/// </summary>
public static class SerpentBody
{
    private const int Segments = 18;

    public static void Build(ModelBuilder model, UnitArtProfile profile)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(profile);
        float s = profile.IsBoss ? 1.3f : 0.85f;
        bool machine = profile.Faction is UnitFaction.Kinetic or UnitFaction.Forge or UnitFaction.Aegis;
        var g = new GearFrame(model, Vector3.Zero, Rotations.AboutY(-20f));
        for (int i = 1; i <= Segments; i++)
        {
            float t = i / (float)Segments;
            AddSegment(g, Spine((i - 1) / (float)Segments, s), Spine(t, s), s * Girth(t), machine, i);
        }

        AddHead(g, Spine(1f, s), Spine(0.94f, s), s, machine);
    }

    private static float Girth(float t) => 0.08f + (0.12f * MathF.Sin(MathF.PI * MathF.Min(1f, 0.15f + (t * 0.95f))));

    /// <summary>Coils once around the plinth, then rises toward the camera.</summary>
    private static Vector3 Spine(float t, float s)
    {
        float angle = (t * MathF.PI * 2.1f) - 1.2f;
        float radius = 0.5f * (1f - (0.82f * t));
        float height = 0.14f + (MathF.Pow(MathF.Max(0f, t - 0.35f) / 0.65f, 1.4f) * 1.45f);
        return new Vector3(MathF.Cos(angle) * radius, height, MathF.Sin(angle) * radius) * s;
    }

    private static void AddSegment(GearFrame g, Vector3 from, Vector3 to, float radius, bool machine, int index)
    {
        Vector3 tangent = Vector3.Normalize(to - from);
        Quaternion along = Rotations.AimY(tangent);
        g.Place(new RoundConeShape(from, to, radius * 1.03f, radius), Vector3.Zero, machine ? MaterialSlot.Armor : MaterialSlot.Hide, machine ? 0f : radius * 0.5f);
        Vector3 up = Vector3.Normalize(Vector3.Cross(Vector3.Cross(tangent, Vector3.UnitY), tangent));
        if (machine)
        {
            g.Place(new TorusShape(radius * 0.98f, radius * 0.14f), to, along, index % 3 == 0 ? MaterialSlot.Energy : MaterialSlot.Gunmetal);
        }

        if (index % 2 == 0)
        {
            var scute = new TaperedBoxShape(new Vector3(radius * 0.18f, radius * 0.5f, radius * 0.55f), 0.3f, radius * 0.08f);
            g.Place(scute, to + (up * radius * 1.05f), Quaternion.CreateFromRotationMatrix(Matrix4x4.CreateWorld(Vector3.Zero, tangent, up)), machine ? MaterialSlot.Plate : MaterialSlot.Bone);
        }
    }

    private static void AddHead(GearFrame g, Vector3 neck, Vector3 beforeNeck, float s, bool machine)
    {
        Vector3 head = neck + (new Vector3(0.04f, 0.1f, 0.2f) * s);
        MaterialSlot skull = machine ? MaterialSlot.Plate : MaterialSlot.Bone;
        g.Place(new RoundConeShape(beforeNeck, head, 0.17f * s, 0.15f * s), Vector3.Zero, machine ? MaterialSlot.Armor : MaterialSlot.Hide, 0.05f * s)
         .Place(new RoundConeShape(head, head + (new Vector3(0.04f, 0.02f, 0.34f) * s), 0.14f * s, 0.07f * s), Vector3.Zero, skull)
         .Place(new RoundConeShape(head + (new Vector3(0f, -0.12f, 0.02f) * s), head + (new Vector3(0.03f, -0.3f, 0.26f) * s), 0.09f * s, 0.045f * s), Vector3.Zero, MaterialSlot.Gunmetal)
         .Place(new SphereShape(0.085f * s), head + (new Vector3(0.02f, -0.12f, 0.16f) * s), MaterialSlot.Energy)
         .PlacePair(new SphereShape(0.035f * s), head + (new Vector3(0.1f, 0.06f, 0.17f) * s), Quaternion.Identity, MaterialSlot.Energy)
         .PlacePair(new RoundConeShape(Vector3.Zero, new Vector3(0.16f, 0.28f, -0.3f) * s, 0.05f * s, 0.008f), head + (new Vector3(0.09f, 0.1f, -0.02f) * s), Quaternion.Identity, MaterialSlot.Trim)
         .Place(new RoundConeShape(Vector3.Zero, new Vector3(0f, 0.34f, -0.24f) * s, 0.05f * s, 0.008f), head + (new Vector3(0f, 0.12f, 0f) * s), MaterialSlot.Trim)
         .PlacePair(new TaperedBoxShape(new Vector3(0.012f, 0.16f, 0.12f) * s, 0.25f, 0.005f), head + (new Vector3(0.17f, -0.02f, -0.08f) * s), Rotations.AboutZ(-55f), MaterialSlot.Plate);
    }
}
