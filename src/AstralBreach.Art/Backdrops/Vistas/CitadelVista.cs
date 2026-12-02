using System.Numerics;
using PixelForge.Scenery;
using PixelForge.Sdf;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>A haloed citadel spire over a city skyline, seen from a colonnade at the edge of the plaza.</summary>
public static class CitadelVista
{
    public static VistaScene Build() => new(Far(), Near());

    private static SdfModel Far()
    {
        var model = new ModelBuilder();
        VistaKit.FarPlain(model);
        var spire = new Vector3(5.5f, 0f, -9f);
        model.Add(new TaperedBoxShape(new Vector3(2.4f, 1.8f, 2.4f), 0.8f, 0.05f), spire + new Vector3(0f, 1.8f, 0f), MaterialSlot.Plate)
             .Add(new TaperedBoxShape(new Vector3(1.3f, 4.6f, 1.3f), 0.3f, 0.04f), spire + new Vector3(0f, 8.2f, 0f), Rotations.AboutY(45f), MaterialSlot.Armor)
             .Add(new RoundBoxShape(new Vector3(0.12f, 3.6f, 0.04f), 0.01f), spire + new Vector3(0f, 7.6f, 1.05f), MaterialSlot.Energy)
             .Add(new CylinderShape(0.07f, 1.4f, 0f), spire + new Vector3(0f, 13.9f, 0f), MaterialSlot.Trim)
             .Add(new SphereShape(0.18f), spire + new Vector3(0f, 15.4f, 0f), MaterialSlot.Energy)
             .Add(new TorusShape(2.1f, 0.09f), spire + new Vector3(0f, 7f, 0f), Rotations.Euler(14f, 0f, -7f), MaterialSlot.Trim)
             .Add(new TorusShape(2.8f, 0.05f), spire + new Vector3(0f, 9.6f, 0f), Rotations.Euler(-12f, 0f, 9f), MaterialSlot.Energy);
        VistaKit.Tower(model, spire + new Vector3(-3.6f, 0f, 1f), 0.75f, 5.6f);
        VistaKit.Tower(model, spire + new Vector3(3.4f, 0f, 0.6f), 0.65f, 4.4f);
        Skyline(model);
        return model.Build();
    }

    /// <summary>Low towers marching off to the left so the spire stays the one landmark.</summary>
    private static void Skyline(ModelBuilder model)
    {
        float[] heights = [2.2f, 3.6f, 1.8f, 4.4f, 2.8f, 1.6f, 3.1f];
        for (int i = 0; i < heights.Length; i++)
        {
            VistaKit.Tower(model, new Vector3(-15f + (i * 2.1f), 0f, -10f + (i % 2)), 0.5f + (0.1f * (i % 3)), heights[i]);
        }

        VistaKit.Tower(model, new Vector3(12.5f, 0f, -10f), 0.55f, 2.6f);
        VistaKit.Tower(model, new Vector3(14.6f, 0f, -9f), 0.45f, 3.4f);
    }

    private static SdfModel Near()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Stone, MaterialSlot.PlinthTrim);
        VistaKit.Column(model, new Vector3(-14.2f, 0f, 0.6f), 0.95f, 16f);
        VistaKit.Column(model, new Vector3(-10.4f, 0f, -0.6f), 0.7f, 16f);
        model.Add(new RoundBoxShape(new Vector3(3.4f, 0.5f, 1.1f), 0.08f), new Vector3(-12.3f, 12.6f, 0f), MaterialSlot.Plate)
             .Add(new RoundBoxShape(new Vector3(3.5f, 0.1f, 1.15f), 0.03f), new Vector3(-12.3f, 12f, 0f), MaterialSlot.Trim);
        VistaKit.Column(model, new Vector3(13.4f, 0f, 0.4f), 0.9f, 5.2f);
        model.Add(new CylinderShape(0.9f, 0.9f, 0.08f), new Vector3(10.2f, 0.85f, 1.6f), Rotations.Euler(0f, 20f, 90f), MaterialSlot.Plate)
             .Add(new TorusShape(0.92f, 0.07f), new Vector3(10.2f, 0.85f, 1.6f), Rotations.Euler(0f, 20f, 90f), MaterialSlot.Trim);
        VistaKit.Rocks(model, new Vector3(11.6f, 0f, 0.6f), 1.6f, 3u);
        VistaKit.Crystals(model, new Vector3(-7.6f, 0f, 1.2f), 1.1f, 5u);
        return model.Build();
    }
}
