using System.Numerics;
using PixelForge.Scenery;
using PixelForge.Sdf;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>A domed bazaar skyline with trade barges moored in the air, seen from between two stalls.</summary>
public static class MarketVista
{
    public static VistaScene Build() => new(Far(), Near());

    private static SdfModel Far()
    {
        var model = new ModelBuilder();
        VistaKit.FarPlain(model);
        Dome(model, new Vector3(-11.5f, 0f, -9f), 1.9f, 3.2f);
        Dome(model, new Vector3(-6.2f, 0f, -10f), 1.3f, 2.2f);
        Dome(model, new Vector3(9.6f, 0f, -9f), 2.2f, 2.6f);
        Minaret(model, new Vector3(-14.4f, 0f, -9f), 7.5f);
        Minaret(model, new Vector3(-8.6f, 0f, -8f), 5.4f);
        Minaret(model, new Vector3(13.6f, 0f, -9f), 8.2f);
        Barge(model, new Vector3(-3.5f, 9.8f, -9f), 1f);
        Barge(model, new Vector3(3.2f, 5.6f, -8f), 1.3f);
        return model.Build();
    }

    private static void Dome(ModelBuilder model, Vector3 foot, float radius, float drum)
    {
        model.Add(new CylinderShape(radius, drum * 0.5f, 0.04f), foot + new Vector3(0f, drum * 0.5f, 0f), MaterialSlot.Armor)
             .Add(new SphereShape(radius * 0.95f), foot + new Vector3(0f, drum, 0f), MaterialSlot.Plate)
             .Add(new TorusShape(radius * 1.02f, 0.08f), foot + new Vector3(0f, drum, 0f), MaterialSlot.Trim)
             .Add(new RoundConeShape(Vector3.Zero, new Vector3(0f, 0.9f, 0f), 0.14f, 0.02f), foot + new Vector3(0f, drum + (radius * 0.9f), 0f), MaterialSlot.Gold);
    }

    private static void Minaret(ModelBuilder model, Vector3 foot, float height)
    {
        model.Add(new CylinderShape(0.38f, height * 0.5f, 0.03f), foot + new Vector3(0f, height * 0.5f, 0f), MaterialSlot.Armor)
             .Add(new CylinderShape(0.6f, 0.12f, 0.03f), foot + new Vector3(0f, height * 0.78f, 0f), MaterialSlot.Trim)
             .Add(new SphereShape(0.42f), foot + new Vector3(0f, height + 0.25f, 0f), MaterialSlot.Plate)
             .Add(new SphereShape(0.14f), foot + new Vector3(0f, height + 0.8f, 0f), MaterialSlot.Energy);
    }

    /// <summary>A hull with a deck house, a slanted sail and a lantern hanging from the stern.</summary>
    private static void Barge(ModelBuilder model, Vector3 centre, float size)
    {
        model.Add(new EllipsoidShape(new Vector3(2f, 0.6f, 0.7f) * size), centre, MaterialSlot.Wood)
             .Carve(new RoundBoxShape(new Vector3(2.2f, 0.5f, 1f) * size, 0f), centre + new Vector3(0f, 0.45f * size, 0f), Quaternion.Identity)
             .Add(new RoundBoxShape(new Vector3(0.6f, 0.35f, 0.45f) * size, 0.04f), centre + new Vector3(-0.5f * size, 0.3f * size, 0f), MaterialSlot.Cloth)
             .Add(new CylinderShape(0.05f * size, 1.1f * size, 0f), centre + new Vector3(0.4f * size, 1.1f * size, 0f), MaterialSlot.Wood)
             .Add(new TaperedBoxShape(new Vector3(0.7f, 0.8f, 0.02f) * size, 0.3f, 0f), centre + new Vector3(0.85f * size, 1.25f * size, 0f), Rotations.AboutZ(-8f), MaterialSlot.Cloth)
             .Add(new SphereShape(0.16f * size), centre + new Vector3(-1.9f * size, -0.2f * size, 0f), MaterialSlot.Energy)
             .Add(new TorusShape(0.5f * size, 0.04f), centre + new Vector3(0f, -0.55f * size, 0f), MaterialSlot.Energy);
    }

    private static SdfModel Near()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Stone, MaterialSlot.Trim);
        Stall(model, new Vector3(-12.6f, 0f, 0.8f));
        LanternPost(model, new Vector3(12.8f, 0f, 0.6f));
        model.Add(new CylinderShape(0.7f, 0.85f, 0.08f), new Vector3(10f, 0.85f, 1.6f), MaterialSlot.Wood)
             .Add(new TorusShape(0.72f, 0.06f), new Vector3(10f, 1.3f, 1.6f), MaterialSlot.Trim)
             .Add(new CylinderShape(0.6f, 0.7f, 0.08f), new Vector3(8.6f, 0.7f, 2.2f), MaterialSlot.Wood);
        return model.Build();
    }

    /// <summary>A trader's stall: posts, a striped awning, a counter heaped with coins.</summary>
    private static void Stall(ModelBuilder model, Vector3 foot)
    {
        foreach (float x in new[] { -2.6f, 2.6f })
        {
            model.Add(new RoundBoxShape(new Vector3(0.14f, 2.6f, 0.14f), 0.03f), foot + new Vector3(x, 2.6f, 0f), MaterialSlot.Wood);
        }

        model.Add(new RoundBoxShape(new Vector3(3.2f, 0.06f, 1.4f), 0.03f), foot + new Vector3(0f, 5.4f, 0.6f), Rotations.AboutX(16f), MaterialSlot.Cloth)
             .Add(new RoundBoxShape(new Vector3(3.25f, 0.24f, 0.05f), 0.02f), foot + new Vector3(0f, 4.9f, 1.95f), MaterialSlot.Trim)
             .Add(new RoundBoxShape(new Vector3(2.4f, 0.8f, 0.7f), 0.05f), foot + new Vector3(0f, 0.8f, 0.4f), MaterialSlot.Wood);
        for (int i = 0; i < 6; i++)
        {
            model.Add(new CylinderShape(0.2f, 0.04f, 0.01f), foot + new Vector3(-1.2f + (i * 0.42f), 1.66f + (0.09f * (i % 2)), 0.5f), Rotations.AboutZ(i * 11f), MaterialSlot.Gold);
        }
    }

    private static void LanternPost(ModelBuilder model, Vector3 foot)
    {
        model.Add(new CylinderShape(0.18f, 4f, 0.02f), foot + new Vector3(0f, 4f, 0f), MaterialSlot.Gunmetal)
             .Add(new RoundBoxShape(new Vector3(2.2f, 0.08f, 0.08f), 0.02f), foot + new Vector3(-1.9f, 7.6f, 0f), MaterialSlot.Gunmetal);
        for (int i = 0; i < 3; i++)
        {
            var hang = foot + new Vector3(-0.8f - (i * 1.3f), 6.6f - (0.3f * (i % 2)), 0f);
            model.Add(new CylinderShape(0.02f, 0.5f, 0f), hang + new Vector3(0f, 0.6f, 0f), MaterialSlot.Gunmetal)
                 .Add(new SphereShape(0.32f), hang, MaterialSlot.Energy)
                 .Add(new TorusShape(0.33f, 0.04f), hang, Rotations.AboutX(90f), MaterialSlot.Trim);
        }
    }
}
