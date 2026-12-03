using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A smooth faceless iron mask worn over a dark hood backing: a tall oval faceplate covering the whole front of the
/// head. Covers the standard head, so hide the head bone. Pin <see cref="Faces.InquisitorSlit"/> to the same seat
/// for a glowing vertical eye-slit.
/// </summary>
public sealed record FacelessMask : IPart
{
    private static readonly Vector3 Centre = new(0, 1.705f, -0.008f);

    /// <summary>Front centre of the vertical slit on the mask surface, in the head's bind space.</summary>
    public static readonly Vector3 SlitPoint = new(0, 1.71f, 0.122f);

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Mask { get; init; } = MaterialSlot.Plate;

    /// <summary>The dark hood backing behind the mask.</summary>
    public MaterialSlot Backing { get; init; } = MaterialSlot.Cloth;

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Ball(Backing, 0.112f, 0.142f, 0.105f, 16, 10), At(Centre));
        Vector2[] face =
        [
            V(0f, -0.15f), V(0.068f, -0.105f), V(0.102f, -0.01f), V(0.095f, 0.09f),
            V(0.055f, 0.142f), V(0f, 0.155f), V(-0.055f, 0.142f), V(-0.095f, 0.09f),
            V(-0.102f, -0.01f), V(-0.068f, -0.105f),
        ];
        Seat.Rigid(u, Slab(Mask, 0.052f, 0.018f, face), At(0, 1.71f, 0.096f));
        Seat.Face(u, CentreMark);
    }

    private static FaceMark CentreMark =>
        new(SlitPoint, Vector3.UnitZ, Stamp.Mirrored(Stamp.Palette(), 0, ","));
}
