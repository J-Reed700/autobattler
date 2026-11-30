using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>Grown emplacements: ribcage brood chrysalis hives and skull totems.</summary>
public static class OrganicStructures
{
    public static void Hive(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var s = new SculptBuilder(model)
            .Ellipsoid(new Vector3(0f, 0.22f, 0f), new Vector3(0.50f, 0.22f, 0.48f), MaterialSlot.Hide)
            .Ellipsoid(new Vector3(0f, 0.44f, 0f), new Vector3(0.36f, 0.24f, 0.36f), MaterialSlot.Plate, null, 0.08f)
            .Sphere(new Vector3(0f, 0.86f, 0f), 0.25f, MaterialSlot.Energy)
            .Crystal(new Vector3(0f, 1.24f, 0f), new Vector3(0.16f, 0.28f, 0.16f), MaterialSlot.Crystal)
            .Pair(new SphereShape(0.15f), new Vector3(0.20f, 0.72f, 0.16f), MaterialSlot.Energy, null, 0.05f);
        for (int i = 0; i < 5; i++)
        {
            float angle = (i * (MathF.PI * 2f / 5f)) + 0.3f;
            var root = new Vector3(MathF.Cos(angle) * 0.42f, 0.24f, MathF.Sin(angle) * 0.42f);
            var mid = new Vector3(MathF.Cos(angle) * 0.50f, 0.84f, MathF.Sin(angle) * 0.50f);
            var tip = new Vector3(MathF.Cos(angle) * 0.16f, 1.38f + ((i % 2) * 0.14f), MathF.Sin(angle) * 0.16f);
            s.SplineTube(root, mid, tip, 0.085f, 0.018f, MaterialSlot.Bone, 4);
        }
    }

    public static void Totem(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        StructureBody.Footing(model, 0.3f);
        var s = new SculptBuilder(model)
            .Cylinder(new Vector3(0f, 1.0f, 0f), 0.08f, 0.85f, 0.02f, MaterialSlot.Gunmetal);
        for (int i = 0; i < 3; i++)
        {
            float y = 0.62f + (i * 0.42f);
            float size = 0.17f - (i * 0.02f);
            s.Ellipsoid(new Vector3(0f, y, 0.02f), new Vector3(size, size * 0.9f, size), MaterialSlot.Bone, Rotations.AboutY(i * 20f))
             .CarveSphere(new Vector3(size * 0.4f, y, size * 0.95f), size * 0.28f)
             .CarveSphere(new Vector3(-size * 0.4f, y, size * 0.95f), size * 0.28f)
             .Pair(new SphereShape(size * 0.14f), new Vector3(size * 0.4f, y, size * 0.8f), MaterialSlot.Energy);
        }

        s.Pair(new RoundConeShape(Vector3.Zero, new Vector3(0.22f, 0.3f, -0.05f), 0.05f, 0.01f), new Vector3(0.12f, 1.55f, 0f), MaterialSlot.Bone)
         .Torus(new Vector3(0f, 1.95f, -0.08f), 0.2f, 0.02f, MaterialSlot.Energy, Rotations.AboutX(80f));
    }
}
