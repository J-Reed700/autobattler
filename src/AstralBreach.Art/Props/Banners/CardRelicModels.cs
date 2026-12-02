using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Props.Banners;

/// <summary>Symmetrical Augment and Relic dioramas: flux spire, vault reliquary, astrolabe, reactor forge and void sigil.</summary>
internal static class CardRelicModels
{
    public static void FluxCoil(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.38f, 0.075f), new Vector3(0f, 0.075f, 0f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(0.11f, 0.40f, 0.015f), new Vector3(0f, 0.50f, 0f), MaterialSlot.Crystal)
             .Add(new SphereShape(0.125f), new Vector3(0f, 0.96f, 0f), MaterialSlot.Energy)
             .AddPair(new SdfPart(new CylinderShape(0.026f, 0.36f, 0.006f),
                new Vector3(0.34f, 0.46f, 0f), Quaternion.Identity, MaterialSlot.Trim))
             .AddPair(new SdfPart(new SphereShape(0.05f), new Vector3(0.34f, 0.84f, 0f), Quaternion.Identity, MaterialSlot.Energy));
        for (int i = 0; i < 3; i++)
        {
            float y = 0.28f + (i * 0.21f);
            float r = 0.27f - (i * 0.03f);
            model.Add(new TorusShape(r, 0.034f), new Vector3(0f, y, 0f), MaterialSlot.Trim)
                 .Add(new TorusShape(r * 0.82f, 0.022f), new Vector3(0f, y + 0.06f, 0f), MaterialSlot.Energy);
        }
    }

    public static void VoidReliquary(ModelBuilder model)
    {
        Quaternion lidTilt = Rotations.AboutX(-38f);
        model.Add(new BevelBoxShape(new Vector3(0.42f, 0.16f, 0.26f), 0.03f), new Vector3(0f, 0.18f, 0f), MaterialSlot.Armor)
             .Add(new BevelBoxShape(new Vector3(0.45f, 0.035f, 0.28f), 0.01f), new Vector3(0f, 0.33f, 0f), MaterialSlot.Trim)
             .Add(new BevelBoxShape(new Vector3(0.09f, 0.10f, 0.04f), 0.01f), new Vector3(0f, 0.24f, 0.26f), MaterialSlot.Trim)
             .Add(new BevelBoxShape(new Vector3(0.43f, 0.10f, 0.26f), 0.025f), new Vector3(0f, 0.56f, -0.14f), lidTilt, MaterialSlot.Armor)
             .Add(new BevelBoxShape(new Vector3(0.45f, 0.03f, 0.27f), 0.01f), new Vector3(0f, 0.48f, -0.12f), lidTilt, MaterialSlot.Trim)
             .Add(new OctahedronShape(new Vector3(0.14f, 0.18f, 0.12f)), new Vector3(0f, 0.44f, 0.02f), MaterialSlot.Energy)
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.04f, 0.16f, 0.27f), 0.008f),
                new Vector3(0.24f, 0.18f, 0f), Quaternion.Identity, MaterialSlot.Trim))
             .AddPair(new SdfPart(new CylinderShape(0.09f, 0.055f, 0.01f),
                new Vector3(0.56f, 0.055f, 0.14f), Quaternion.Identity, MaterialSlot.Gold))
             .AddPair(new SdfPart(new OctahedronShape(new Vector3(0.07f, 0.13f, 0.07f)),
                new Vector3(0.58f, 0.18f, -0.06f), Rotations.AboutZ(-18f), MaterialSlot.Crystal));
    }

    public static void ChronoAstrolabe(ModelBuilder model)
    {
        var core = new Vector3(0f, 0.62f, 0f);
        model.Add(new HexPrismShape(0.32f, 0.06f), new Vector3(0f, 0.06f, 0f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(0.075f, 0.13f, 0.012f), new Vector3(0f, 0.19f, 0f), MaterialSlot.Trim)
             .Add(new SphereShape(0.15f), core, MaterialSlot.Energy)
             .Add(new TorusShape(0.34f, 0.030f), core, MaterialSlot.Trim)
             .Add(new TorusShape(0.46f, 0.030f), core, Rotations.AboutX(90f), MaterialSlot.Trim)
             .AddPair(new SdfPart(new SphereShape(0.055f), core + new Vector3(0.46f, 0f, 0f), Quaternion.Identity, MaterialSlot.Gold))
             .Add(new SphereShape(0.055f), core + new Vector3(0f, -0.46f, 0f), MaterialSlot.Gold)
             .Add(new OctahedronShape(new Vector3(0.075f, 0.13f, 0.075f)), core + new Vector3(0f, 0.56f, 0f), MaterialSlot.Crystal);
    }

    public static void ReactorCore(ModelBuilder model)
    {
        var center = new Vector3(0f, 0.58f, 0f);
        model.Add(new HexPrismShape(0.42f, 0.075f), new Vector3(0f, 0.075f, 0f), MaterialSlot.Armor)
             .Add(new CylinderShape(0.24f, 0.08f, 0.015f), new Vector3(0f, 0.22f, 0f), MaterialSlot.Trim)
             .Add(new SphereShape(0.24f), center, MaterialSlot.Lava)
             .Add(new TorusShape(0.38f, 0.028f), center, MaterialSlot.Energy);

        Vector3[] claw = SplineChain.SampleQuadratic(new(0.22f, 0.24f, 0f), new(0.48f, 0.56f, 0f), new(0.24f, 0.94f, 0f), 4);
        for (int seg = 0; seg < claw.Length - 1; seg++)
        {
            model.AddPair(new SdfPart(new RoundConeShape(claw[seg], claw[seg + 1], 0.068f, 0.044f),
                Vector3.Zero, Quaternion.Identity, MaterialSlot.Plate));
        }

        model.AddPair(new SdfPart(new SphereShape(0.065f), new Vector3(0.24f, 0.94f, 0f), Quaternion.Identity, MaterialSlot.Trim));
    }

    public static void ApexSigil(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.40f, 0.07f), new Vector3(0f, 0.07f, 0f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(0.26f, 0.055f, 0.012f), new Vector3(0f, 0.19f, 0f), MaterialSlot.Trim)
             .AddPair(new SdfPart(new TaperedBoxShape(new Vector3(0.08f, 0.44f, 0.075f), 0.35f, 0.014f),
                new Vector3(0.14f, 0.62f, 0f), Rotations.AboutZ(10f), MaterialSlot.Abyss))
             .Add(new OctahedronShape(new Vector3(0.11f, 0.19f, 0.07f)), new Vector3(0f, 0.72f, 0.02f), MaterialSlot.Energy)
             .Add(new TorusShape(0.46f, 0.030f), new Vector3(0f, 0.66f, -0.06f), Rotations.AboutX(90f), MaterialSlot.Trim)
             .AddPair(new SdfPart(new OctahedronShape(new Vector3(0.065f, 0.19f, 0.055f)),
                new Vector3(0.46f, 0.44f, 0f), Rotations.AboutZ(-14f), MaterialSlot.Crystal));
    }
}
