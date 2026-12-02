using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A split two-aspect face mask inside a dark cowl: the screen-left half in solar metal and the screen-right half in
/// umbral violet, with a dark visor band for glowing eyes. Designed for a <c>headOn</c> head; hide <c>head</c> and
/// paint <c>neck</c> to match <see cref="Frame"/>.
/// </summary>
public sealed record JanusMask : IPart
{
    /// <summary>Where the visor eye line sits on the mask's front surface in the head's bind space.</summary>
    public static readonly Vector3 EyeLine = new(0, 1.685f, 0.1f);

    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The dark cowl enclosing the back and sides of the mask.</summary>
    public MaterialSlot Frame { get; init; } = MaterialSlot.Abyss;

    /// <summary>The solar half of the mask (unit's right, screen-left).</summary>
    public MaterialSlot Solar { get; init; } = MaterialSlot.Gold;

    /// <summary>The umbral half of the mask (unit's left, screen-right).</summary>
    public MaterialSlot Umbral { get; init; } = MaterialSlot.Armor;

    /// <summary>Optional trim band across the brow.</summary>
    public MaterialSlot? Brow { get; init; } = MaterialSlot.Trim;

    /// <summary>Optional thin diadem emblem crowning the mask on higher tiers.</summary>
    public bool Diadem { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector2[] cowl = [V(0.112f, 1.54f), V(0.11f, 1.66f), V(0.102f, 1.75f), V(0.08f, 1.795f), V(0.005f, 1.805f)];
        Seat.Rigid(u, Shell(Frame, cowl, 0.016f, 240f, new(1f, 1.06f), 270f, 18), Id);
        Seat.Rigid(u, Dome(Frame, 0.102f, 0.055f, 360f, new(1f, 1.06f), 90f, 18), At(0, 1.755f, 0));
        Vector2[] face = [V(0.036f, 1.568f), V(0.074f, 1.605f), V(0.088f, 1.675f), V(0.084f, 1.742f), V(0.054f, 1.78f)];
        Seat.Rigid(u, Shell(Solar, face, 0.055f, 92f, new(1f, 1.12f), 136f, 10), Id);
        Seat.Rigid(u, Shell(Umbral, face, 0.055f, 92f, new(1f, 1.12f), 44f, 10), Id);
        if (Brow is { } brow)
        {
            Seat.Rigid(u, Shell(brow, [V(0.092f, 1.745f), V(0.095f, 1.772f)], 0.014f, 210f, new(1f, 1.12f), 90f, 16),
                Id);
        }
        if (Diadem)
        {
            Seat.Rigid(u, Stars.FourPoint(MaterialSlot.Trim, 0.048f, 0.014f, 0.44f), At(0, 1.815f, 0.1f));
        }
    }
}
