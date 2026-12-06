using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A smooth ivory-or-metal lunar face mask framed by a hooded veil with a gilt brow band, for masked channelers and
/// commanders. Hide the <c>head</c> bone beneath it and paint <c>neck</c> to match <see cref="Veil"/>.
/// </summary>
public sealed record LunarMask : IPart
{
    /// <summary>Where the visor eye line sits on the mask's front surface in the head's bind space.</summary>
    public static readonly Vector3 EyeLine = new(0, 1.685f, 0.106f);

    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The smooth face mask.</summary>
    public MaterialSlot Mask { get; init; } = MaterialSlot.Plate;

    /// <summary>The hood/veil framing the mask.</summary>
    public MaterialSlot Veil { get; init; } = MaterialSlot.Cloth;

    /// <summary>The brow circlet band.</summary>
    public MaterialSlot Brow { get; init; } = MaterialSlot.Trim;

    /// <summary>Optional bind-space offset for the face mask ball (e.g. to center chin rasterization at small scales).</summary>
    public Vector3 MaskOffset { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector2[] hood = [V(0.114f, 1.54f), V(0.112f, 1.66f), V(0.104f, 1.75f), V(0.082f, 1.798f), V(0.005f, 1.81f)];
        Seat.Rigid(u, Shell(Veil, hood, 0.016f, 240f, new(1f, 1.06f), 270f, 18), Id);
        Seat.Rigid(u, Dome(Veil, 0.102f, 0.056f, 360f, new(1f, 1.06f), 90f, 18), At(0, 1.755f, 0));
        Seat.Rigid(u, Ball(Mask, 0.084f, 0.098f, 0.064f, 16, 10), At(new Vector3(0, 1.682f, 0.044f) + MaskOffset));
        Seat.Rigid(u, Shell(Brow, [V(0.095f, 1.745f), V(0.098f, 1.774f)], 0.012f, 220f, new(1f, 1.06f), 90f, 18), Id);
    }
}
