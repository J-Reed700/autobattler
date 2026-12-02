using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Props.Banners;

/// <summary>Symmetrical tactical order dioramas: barrier bastions, plague censers, hourglasses, jet-packs and artillery batteries.</summary>
internal static class CardOrderModels
{
    public static void ShieldDome(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.42f, 0.07f), new Vector3(0f, 0.07f, 0f), MaterialSlot.Gunmetal)
             .Add(new BevelBoxShape(new Vector3(0.28f, 0.09f, 0.16f), 0.025f), new Vector3(0f, 0.22f, 0f), MaterialSlot.Armor)
             .Add(new HexPrismShape(0.42f, 0.028f), new Vector3(0f, 0.66f, 0.12f), Rotations.AboutX(90f), MaterialSlot.Trim)
             .Add(new HexPrismShape(0.36f, 0.036f), new Vector3(0f, 0.66f, 0.13f), Rotations.AboutX(90f), MaterialSlot.Energy)
             .Add(new OctahedronShape(new Vector3(0.12f, 0.18f, 0.06f)), new Vector3(0f, 0.66f, 0.17f), MaterialSlot.Crystal)
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.09f, 0.34f, 0.10f), 0.02f),
                new Vector3(0.50f, 0.48f, 0f), Rotations.AboutZ(12f), MaterialSlot.Plate))
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.10f, 0.04f, 0.11f), 0.01f),
                new Vector3(0.46f, 0.72f, 0f), Rotations.AboutZ(12f), MaterialSlot.Trim))
             .AddPair(new SdfPart(new SphereShape(0.065f), new Vector3(0.44f, 0.84f, 0f), Quaternion.Identity, MaterialSlot.Energy));
    }

    public static void BlightPod(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.36f, 0.08f), new Vector3(0f, 0.08f, 0f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(0.22f, 0.34f, 0.02f), new Vector3(0f, 0.52f, 0f), MaterialSlot.Energy)
             .Add(new HexPrismShape(0.30f, 0.07f), new Vector3(0f, 0.90f, 0f), MaterialSlot.Plate)
             .Add(new CylinderShape(0.15f, 0.07f, 0.02f), new Vector3(0f, 1.02f, 0f), MaterialSlot.Trim)
             .Add(new TorusShape(0.27f, 0.032f), new Vector3(0f, 0.52f, 0f), MaterialSlot.Trim)
             .AddPair(new SdfPart(new SphereShape(0.10f), new Vector3(0.46f, 0.14f, 0.08f), Quaternion.Identity, MaterialSlot.Energy))
             .AddPair(new SdfPart(new TorusShape(0.105f, 0.024f), new Vector3(0.46f, 0.10f, 0.08f), Quaternion.Identity, MaterialSlot.Armor));

        Vector3[] rib = SplineChain.SampleQuadratic(new(0.24f, 0.14f, 0.08f), new(0.40f, 0.52f, 0.12f), new(0.24f, 0.88f, 0.08f), 4);
        for (int seg = 0; seg < rib.Length - 1; seg++)
        {
            model.AddPair(new SdfPart(new RoundConeShape(rib[seg], rib[seg + 1], 0.044f, 0.036f),
                Vector3.Zero, Quaternion.Identity, MaterialSlot.Bone))
                 .AddPair(new SdfPart(new RoundConeShape(rib[seg] with { Z = -rib[seg].Z }, rib[seg + 1] with { Z = -rib[seg + 1].Z },
                    0.040f, 0.034f), Vector3.Zero, Quaternion.Identity, MaterialSlot.Bone));
        }
    }

    public static void ChronoHourglass(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.38f, 0.055f), new Vector3(0f, 0.055f, 0f), MaterialSlot.Trim)
             .Add(new HexPrismShape(0.38f, 0.055f), new Vector3(0f, 1.06f, 0f), MaterialSlot.Trim)
             .Add(new CylinderShape(0.30f, 0.035f, 0.01f), new Vector3(0f, 0.12f, 0f), MaterialSlot.Armor)
             .Add(new CylinderShape(0.30f, 0.035f, 0.01f), new Vector3(0f, 1.00f, 0f), MaterialSlot.Armor)
             .Add(new RoundConeShape(new Vector3(0f, 0.14f, 0f), new Vector3(0f, 0.54f, 0f), 0.22f, 0.045f), Vector3.Zero, MaterialSlot.Crystal)
             .Add(new RoundConeShape(new Vector3(0f, 0.98f, 0f), new Vector3(0f, 0.58f, 0f), 0.22f, 0.045f), Vector3.Zero, MaterialSlot.Crystal)
             .Add(new SphereShape(0.085f), new Vector3(0f, 0.56f, 0f), MaterialSlot.Energy)
             .Add(new TorusShape(0.46f, 0.026f), new Vector3(0f, 0.56f, 0f), MaterialSlot.Energy);

        foreach (float z in new[] { -0.18f, 0.18f })
        {
            model.AddPair(new SdfPart(new CylinderShape(0.030f, 0.45f, 0.008f),
                new Vector3(0.28f, 0.56f, z), Quaternion.Identity, MaterialSlot.Plate));
        }
    }

    public static void VectorThrusters(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.32f, 0.06f), new Vector3(0f, 0.06f, 0f), MaterialSlot.Gunmetal)
             .Add(new BevelBoxShape(new Vector3(0.20f, 0.36f, 0.14f), 0.035f), new Vector3(0f, 0.56f, 0f), MaterialSlot.Armor)
             .Add(new OctahedronShape(new Vector3(0.10f, 0.18f, 0.06f)), new Vector3(0f, 0.64f, 0.14f), MaterialSlot.Energy)
             .Add(new BevelBoxShape(new Vector3(0.16f, 0.06f, 0.16f), 0.02f), new Vector3(0f, 0.96f, 0f), MaterialSlot.Trim)
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.22f, 0.16f, 0.032f), 0.012f),
                new Vector3(0.38f, 0.74f, -0.05f), Rotations.AboutZ(-28f), MaterialSlot.Plate))
             .AddPair(new SdfPart(new CylinderShape(0.115f, 0.22f, 0.02f),
                new Vector3(0.34f, 0.54f, 0.04f), Quaternion.Identity, MaterialSlot.Plate))
             .AddPair(new SdfPart(new TorusShape(0.125f, 0.024f),
                new Vector3(0.34f, 0.70f, 0.04f), Quaternion.Identity, MaterialSlot.Trim))
             .AddPair(new SdfPart(new RoundConeShape(new Vector3(0f, 0.32f, 0f), new Vector3(0f, 0.06f, 0f), 0.09f, 0.016f),
                new Vector3(0.34f, 0f, 0.04f), Quaternion.Identity, MaterialSlot.Energy));
    }

    public static void OrbitalSalvo(ModelBuilder model)
    {
        Quaternion pitch = Rotations.AboutX(-28f);
        var turret = new Vector3(0f, 0.52f, 0f);
        model.Add(new HexPrismShape(0.42f, 0.07f), new Vector3(0f, 0.07f, 0f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(0.26f, 0.12f, 0.02f), new Vector3(0f, 0.24f, 0f), MaterialSlot.Armor)
             .Add(new BevelBoxShape(new Vector3(0.34f, 0.18f, 0.24f), 0.04f), turret, MaterialSlot.Armor)
             .Add(new BevelBoxShape(new Vector3(0.18f, 0.07f, 0.18f), 0.02f), new Vector3(0f, 0.75f, 0f), MaterialSlot.Trim)
             .Add(new SphereShape(0.085f), new Vector3(0f, 0.54f, 0.25f), MaterialSlot.Energy)
             .AddPair(new SdfPart(new CylinderShape(0.065f, 0.34f, 0.01f),
                turret + Vector3.Transform(new Vector3(0.22f, 0.36f, 0f), pitch), pitch, MaterialSlot.Gunmetal))
             .AddPair(new SdfPart(new TorusShape(0.082f, 0.018f),
                turret + Vector3.Transform(new Vector3(0.22f, 0.54f, 0f), pitch), pitch, MaterialSlot.Trim))
             .AddPair(new SdfPart(new TorusShape(0.078f, 0.016f),
                turret + Vector3.Transform(new Vector3(0.22f, 0.36f, 0f), pitch), pitch, MaterialSlot.Lava))
             .AddPair(new SdfPart(new SphereShape(0.065f),
                turret + Vector3.Transform(new Vector3(0.22f, 0.70f, 0f), pitch), pitch, MaterialSlot.Lava));
    }
}
