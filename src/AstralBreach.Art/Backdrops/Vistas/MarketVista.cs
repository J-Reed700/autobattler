using System.Numerics;
using PixelForge.Scenery;
using PixelForge.Sdf;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>A symmetrical domed bazaar skyline with astral sky-skiffs framed between an apothecary stall and lantern post.</summary>
public static class MarketVista
{
    public static VistaScene Build() => new(Far(), Near());

    private static SdfModel Far()
    {
        var model = new ModelBuilder();
        VistaKit.FarPlain(model);
        foreach (float side in new[] { -1f, 1f })
        {
            Dome(model, new Vector3(side * 10.8f, 0f, -9f), 1.9f, 3.1f);
            Dome(model, new Vector3(side * 6.2f, 0f, -10f), 1.25f, 2.2f);
            Minaret(model, new Vector3(side * 14.2f, 0f, -9f), 7.6f);
            Minaret(model, new Vector3(side * 8.4f, 0f, -8f), 5.6f);
        }

        Skiff(model, new Vector3(-4.0f, 9.6f, -9f), 0.95f);
        Skiff(model, new Vector3(4.2f, 6.2f, -8f), 1.15f);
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

    /// <summary>An astral trade skiff with a trimmed wood hull, glowing cyan thrusters and crisp ivory solar sails.</summary>
    private static void Skiff(ModelBuilder model, Vector3 centre, float size)
    {
        model.Add(new EllipsoidShape(new Vector3(2.2f, 0.52f, 0.72f) * size), centre, MaterialSlot.Wood)
             .Carve(new RoundBoxShape(new Vector3(2.4f, 0.48f, 1f) * size, 0f), centre + new Vector3(0f, 0.42f * size, 0f), Quaternion.Identity)
             .Add(new RoundBoxShape(new Vector3(1.85f, 0.09f, 0.55f) * size, 0.02f), centre + new Vector3(0f, 0.08f * size, 0f), MaterialSlot.Trim)
             .Add(new RoundBoxShape(new Vector3(0.68f, 0.28f, 0.44f) * size, 0.03f), centre + new Vector3(-0.75f * size, 0.34f * size, 0f), MaterialSlot.Armor)
             .Add(new RoundBoxShape(new Vector3(0.26f, 0.12f, 0.46f) * size, 0.01f), centre + new Vector3(-0.75f * size, 0.36f * size, 0f), MaterialSlot.Energy)
             .Add(new CylinderShape(0.06f * size, 1.35f * size, 0f), centre + new Vector3(0.32f * size, 1.45f * size, 0f), MaterialSlot.Wood)
             .Add(new RoundBoxShape(new Vector3(0.95f, 0.06f, 0.08f) * size, 0.01f), centre + new Vector3(0.32f * size, 2.25f * size, 0f), MaterialSlot.Trim)
             .Add(new RoundBoxShape(new Vector3(0.90f, 0.06f, 0.08f) * size, 0.01f), centre + new Vector3(0.32f * size, 0.90f * size, 0f), MaterialSlot.Trim)
             .Add(new TaperedBoxShape(new Vector3(0.84f, 0.64f, 0.06f) * size, 0.78f, 0.02f), centre + new Vector3(0.32f * size, 1.56f * size, 0f), MaterialSlot.Plate);
        foreach (float dx in new[] { -0.85f, 0.85f })
        {
            model.Add(new TorusShape(0.32f * size, 0.05f * size), centre + new Vector3(dx * size, -0.52f * size, 0f), MaterialSlot.Energy);
        }
    }

    private static SdfModel Near()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Stone, MaterialSlot.Trim);
        Stall(model, new Vector3(-12.2f, 0f, 0.8f));
        LanternPost(model, new Vector3(12.6f, 0f, 0.6f));
        model.Add(new CylinderShape(0.68f, 0.85f, 0.06f), new Vector3(9.4f, 0.85f, 1.4f), MaterialSlot.Wood)
             .Add(new TorusShape(0.70f, 0.06f), new Vector3(9.4f, 1.3f, 1.4f), MaterialSlot.Trim)
             .Add(new CylinderShape(0.54f, 0.65f, 0.06f), new Vector3(7.9f, 0.65f, 1.9f), MaterialSlot.Wood)
             .Add(new TorusShape(0.56f, 0.05f), new Vector3(7.9f, 1.0f, 1.9f), MaterialSlot.Trim);
        return model.Build();
    }

    /// <summary>A trader's stall stocked neatly with glowing relic lanterns and gold-banded coffers.</summary>
    private static void Stall(ModelBuilder model, Vector3 foot)
    {
        foreach (float x in new[] { -2.6f, 2.6f })
        {
            model.Add(new RoundBoxShape(new Vector3(0.14f, 2.6f, 0.14f), 0.03f), foot + new Vector3(x, 2.6f, 0f), MaterialSlot.Wood);
        }

        model.Add(new RoundBoxShape(new Vector3(3.2f, 0.06f, 1.4f), 0.03f), foot + new Vector3(0f, 5.4f, 0.6f), Rotations.AboutX(16f), MaterialSlot.Cloth)
             .Add(new RoundBoxShape(new Vector3(3.25f, 0.24f, 0.05f), 0.02f), foot + new Vector3(0f, 4.9f, 1.95f), MaterialSlot.Trim)
             .Add(new RoundBoxShape(new Vector3(2.45f, 0.8f, 0.72f), 0.05f), foot + new Vector3(0f, 0.8f, 0.4f), MaterialSlot.Wood);
        foreach (float side in new[] { -1f, 1f })
        {
            model.Add(new RoundBoxShape(new Vector3(0.36f, 0.22f, 0.28f), 0.02f), foot + new Vector3(side * 1.45f, 1.82f, 0.4f), MaterialSlot.Armor)
                 .Add(new RoundBoxShape(new Vector3(0.38f, 0.06f, 0.30f), 0.01f), foot + new Vector3(side * 1.45f, 1.90f, 0.4f), MaterialSlot.Trim);
        }

        foreach (float x in new[] { -0.62f, 0f, 0.62f })
        {
            model.Add(new CylinderShape(0.14f, 0.06f, 0.01f), foot + new Vector3(x, 1.66f, 0.42f), MaterialSlot.Trim)
                 .Add(new OctahedronShape(new Vector3(0.14f, 0.22f, 0.14f)), foot + new Vector3(x, 1.94f, 0.42f), MaterialSlot.Energy);
        }
    }

    private static void LanternPost(ModelBuilder model, Vector3 foot)
    {
        model.Add(new CylinderShape(0.18f, 4f, 0.02f), foot + new Vector3(0f, 4f, 0f), MaterialSlot.Gunmetal)
             .Add(new RoundBoxShape(new Vector3(2.2f, 0.08f, 0.08f), 0.02f), foot + new Vector3(-1.9f, 7.6f, 0f), MaterialSlot.Gunmetal);
        for (int i = 0; i < 3; i++)
        {
            var hang = foot + new Vector3(-0.9f - (i * 1.25f), 6.55f, 0f);
            model.Add(new CylinderShape(0.02f, 0.52f, 0f), hang + new Vector3(0f, 0.6f, 0f), MaterialSlot.Gunmetal)
                 .Add(new SphereShape(0.30f), hang, MaterialSlot.Energy)
                 .Add(new TorusShape(0.32f, 0.04f), hang, Rotations.AboutX(90f), MaterialSlot.Trim);
        }
    }
}
