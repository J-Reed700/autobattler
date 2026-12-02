using System.Numerics;
using PixelForge.Scenery;
using PixelForge.Sdf;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>A symmetrical haloed citadel spire and flanked skyline, framed between matching foreground colonnades.</summary>
public static class CitadelVista
{
    public static VistaScene Build() => new(Far(), Near());

    private static SdfModel Far()
    {
        var model = new ModelBuilder();
        VistaKit.FarPlain(model);
        var spire = new Vector3(0f, 0f, -9f);
        model.Add(new TaperedBoxShape(new Vector3(2.4f, 1.8f, 2.4f), 0.8f, 0.05f), spire + new Vector3(0f, 1.8f, 0f), MaterialSlot.Plate)
             .Add(new TaperedBoxShape(new Vector3(1.3f, 3.8f, 1.3f), 0.35f, 0.04f), spire + new Vector3(0f, 7.4f, 0f), Rotations.AboutY(45f), MaterialSlot.Armor)
             .Add(new RoundBoxShape(new Vector3(0.14f, 3.0f, 0.06f), 0.02f), spire + new Vector3(0f, 7.0f, 1.05f), MaterialSlot.Energy)
             .Add(new CylinderShape(0.08f, 1.0f, 0f), spire + new Vector3(0f, 12.1f, 0f), MaterialSlot.Trim)
             .Add(new SphereShape(0.24f), spire + new Vector3(0f, 13.25f, 0f), MaterialSlot.Energy)
             .Add(new TorusShape(2.15f, 0.09f), spire + new Vector3(0f, 6.4f, 0f), MaterialSlot.Trim)
             .Add(new TorusShape(2.75f, 0.06f), spire + new Vector3(0f, 8.6f, 0f), MaterialSlot.Energy);

        (float OffsetX, float Width, float Height)[] wings =
        [
            (4.5f, 0.72f, 6.0f),
            (8.2f, 0.62f, 4.2f),
            (11.8f, 0.56f, 3.0f),
            (14.8f, 0.65f, 4.6f),
        ];
        foreach (var (offsetX, width, height) in wings)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                VistaKit.Tower(model, new Vector3(side * offsetX, 0f, -9.5f), width, height);
            }
        }

        return model.Build();
    }

    private static SdfModel Near()
    {
        var model = new ModelBuilder();
        VistaKit.NearGround(model, MaterialSlot.Stone, MaterialSlot.PlinthTrim);
        foreach (float side in new[] { -1f, 1f })
        {
            VistaKit.Column(model, new Vector3(side * 14.4f, 0f, 0.6f), 0.88f, 11.0f);
            VistaKit.Column(model, new Vector3(side * 11.2f, 0f, 0.6f), 0.80f, 11.0f);
            model.Add(new RoundBoxShape(new Vector3(2.4f, 0.42f, 1.1f), 0.06f), new Vector3(side * 12.8f, 11.65f, 0.6f), MaterialSlot.Plate)
                 .Add(new RoundBoxShape(new Vector3(2.5f, 0.12f, 1.16f), 0.03f), new Vector3(side * 12.8f, 11.22f, 0.6f), MaterialSlot.Trim)
                 .Add(new TaperedBoxShape(new Vector3(0.9f, 0.4f, 0.9f), 0.78f, 0.05f), new Vector3(side * 8.2f, 0.4f, 0.9f), MaterialSlot.Stone)
                 .Add(new CylinderShape(0.65f, 0.09f, 0.02f), new Vector3(side * 8.2f, 0.88f, 0.9f), MaterialSlot.Trim)
                 .Add(new OctahedronShape(new Vector3(0.32f, 0.48f, 0.32f)), new Vector3(side * 8.2f, 1.48f, 0.9f), MaterialSlot.Energy);
        }

        return model.Build();
    }
}
