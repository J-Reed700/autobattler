using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A Void horn crown: two inverted horns that sweep down and outward from a brow or collar anchor before curving
/// sharply upward above the head. Laid out in <see cref="ViewerFrame"/> so both horns land as mirror images on screen
/// regardless of head turn.
/// </summary>
public sealed record VoidHornCrown : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>Anchor point for the crown's base in the seat's bind space.</summary>
    public Vector3 Anchor { get; init; } = new(0f, 1.75f, 0f);

    /// <summary>How far behind the anchor's viewer plane the horns sit.</summary>
    public float Behind { get; init; } = 0.02f;

    /// <summary>Overall scale of the horn sweep.</summary>
    public float Size { get; init; } = 1f;

    public MaterialSlot Horn { get; init; } = MaterialSlot.Bone;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, Anchor, Behind);
        Vector3[] path =
        [
            new(0.055f, 0.01f, 0f),
            new(0.125f, -0.055f, 0f),
            new(0.21f, 0.03f, 0f),
            new(0.23f, 0.18f, 0f),
            new(0.175f, 0.31f, 0f),
            new(0.115f, 0.38f, 0f),
        ];
        float[] radii = [0.03f, 0.027f, 0.025f, 0.021f, 0.015f, 0.006f];
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3[] pts = [.. path.Select(p => new Vector3(side * p.X, p.Y, p.Z) * Size)];
            float[] r = [.. radii.Select(v => v * Size)];
            u.Rigid(Seat.Bone, Tube(Horn, pts, r, 8), frame);
            u.Rigid(Seat.Bone, Ball(Trim, 0.024f * Size, 8), At(pts[0]) * frame);
        }
    }
}
