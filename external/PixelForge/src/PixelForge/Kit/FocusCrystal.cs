using System.Numerics;
using PixelForge.Sdf;

namespace PixelForge.Kit;

/// <summary>A floating crystal held in tilted energy rings above a stepped stone pedestal.</summary>
public static class FocusCrystal
{
    public static void Build(ModelBuilder model, Vector3 at, float size)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Add(new HexPrismShape(0.4f * size, 0.08f * size), at + new Vector3(0f, 0.08f, 0f) * size, Rotations.AboutY(30f), MaterialSlot.Stone)
             .Add(new HexPrismShape(0.28f * size, 0.1f * size), at + new Vector3(0f, 0.25f, 0f) * size, Rotations.AboutY(30f), MaterialSlot.Stone)
             .Add(new TorusShape(0.22f * size, 0.025f * size), at + new Vector3(0f, 0.36f, 0f) * size, MaterialSlot.Gold);
        Vector3 core = at + (new Vector3(0f, 0.95f, 0f) * size);
        model.Add(new OctahedronShape(new Vector3(0.2f, 0.42f, 0.2f) * size), core, Rotations.AboutY(20f), MaterialSlot.Crystal)
             .Add(new OctahedronShape(new Vector3(0.08f, 0.18f, 0.08f) * size), core + new Vector3(0.3f, -0.32f, 0.1f) * size, Rotations.AboutZ(-25f), MaterialSlot.Crystal)
             .Add(new OctahedronShape(new Vector3(0.06f, 0.13f, 0.06f) * size), core + new Vector3(-0.28f, -0.4f, 0.05f) * size, Rotations.AboutZ(30f), MaterialSlot.Crystal)
             .Add(new TorusShape(0.36f * size, 0.018f * size), core, Rotations.Euler(62f, 0f, 18f), MaterialSlot.Energy)
             .Add(new TorusShape(0.46f * size, 0.014f * size), core, Rotations.Euler(-55f, 30f, -10f), MaterialSlot.Trim);
    }
}
