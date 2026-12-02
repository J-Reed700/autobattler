using System.Numerics;
using PixelForge.Sdf;

namespace AstralBreach.Art.Props.Banners;

/// <summary>Augment and Relic dioramas: flux capacitor coil, chrono astrolabe, star-core reactor and apex sigil blade.</summary>
internal static class CardRelicModels
{
    public static void FluxCoil(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.36f, 0.08f), new Vector3(0f, 0.08f, 0f), Rotations.AboutY(30f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(0.11f, 0.42f, 0.015f), new Vector3(0f, 0.52f, 0f), MaterialSlot.Crystal)
             .Add(new SphereShape(0.12f), new Vector3(0f, 0.98f, 0f), MaterialSlot.Energy);
        for (int i = 0; i < 3; i++)
        {
            float y = 0.3f + (i * 0.22f);
            float r = 0.26f - (i * 0.03f);
            model.Add(new TorusShape(r, 0.035f), new Vector3(0f, y, 0f), MaterialSlot.Trim)
                 .Add(new TorusShape(r * 0.82f, 0.02f), new Vector3(0f, y + 0.06f, 0f), MaterialSlot.Energy);
        }
    }

    public static void ChronoAstrolabe(ModelBuilder model)
    {
        var core = new Vector3(0f, 0.62f, 0f);
        model.Add(new CylinderShape(0.28f, 0.06f, 0.02f), new Vector3(0f, 0.06f, 0f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(0.06f, 0.14f, 0.01f), new Vector3(0f, 0.2f, 0f), MaterialSlot.Gold)
             .Add(new SphereShape(0.14f), core, MaterialSlot.Energy)
             .Add(new TorusShape(0.28f, 0.028f), core, Rotations.Euler(65f, 20f, 0f), MaterialSlot.Gold)
             .Add(new TorusShape(0.39f, 0.026f), core, Rotations.Euler(-42f, 15f, 32f), MaterialSlot.Trim)
             .Add(new TorusShape(0.5f, 0.024f), core, Rotations.Euler(18f, -25f, 75f), MaterialSlot.Gold)
             .Add(new OctahedronShape(new Vector3(0.06f, 0.1f, 0.06f)), core + new Vector3(0f, 0.56f, 0f), MaterialSlot.Crystal);
    }

    public static void ReactorCore(ModelBuilder model)
    {
        var center = new Vector3(0f, 0.56f, 0f);
        model.Add(new HexPrismShape(0.4f, 0.08f), new Vector3(0f, 0.08f, 0f), Rotations.AboutY(30f), MaterialSlot.Armor)
             .Add(new SphereShape(0.26f), center, MaterialSlot.Lava)
             .Add(new TorusShape(0.37f, 0.04f), center, Rotations.Euler(50f, 0f, 20f), MaterialSlot.Plate)
             .Add(new TorusShape(0.37f, 0.04f), center, Rotations.Euler(-50f, 0f, -20f), MaterialSlot.Trim)
             .AddPair(new SdfPart(new RoundBoxShape(new Vector3(0.06f, 0.42f, 0.06f), 0.015f), new Vector3(0.42f, 0.5f, 0f), Rotations.AboutZ(10f), MaterialSlot.Gunmetal));
    }

    public static void ApexSigil(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.38f, 0.07f), new Vector3(0f, 0.07f, 0f), Rotations.AboutY(30f), MaterialSlot.Gunmetal)
             .Add(new TaperedBoxShape(new Vector3(0.18f, 0.5f, 0.09f), 0.25f, 0.018f), new Vector3(0f, 0.6f, 0f), MaterialSlot.Abyss)
             .Add(new OctahedronShape(new Vector3(0.09f, 0.15f, 0.06f)), new Vector3(0f, 0.62f, 0.08f), MaterialSlot.Energy)
             .Add(new TorusShape(0.42f, 0.032f), new Vector3(0f, 0.62f, -0.02f), Rotations.Euler(84f, 0f, 15f), MaterialSlot.Gold)
             .AddPair(new SdfPart(new OctahedronShape(new Vector3(0.05f, 0.22f, 0.04f)), new Vector3(0.3f, 0.46f, 0f), Rotations.AboutZ(-28f), MaterialSlot.Crystal));
    }
}
