using System.Numerics;
using PixelForge.Scenery;
using PixelForge.Sdf;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>
/// A foundry spire between volcanoes, smokestacks glowing at the throat. The spire act shows slag and pipework
/// up close; the camp shows a brazier, an anvil and supply crates.
/// </summary>
public static class ForgeVista
{
    public static VistaScene Spire() => new(Far(), SpireNear());

    public static VistaScene Camp() => new(Far(), CampNear());

    private static SdfModel Far()
    {
        var model = new ModelBuilder();
        VistaKit.FarPlain(model);
        Volcano(model, new Vector3(-12.5f, 0f, -11f), 5.5f, 7.5f);
        Volcano(model, new Vector3(13f, 0f, -12f), 4.5f, 5.5f);
        var foundry = new Vector3(-4.5f, 0f, -8f);
        model.Add(new HexPrismShape(2.4f, 1.4f), foundry + new Vector3(0f, 1.4f, 0f), MaterialSlot.Gunmetal)
             .Add(new HexPrismShape(1.6f, 2.6f), foundry + new Vector3(0f, 5.4f, 0f), MaterialSlot.Plate)
             .Add(new TaperedBoxShape(new Vector3(1.1f, 2.2f, 1.1f), 0.35f, 0.04f), foundry + new Vector3(0f, 10.2f, 0f), Rotations.AboutY(30f), MaterialSlot.Gunmetal)
             .Add(new RoundBoxShape(new Vector3(1.7f, 0.12f, 1.7f), 0.03f), foundry + new Vector3(0f, 2.9f, 0f), MaterialSlot.Trim)
             .Add(new RoundBoxShape(new Vector3(0.9f, 0.5f, 0.05f), 0.02f), foundry + new Vector3(0f, 1.2f, 2.1f), MaterialSlot.Lava);
        for (int i = 0; i < 3; i++)
        {
            Smokestack(model, new Vector3(3f + (i * 2.4f), 0f, -9f + (i * 0.5f)), 4.5f + (1.6f * (i % 2)));
        }

        model.Add(new RoundBoxShape(new Vector3(9f, 0.06f, 0.35f), 0.05f), new Vector3(2f, 0.02f, -5.2f), Rotations.AboutY(-6f), MaterialSlot.Lava);
        return model.Build();
    }

    private static void Volcano(ModelBuilder model, Vector3 foot, float radius, float height)
    {
        model.Add(new TaperedBoxShape(new Vector3(radius, height * 0.5f, radius * 0.6f), 0.18f, 0.2f), foot + new Vector3(0f, height * 0.5f, 0f), MaterialSlot.Stone, 0.3f)
             .Add(new CylinderShape(radius * 0.13f, 0.08f, 0f), foot + new Vector3(0f, height + 0.02f, 0f), MaterialSlot.Lava)
             .Add(new CapsuleShape(Vector3.Zero, new Vector3(0.5f, -height * 0.45f, 0f), 0.09f), foot + new Vector3(0.2f, height, radius * 0.25f), MaterialSlot.Lava);
    }

    private static void Smokestack(ModelBuilder model, Vector3 foot, float height)
    {
        model.Add(new CylinderShape(0.55f, height * 0.5f, 0.04f), foot + new Vector3(0f, height * 0.5f, 0f), MaterialSlot.Gunmetal)
             .Add(new TorusShape(0.58f, 0.08f), foot + new Vector3(0f, height * 0.7f, 0f), MaterialSlot.Trim)
             .Add(new TorusShape(0.5f, 0.12f), foot + new Vector3(0f, height, 0f), MaterialSlot.Lava);
    }

    private static SdfModel SpireNear()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Stone, MaterialSlot.Lava);
        VistaKit.Rocks(model, new Vector3(-13f, 0f, 1f), 2.4f, 17u);
        VistaKit.Rocks(model, new Vector3(12.5f, 0f, 1.4f), 2f, 19u);
        model.Add(new CylinderShape(1.4f, 0.04f, 0f), new Vector3(-8.6f, 0.01f, 1.8f), MaterialSlot.Lava)
             .Add(new CapsuleShape(new Vector3(-6f, 0f, 0f), new Vector3(6f, 0f, 0f), 0.7f), new Vector3(15f, 3.6f, -0.4f), Rotations.AboutZ(-12f), MaterialSlot.Gunmetal);
        for (int i = 0; i < 4; i++)
        {
            model.Add(new TorusShape(0.72f, 0.1f), new Vector3(10.6f + (i * 1.6f), 4.5f - (i * 0.34f), -0.4f), Rotations.AboutZ(78f), MaterialSlot.Trim);
        }

        model.Add(new RoundBoxShape(new Vector3(0.35f, 2.2f, 0.35f), 0.04f), new Vector3(10.8f, 2.2f, -0.4f), MaterialSlot.Gunmetal);
        return model.Build();
    }

    private static SdfModel CampNear()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Stone, MaterialSlot.Lava);
        var brazier = new Vector3(-12f, 0f, 1.2f);
        model.Add(new RoundConeShape(Vector3.Zero, new Vector3(0f, 1.5f, 0f), 0.45f, 1.1f), brazier, MaterialSlot.Gunmetal)
             .Carve(new CylinderShape(0.95f, 0.6f, 0f), brazier + new Vector3(0f, 2.6f, 0f), Quaternion.Identity)
             .Add(new TorusShape(1.08f, 0.12f), brazier + new Vector3(0f, 1.95f, 0f), MaterialSlot.Trim)
             .Add(new EllipsoidShape(new Vector3(0.9f, 0.35f, 0.9f)), brazier + new Vector3(0f, 1.95f, 0f), MaterialSlot.Lava);
        for (int i = 0; i < 3; i++)
        {
            var root = brazier + new Vector3((i - 1) * 0.42f, 2.1f, 0.1f * i);
            model.Add(new RoundConeShape(Vector3.Zero, new Vector3((i - 1) * 0.2f, 1.1f + (0.5f * (i % 2)), 0f), 0.34f, 0.04f), root, MaterialSlot.Lava);
        }

        Anvil(model, new Vector3(10.4f, 0f, 1.4f));
        Crate(model, new Vector3(13.8f, 0f, 0.6f), 1f, 10f);
        Crate(model, new Vector3(13.6f, 2f, 0.7f), 0.7f, -14f);
        Crate(model, new Vector3(-9.2f, 0f, 0.4f), 0.75f, 25f);
        VistaKit.Rocks(model, new Vector3(-14.6f, 0f, 1.6f), 1.2f, 23u);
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

    private static void Crate(ModelBuilder model, Vector3 foot, float size, float yaw)
    {
        model.Add(new RoundBoxShape(new Vector3(size, size, size), size * 0.06f), foot + new Vector3(0f, size, 0f), Rotations.AboutY(yaw), MaterialSlot.Wood)
             .Add(new RoundBoxShape(new Vector3(size * 1.03f, size * 0.12f, size * 1.03f), 0.02f), foot + new Vector3(0f, size, 0f), Rotations.AboutY(yaw), MaterialSlot.Trim);
    }
}
