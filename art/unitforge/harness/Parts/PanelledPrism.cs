using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An n-sided prism clad in bevelled panels, one per face, over a core that shows as a seam down the two edges of the
/// front face only: a pylon's hex column with two glowing seams framing its face, a tapered obelisk. Every other edge
/// closes up, since a seam down every edge turns into a barcode of thin lines at board size. It stands up the Y axis
/// from <see cref="From"/> to <see cref="To"/> on <see cref="Bone"/>.
/// </summary>
public sealed record PanelledPrism : IPart
{
    private const string Bone = "shaft";

    private const int Sides = 6;

    /// <summary>Which way one face looks across the ground (degrees from +X toward +Z).</summary>
    private static float Facing => Faceted.Viewer;

    public required float From { get; init; }

    public required float To { get; init; }

    /// <summary>Circumradius at the foot.</summary>
    public required float Bottom { get; init; }

    /// <summary>Circumradius at the top.</summary>
    public required float Top { get; init; }

    public MaterialSlot Panel { get; init; } = MaterialSlot.Plate;

    /// <summary>The panel on the front face, looking along <see cref="Facing"/>, when it differs from the rest: a white face on a steel column.</summary>
    public MaterialSlot? Front { get; init; }

    /// <summary>The core, seen as the seams either side of the front panel.</summary>
    public MaterialSlot Seam { get; init; } = MaterialSlot.Energy;

    /// <summary>The width of each seam, the same from foot to top.</summary>
    public float Gap { get; init; } = 0.05f;

    private const float Thickness = 0.03f;

    public void Attach(UnitBuild u)
    {
        float inset = 0.97f;
        u.Rigid(Bone, Faceted.Solid(Seam, Sides, Facing, V(0, From), V(Bottom * inset, From), V(Top * inset, To), V(0, To)), Id);
        float half = MathF.PI / Sides, chord = 2f * MathF.Sin(half), apothem = MathF.Cos(half);
        float lean = MathF.Atan2((Bottom - Top) * apothem, To - From), length = (To - From) / MathF.Cos(lean);
        float w0 = Bottom * chord * 0.5f, w1 = Top * chord * 0.5f, g = Gap * 0.5f;
        Matrix4x4 stand = Matrix4x4.CreateRotationX(-lean) * At(0, From, (Bottom * apothem) - (Thickness * 0.5f));
        for (int k = 0; k < Sides; k++)
        {
            // A panel's +X edge meets face k - 1 and its -X edge face k + 1; only the edges meeting the front face open.
            float right = k is 0 or 1 ? g : 0f, left = k == 0 || k == Sides - 1 ? g : 0f;
            Vector2[] outline = [V(left - w0, 0), V(w0 - right, 0), V(w1 - right, length), V(left - w1, length)];
            MaterialSlot slot = k == 0 && Front is MaterialSlot front ? front : Panel;
            u.Rigid(Bone, Slab(slot, Thickness, Thickness * 0.35f, outline), stand * Faceted.ToFace(Sides, Facing, k));
        }
    }
}
