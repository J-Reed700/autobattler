using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Plate closed round the upper arm, from under the pauldron to the elbow, edged in trim at its lower end, so a heavy
/// gauntlet never floats on a bare arm. Drawn for the left arm of the standard rig; <see cref="Sides"/> picks one or both.
/// </summary>
public sealed record Rerebraces : IPart
{
    /// <summary>The shoulder end of the upper arm, in its bind space.</summary>
    private static readonly Vector3 Shoulder = new(0.2f, 1.441f, -0.068f);

    public Seat Seat { get; init; } = Seat.On("upper_arm.L");

    public Sides Sides { get; init; } = Sides.Both;

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The lower edge.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 along = Rot(0, 0, -90) * At(Shoulder);
        Vector2 plan = new(1f, 0.9f);
        Sided.Put(u, Seat, Sides, Shell(Plate, [V(0.058f, 0.06f), V(0.062f, 0.15f), V(0.06f, 0.235f)], 0.01f, 360f, plan, 90f, 14), along);
        Sided.Put(u, Seat, Sides, Shell(Trim, [V(0.063f, 0.222f), V(0.064f, 0.24f)], 0.011f, 360f, plan, 90f, 14), along);
    }
}
