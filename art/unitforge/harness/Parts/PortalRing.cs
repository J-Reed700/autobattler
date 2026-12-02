using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A floating black event-horizon portal disc rimmed in glowing energy, tilted slightly toward the viewer so the dark
/// void core and luminous accretion rim both read clearly. Reusable for wraiths, singularity bases and void portals.
/// </summary>
public sealed record PortalRing : IPart
{
    public string Bone { get; init; } = "hips";

    /// <summary>Centre of the ring in the bone's bind space.</summary>
    public Vector3 Centre { get; init; } = new(0, 0.38f, 0);

    /// <summary>Outer radius of the dark singularity core disc.</summary>
    public float Radius { get; init; } = 0.28f;

    /// <summary>Tube radius of the glowing outer accretion rim.</summary>
    public float RimTube { get; init; } = 0.024f;

    /// <summary>Tilt angle in degrees toward the camera so the horizontal disc shows its face.</summary>
    public float Tilt { get; init; } = 30f;

    public MaterialSlot Core { get; init; } = MaterialSlot.Abyss;

    public MaterialSlot Rim { get; init; } = MaterialSlot.Energy;

    /// <summary>Optional outer orbital ring for elite upgrades.</summary>
    public MaterialSlot? OuterRing { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = LimbFrame.Square(u, Bone, Centre, ScreenPlane.Toward(u), Vector3.UnitY);
        // Negative X rotation tips the horizontal disc's +Z face upward toward the pitched house camera.
        Matrix4x4 disc = Rot(-(90f - Tilt), 0f, 0f) * frame;
        // Extrude a round core disc via Slab (avoiding Kit.Cyl's lathe axis cap bug).
        u.Rigid(Bone, Slab(Core, 0.024f, 0.006f, Polygons.Regular(24, Radius)), disc);
        u.Rigid(Bone, Torus.Of(Rim, Radius + (RimTube * 0.5f), RimTube, 24, 8).Moved(Rot(90)), disc);
        if (OuterRing is { } outer)
        {
            u.Rigid(Bone, Torus.Of(outer, Radius + (RimTube * 1.4f), RimTube * 0.8f, 24, 8).Moved(Rot(90)),
                At(0, 0, -0.006f) * disc);
        }
    }
}
