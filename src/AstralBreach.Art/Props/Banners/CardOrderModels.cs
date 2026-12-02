using System.Numerics;
using AstralBreach.Art.Units.Gear;
using PixelForge.Sdf;

namespace AstralBreach.Art.Props.Banners;

/// <summary>Tactical order dioramas: faceted barrier projectors, bio-canisters, hourglasses, jet-packs and rail turrets.</summary>
internal static class CardOrderModels
{
    public static void ShieldDome(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.34f, 0.07f), new Vector3(0f, 0.07f, 0f), Rotations.AboutY(30f), MaterialSlot.Gunmetal)
             .Add(new BevelBoxShape(new Vector3(0.18f, 0.08f, 0.12f), 0.03f), new Vector3(0f, 0.22f, 0f), MaterialSlot.Armor)
             .Add(new OctahedronShape(new Vector3(0.14f, 0.22f, 0.14f)), new Vector3(0f, 0.64f, 0.28f), MaterialSlot.Energy);
        ArcaneGear.EnergyBarrier(new GearFrame(model, new Vector3(-0.01f, 0.68f, 0.32f), Rotations.AboutY(-28f)), 0.48f);
        model.AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.07f, 0.34f, 0.08f), 0.02f), new Vector3(0.44f, 0.46f, 0f), Rotations.AboutZ(16f), MaterialSlot.Plate))
             .AddPair(new SdfPart(new SphereShape(0.055f), new Vector3(0.36f, 0.80f, 0f), Quaternion.Identity, MaterialSlot.Energy));
    }

    public static void BlightPod(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.32f, 0.08f), new Vector3(0f, 0.08f, 0f), Rotations.AboutY(30f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(0.22f, 0.34f, 0.02f), new Vector3(0f, 0.52f, 0f), MaterialSlot.Energy)
             .Add(new HexPrismShape(0.30f, 0.07f), new Vector3(0f, 0.90f, 0f), Rotations.AboutY(30f), MaterialSlot.Plate)
             .Add(new CylinderShape(0.14f, 0.08f, 0.02f), new Vector3(0f, 1.02f, 0f), MaterialSlot.Trim)
             .Add(new TorusShape(0.28f, 0.03f), new Vector3(0f, 0.52f, 0f), MaterialSlot.Trim)
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.045f, 0.38f, 0.06f), 0.015f), new Vector3(0.28f, 0.52f, 0f), Quaternion.Identity, MaterialSlot.Armor))
             .AddPair(new SdfPart(new CapsuleShape(Vector3.Zero, new Vector3(0.12f, 0.24f, 0f), 0.04f), new Vector3(0.28f, 0.14f, 0.14f), Quaternion.Identity, MaterialSlot.Bone))
             .AddPair(new SdfPart(new SphereShape(0.055f), new Vector3(0.40f, 0.38f, 0.14f), Quaternion.Identity, MaterialSlot.Energy));
    }

    public static void ChronoHourglass(ModelBuilder model)
    {
        Quaternion tilt = Rotations.AboutZ(-12f);
        var g = new GearFrame(model, new Vector3(0f, 0.62f, 0f), tilt);
        g.Place(new CylinderShape(0.34f, 0.04f, 0.015f), new Vector3(0f, -0.5f, 0f), MaterialSlot.Trim)
         .Place(new CylinderShape(0.34f, 0.04f, 0.015f), new Vector3(0f, 0.5f, 0f), MaterialSlot.Trim)
         .PlacePair(new CapsuleShape(new Vector3(0f, -0.48f, 0f), new Vector3(0f, 0.48f, 0f), 0.025f), new Vector3(0.27f, 0f, 0f), Quaternion.Identity, MaterialSlot.Plate)
         .Place(new RoundConeShape(new Vector3(0f, -0.44f, 0f), new Vector3(0f, -0.02f, 0f), 0.22f, 0.04f), Vector3.Zero, MaterialSlot.Crystal)
         .Place(new RoundConeShape(new Vector3(0f, 0.44f, 0f), new Vector3(0f, 0.02f, 0f), 0.22f, 0.04f), Vector3.Zero, MaterialSlot.Crystal)
         .Place(new SphereShape(0.08f), Vector3.Zero, MaterialSlot.Energy)
         .Place(new TorusShape(0.48f, 0.022f), Vector3.Zero, Rotations.Euler(68f, 0f, 22f), MaterialSlot.Energy);
    }

    public static void VectorThrusters(ModelBuilder model)
    {
        model.Add(new CylinderShape(0.26f, 0.07f, 0.02f), new Vector3(0f, 0.07f, 0f), MaterialSlot.Gunmetal)
             .Add(new BevelBoxShape(new Vector3(0.18f, 0.40f, 0.13f), 0.04f), new Vector3(0f, 0.56f, 0f), MaterialSlot.Armor)
             .Add(new OctahedronShape(new Vector3(0.09f, 0.16f, 0.06f)), new Vector3(0f, 0.68f, 0.14f), MaterialSlot.Energy)
             .Add(new BevelBoxShape(new Vector3(0.14f, 0.06f, 0.16f), 0.02f), new Vector3(0f, 1.00f, 0f), MaterialSlot.Trim)
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.16f, 0.20f, 0.03f), 0.015f), new Vector3(0.36f, 0.80f, -0.06f), Rotations.AboutZ(-30f), MaterialSlot.Plate));
        for (int side = -1; side <= 1; side += 2)
        {
            GearFrame pod = GearFrame.Aimed(model, new Vector3(side * 0.34f, 0.56f, 0.05f), new Vector3(side * 0.34f, 0.88f, 0.22f));
            pod.Place(new CylinderShape(0.1f, 0.22f, 0.02f), Vector3.Zero, MaterialSlot.Plate)
               .Place(new TorusShape(0.11f, 0.022f), new Vector3(0f, 0.15f, 0f), MaterialSlot.Trim)
               .Place(new RoundConeShape(new Vector3(0f, -0.22f, 0f), new Vector3(0f, -0.52f, 0f), 0.08f, 0.015f), Vector3.Zero, MaterialSlot.Energy);
        }
    }

    public static void OrbitalSalvo(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.38f, 0.07f), new Vector3(0f, 0.07f, 0f), Rotations.AboutY(30f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(0.16f, 0.20f, 0.02f), new Vector3(0f, 0.28f, 0f), MaterialSlot.Gunmetal)
             .Add(new BevelBoxShape(new Vector3(0.30f, 0.18f, 0.26f), 0.05f), new Vector3(-0.08f, 0.60f, -0.04f), Rotations.AboutY(24f), MaterialSlot.Armor)
             .Add(new BevelBoxShape(new Vector3(0.20f, 0.07f, 0.16f), 0.02f), new Vector3(-0.10f, 0.83f, -0.06f), Rotations.AboutY(24f), MaterialSlot.Trim);
        GearFrame barrel = GearFrame.Aimed(model, new Vector3(0.02f, 0.62f, 0.04f), new Vector3(0.88f, 0.44f, 0.24f));
        barrel.PlacePair(new CylinderShape(0.054f, 0.44f, 0.01f), new Vector3(0.12f, 0.34f, 0f), Quaternion.Identity, MaterialSlot.Gunmetal)
              .PlacePair(new TorusShape(0.068f, 0.016f), new Vector3(0.12f, 0.62f, 0f), Quaternion.Identity, MaterialSlot.Trim)
              .PlacePair(new SphereShape(0.052f), new Vector3(0.12f, 0.78f, 0f), Quaternion.Identity, MaterialSlot.Energy);
    }
}
