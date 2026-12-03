using System.Numerics;
using PixelForge.Scenery;
using PixelForge.Sdf;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>
/// A symmetrical astral foundry citadel between clean twin volcanoes. The spire act shows heavy symmetrical gantry
/// pillars and slag basins; the camp shows symmetrical iron braziers alongside anvil and supply crates.
/// </summary>
public static class ForgeVista
{
    public static VistaScene Spire() => new(Far(), SpireNear());

    public static VistaScene Camp() => new(Far(), CampNear());

    private static SdfModel Far()
    {
        var model = new ModelBuilder();
        VistaKit.FarPlain(model);
        foreach (float side in new[] { -1f, 1f })
        {
            Volcano(model, new Vector3(side * 12.8f, 0f, -11.5f), 4.8f, 6.6f);
            Smokestack(model, new Vector3(side * 4.2f, 0f, -8.5f), 6.2f);
            model.Add(new RoundBoxShape(new Vector3(1.6f, 1.2f, 1.5f), 0.08f),
                new Vector3(side * 3.0f, 1.2f, -8.5f), MaterialSlot.Gunmetal);
        }

        var foundry = new Vector3(0f, 0f, -8.5f);
        model.Add(new HexPrismShape(2.4f, 1.4f), foundry + new Vector3(0f, 1.4f, 0f), MaterialSlot.Gunmetal)
             .Add(new HexPrismShape(1.5f, 1.9f), foundry + new Vector3(0f, 4.7f, 0f), MaterialSlot.Plate)
             .Add(new TaperedBoxShape(new Vector3(1.1f, 1.3f, 1.1f), 0.45f, 0.04f), foundry + new Vector3(0f, 7.9f, 0f), MaterialSlot.Gunmetal)
             .Add(new RoundBoxShape(new Vector3(1.8f, 0.14f, 1.8f), 0.03f), foundry + new Vector3(0f, 2.85f, 0f), MaterialSlot.Trim)
             .Add(new RoundBoxShape(new Vector3(0.95f, 0.55f, 0.08f), 0.02f), foundry + new Vector3(0f, 1.2f, 2.2f), MaterialSlot.Lava)
             .Add(new RoundBoxShape(new Vector3(11.5f, 0.06f, 0.35f), 0.04f), new Vector3(0f, 0.02f, -5.2f), MaterialSlot.Lava);
        return model.Build();
    }

    private static void Volcano(ModelBuilder model, Vector3 foot, float radius, float height)
    {
        model.Add(new TaperedBoxShape(new Vector3(radius, height * 0.5f, radius * 0.6f), 0.20f, 0.18f),
                foot + new Vector3(0f, height * 0.5f, 0f), MaterialSlot.Stone, 0.25f)
             .Add(new CylinderShape(radius * 0.21f, 0.12f, 0.03f),
                 foot + new Vector3(0f, height + 0.05f, 0f), MaterialSlot.Lava);
    }

    private static void Smokestack(ModelBuilder model, Vector3 foot, float height)
    {
        model.Add(new CylinderShape(0.58f, height * 0.5f, 0.04f), foot + new Vector3(0f, height * 0.5f, 0f), MaterialSlot.Gunmetal)
             .Add(new TorusShape(0.62f, 0.09f), foot + new Vector3(0f, height * 0.68f, 0f), MaterialSlot.Trim)
             .Add(new TorusShape(0.52f, 0.12f), foot + new Vector3(0f, height, 0f), MaterialSlot.Lava);
    }

    private static SdfModel SpireNear()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Stone, MaterialSlot.Lava);
        foreach (float side in new[] { -1f, 1f })
        {
            model.Add(new RoundBoxShape(new Vector3(0.75f, 4.6f, 0.75f), 0.06f), new Vector3(side * 14.0f, 4.6f, 0.2f), MaterialSlot.Gunmetal)
                 .Add(new RoundBoxShape(new Vector3(0.88f, 0.16f, 0.88f), 0.03f), new Vector3(side * 14.0f, 5.4f, 0.2f), MaterialSlot.Trim)
                 .Add(new RoundBoxShape(new Vector3(1.8f, 0.36f, 0.45f), 0.04f), new Vector3(side * 12.6f, 4.6f, 0.2f), MaterialSlot.Plate)
                 .Add(new RoundBoxShape(new Vector3(0.32f, 2.3f, 0.32f), 0.03f), new Vector3(side * 11.2f, 2.3f, 0.2f), MaterialSlot.Gunmetal)
                 .Add(new CylinderShape(1.1f, 0.28f, 0.04f), new Vector3(side * 9.0f, 0.28f, 1.4f), MaterialSlot.Gunmetal)
                 .Add(new CylinderShape(0.9f, 0.12f, 0.02f), new Vector3(side * 9.0f, 0.56f, 1.4f), MaterialSlot.Lava);
        }

        return model.Build();
    }

    private static SdfModel CampNear()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Stone, MaterialSlot.Lava);
        foreach (float side in new[] { -1f, 1f })
        {
            var brazier = new Vector3(side * 13.4f, 0f, 1.0f);
            model.Add(new RoundConeShape(Vector3.Zero, new Vector3(0f, 1.4f, 0f), 0.55f, 1.05f), brazier, MaterialSlot.Gunmetal)
                 .Add(new TorusShape(1.06f, 0.12f), brazier + new Vector3(0f, 1.50f, 0f), MaterialSlot.Trim)
                 .Add(new EllipsoidShape(new Vector3(0.86f, 0.62f, 0.86f)), brazier + new Vector3(0f, 1.86f, 0f), MaterialSlot.Lava)
                 .Add(new TaperedBoxShape(new Vector3(0.45f, 0.55f, 0.45f), 0.1f, 0.04f), brazier + new Vector3(0f, 2.55f, 0f), MaterialSlot.Lava);
        }

        Anvil(model, new Vector3(-9.6f, 0f, 1.4f));
        Crate(model, new Vector3(9.6f, 0f, 1.2f), 0.95f);
        Crate(model, new Vector3(9.6f, 1.9f, 1.2f), 0.65f);
        return model.Build();
    }

    private static void Anvil(ModelBuilder model, Vector3 foot)
    {
        model.Add(new CylinderShape(0.8f, 0.6f, 0.06f), foot + new Vector3(0f, 0.6f, 0f), MaterialSlot.Wood)
             .Add(new TaperedBoxShape(new Vector3(0.45f, 0.35f, 0.35f), 0.6f, 0.03f), foot + new Vector3(0f, 1.5f, 0f), MaterialSlot.Gunmetal)
             .Add(new RoundBoxShape(new Vector3(1.1f, 0.22f, 0.42f), 0.04f), foot + new Vector3(0.1f, 2.05f, 0f), MaterialSlot.Gunmetal)
             .Add(new RoundConeShape(new Vector3(1.1f, 0f, 0f), new Vector3(1.75f, 0.08f, 0f), 0.2f, 0.04f), foot + new Vector3(0.1f, 2.1f, 0f), MaterialSlot.Gunmetal)
             .Add(new RoundBoxShape(new Vector3(0.5f, 0.05f, 0.2f), 0.02f), foot + new Vector3(-0.2f, 2.3f, 0f), MaterialSlot.Lava);
    }

    private static void Crate(ModelBuilder model, Vector3 foot, float size)
    {
        model.Add(new RoundBoxShape(new Vector3(size, size, size), size * 0.06f), foot + new Vector3(0f, size, 0f), MaterialSlot.Wood)
             .Add(new RoundBoxShape(new Vector3(size * 1.03f, size * 0.14f, size * 1.03f), 0.02f), foot + new Vector3(0f, size, 0f), MaterialSlot.Trim);
    }
}
