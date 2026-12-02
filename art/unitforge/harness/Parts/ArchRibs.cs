using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A cage of bone bars over a swelling: each a short arc across its crown, standing a fifth of the swelling's size off it
/// so no bone shows inside it, with a thorn rising from its middle well past the outline, so the cage changes the
/// silhouette and not just the colour. At board size the thorns carry the cage and the bars are a pixel or two over the
/// crown; run down to the shoulders, each bar crosses the swelling as one more pale stripe. They spread along the
/// swelling's length, far enough apart that it shows between them as more than slivers. Cages a spore sac, a brood
/// chamber or an egg; give it the same centre and radii as what it cages.
/// </summary>
public sealed record ArchRibs : IPart
{
    private const string Bone = "abdomen";

    public required Vector3 Centre { get; init; }

    /// <summary>The caged swelling's half-width, half-height and half-length.</summary>
    public required Vector3 Radii { get; init; }

    private const int Ribs = 3;

    /// <summary>How far along the swelling the end ribs stand, as a share of its half-length.</summary>
    private const float Spread = 0.6f;

    /// <summary>How far each rib stands off the surface, as a share of the swelling's radii.</summary>
    private const float Clearance = 0.2f;

    /// <summary>Each rib's radius.</summary>
    public float Thickness { get; init; } = 0.03f;

    /// <summary>How far each rib reaches either side of the crown, in degrees.</summary>
    private const float Arc = 16f;

    /// <summary>How far each thorn rises above its rib: three pixels or more at board size, so the thorns stand clear as a crown.</summary>
    private const float Hook = 0.15f;

    public MaterialSlot Slot { get; init; } = MaterialSlot.Bone;

    public void Attach(UnitBuild u)
    {
        for (int k = 0; k < Ribs; k++)
        {
            float t = Spread * ((2f * k / (Ribs - 1)) - 1f);
            u.Rigid(Bone, Tube(Slot, Hoop(t, 90f - Arc, 90f + Arc), Thickness, 6), Id);
            Vector3 crown = Hoop(t, 90f, 90f)[0];
            u.Rigid(Bone, Tube(Slot, [crown, crown + new Vector3(0, Hook * 0.6f, -Hook * 0.1f), crown + new Vector3(0, Hook, -Hook * 0.25f)], [Thickness * 1.1f, Thickness, Thickness * 0.6f], 6), Id);
        }
    }

    /// <summary>
    /// An arc of a hoop round the swelling <paramref name="t"/> of its half-length from the centre (toward +Z), from
    /// <paramref name="from"/> to <paramref name="to"/> degrees round from level on +X (90 is the crown).
    /// </summary>
    private Vector3[] Hoop(float t, float from, float to)
    {
        float r = MathF.Sqrt(1f - (t * t)) * (1f + Clearance), z = Centre.Z + (Radii.Z * t);
        return [.. Enumerable.Range(0, 13).Select(i => float.Lerp(from, to, i / 12f) * MathF.PI / 180f).Select(a => new Vector3(Centre.X + (Radii.X * r * MathF.Cos(a)), Centre.Y + (Radii.Y * r * MathF.Sin(a)), z))];
    }
}
