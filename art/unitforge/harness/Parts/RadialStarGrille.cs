using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A radial iron chest grille with a blazing four-point star core over an inner furnace halo recessed inside a dark
/// cavity, centered on the viewer-aligned chest midline via <see cref="Symmetry.ChestFrame"/> so the star and grille
/// spokes align dead-center with the helm and waist star without skew or foreshortening. <see cref="Doubled"/> adds a
/// heavy outer reinforced collar frame without covering the four blazing star points.
/// </summary>
public sealed record RadialStarGrille : IPart
{
    /// <summary>Spine bone the chest grille mounts onto.</summary>
    public string Bone { get; init; } = "spine.002";

    /// <summary>Centre offset of the chest grille (Y is bind height, Z is forward toward viewer).</summary>
    public Vector3 Centre { get; init; } = new(0f, 1.30f, 0.215f);

    /// <summary>Outer radius of the grille ring, in metres.</summary>
    public float Radius { get; init; } = 0.165f;

    /// <summary>Glowing star core material.</summary>
    public MaterialSlot Core { get; init; } = MaterialSlot.Lava;

    /// <summary>White-hot inner furnace heart material behind the grille cross.</summary>
    public MaterialSlot Halo { get; init; } = MaterialSlot.Energy;

    /// <summary>Blackened iron grille ring and radial bars material.</summary>
    public MaterialSlot Grille { get; init; } = MaterialSlot.Plate;

    /// <summary>Dark cavity backing behind the blazing star.</summary>
    public MaterialSlot Cavity { get; init; } = MaterialSlot.Abyss;

    /// <summary>Heavy outer bronze housing bezel material.</summary>
    public MaterialSlot Bezel { get; init; } = MaterialSlot.Armor;

    /// <summary>Inner recessed gold frame trim material.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Gold;

    /// <summary>Adds a second heavy reinforced outer collar ring (elite/champion upgrade).</summary>
    public bool Doubled { get; init; }

    public void Attach(UnitBuild u)
    {
        float r = Radius;
        Matrix4x4 frame = Symmetry.ChestFrame(u, Centre.Y, Centre.Z, Bone);

        // Deep dark cavity, fiery four-point star core, and white-hot inner furnace heart.
        u.Rigid(Bone, Slab(Cavity, 0.05f, 0.006f, Polygons.Regular(20, r * 0.94f)), frame);
        u.Rigid(Bone, Stars.FourPoint(Core, r * 0.88f, 0.036f, 0.36f), At(0f, 0f, 0.018f) * frame);
        u.Rigid(Bone, Stars.FourPoint(Halo, r * 0.44f, 0.038f, 0.42f), At(0f, 0f, 0.022f) * frame);

        // Bold rivet-free beveled gold collar and iron grille rim.
        u.Rigid(Bone, Torus.Of(Trim, r * 1.08f, 0.026f, 24, 10).Moved(Rot(90f)), At(0f, 0f, 0.024f) * frame);
        u.Rigid(Bone, Torus.Of(Grille, r * 0.92f, 0.024f, 24, 8).Moved(Rot(90f)), At(0f, 0f, 0.044f) * frame);

        // Crisp high-contrast diagonal iron X-cage bars across the star's waist so all four points shine cleanly.
        foreach (float deg in new[] { 45f, -45f })
        {
            u.Rigid(Bone, Box(Grille, r * 1.82f, 0.032f, 0.026f, 0.006f),
                Rot(0f, 0f, deg) * At(0f, 0f, 0.048f) * frame);
        }

        if (Doubled)
        {
            u.Rigid(Bone, Torus.Of(Bezel, r * 1.26f, 0.032f, 24, 10).Moved(Rot(90f)), At(0f, 0f, 0.018f) * frame);
        }
    }
}
