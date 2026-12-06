using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Plate gauntlets: a vambrace closed round the forearm, a cuff flaring over the wrist and edged in trim, and a plate
/// over the back of the hand. Drawn for the left arm of the standard rig; <see cref="Sides"/> picks one or both arms,
/// and <see cref="Size"/> swells a single heavy gauntlet about the elbow, and a <see cref="Couter"/> carries the plate
/// up over the elbow. Paint the hand itself with <see cref="UnitBuild.Paint"/> to plate the fingers.
/// </summary>
public sealed record Gauntlets : IPart
{
    /// <summary>The elbow, where the vambrace starts and about which it swells.</summary>
    public static readonly Vector3 Elbow = new(0.466f, 1.441f, -0.068f);

    public Seat Seat { get; init; } = Seat.On("forearm.L");

    public Sides Sides { get; init; } = Sides.Both;

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The cuff's edge.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>Swells the gauntlet about the elbow: above 1 for a heavy gauntlet.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>A domed cop over the point of the elbow, when set.</summary>
    public MaterialSlot? Couter { get; init; }

    /// <summary>
    /// Caps the inside of the wrist cuff solidly so no dark hollow ring shows when the hand aims forward.
    /// </summary>
    public bool ClosedCuff { get; init; }

    /// <summary>Draws the dorsal hand plate box over the back of the hand.</summary>
    public bool HandPlate { get; init; } = true;

    /// <summary>Adds mid-vambrace trim bands along the forearm.</summary>
    public bool Banded { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 grow = Matrix4x4.CreateScale(Size, Elbow), along = Rot(0, 0, -90) * At(Elbow) * grow;
        Vector2 plan = new(1f, 0.9f);
        Sided.Put(u, Seat, Sides, Shell(Plate, [V(0.054f, 0.03f), V(0.06f, 0.12f), V(0.058f, 0.2f)], 0.01f, 360f, plan,
            90f, 14), along);
        Sided.Put(u, Seat, Sides, Shell(Plate, [V(0.058f, 0.19f), V(0.061f, 0.24f), V(0.065f, 0.28f)], 0.01f, 360f,
            plan, 90f, 14), along);
        Sided.Put(u, Seat, Sides, Shell(Trim, [V(0.066f, 0.268f), V(0.068f, 0.285f)], 0.011f, 360f, plan, 90f, 14),
            along);
        if (Banded)
        {
            foreach (float y in new[] { 0.10f, 0.18f })
            {
                Sided.Put(u, Seat, Sides, Shell(Trim, [V(0.062f, y), V(0.062f, y + 0.018f)], 0.010f, 360f, plan, 90f, 14), along);
            }
        }
        Sided.Put(u, Seat, Sides, Shell(Plate, [V(0.036f, 0.272f), V(0.062f, 0.276f)], 0.008f, 360f, plan, 90f, 14),
            along);
        if (ClosedCuff) Sided.Put(u, Seat, Sides, Slab(Plate, 0.028f, 0.004f, Polygons.Regular(12,
            0.058f)).Moved(Rot(-90)), At(0, 0.265f, 0) * along);
        Seat hand = Seat.Beside("hand.L");
        if (HandPlate)
        {
            Sided.Put(u, hand, Sides, Box(Plate, 0.085f, 0.02f, 0.07f, 0.006f), Matrix4x4.CreateScale(Size) * At(0.8f,
                1.466f, -0.066f));
        }
        if (Couter is { } couter) Sided.Put(u, Seat, Sides, Dome(couter, 0.064f, 0.04f, seg: 12,
            lip: 0.012f).Moved(Rot(-90)), At(Elbow.X + 0.01f, Elbow.Y, Elbow.Z - 0.042f) * grow);
    }
}
