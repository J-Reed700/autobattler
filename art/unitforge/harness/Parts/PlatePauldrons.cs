using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A heavy plate pauldron on each shoulder: a domed cap tipped out over the joint and edged in trim, with plain lames
/// stepping down the upper arm beneath it, only the lowest trimmed at its edge (a trim line on every lame reads as
/// stripes at board size). Sits on the standard rig's upper arms, so it grows with a thickened arm.
/// </summary>
public sealed record PlatePauldrons : IPart
{
    /// <summary>The cap's seat on the arm, in the upper arm's bind space.</summary>
    private static readonly Vector3 Joint = new(0.2f, 1.47f, -0.065f);

    private static readonly Vector2 CapPlan = new(1f, 0.92f);

    public Seat Seat { get; init; } = Seat.On("upper_arm.L");

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The cap's rim and the lowest lame's edge.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>Lames under the cap: two by default, one more for an elite.</summary>
    public int Lames { get; init; } = 2;

    /// <summary>Scales the whole pauldron about the shoulder joint.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>How far the cap tips out from upright, in degrees.</summary>
    public float Tip { get; init; } = 28f;

    /// <summary>
    /// Arc sweep of each lame shell in degrees (default 230 leaves the underside open; 360 wraps all round).
    /// </summary>
    public float Sweep { get; init; } = 230f;

    /// <summary>Downward angle of the lames about the shoulder joint in degrees (for shoulder-bone seats).</summary>
    public float Droop { get; init; }

    /// <summary>Mirrored bind-space offset from the shoulder joint (+X shifts both pauldrons outward, -Y lowers both).</summary>
    public Vector3 Offset { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 joint = Joint + Offset;
        Matrix4x4 grow = Matrix4x4.CreateScale(Size, joint), cap = Rot(0, 0, -Tip) * At(joint) * grow;
        Matrix4x4 droop = Droop == 0f ? Matrix4x4.Identity : Matrix4x4.CreateRotationZ(-Droop * MathF.PI / 180f, joint);
        Seat.Pair(u, Dome(Plate, 0.13f, 0.1f, seg: 18, ellipse: CapPlan, lip: 0.025f), cap);
        Seat.Pair(u, Shell(Trim, [V(0.125f, -0.028f), V(0.132f, -0.020f), V(0.133f, -0.006f), V(0.127f, -0.002f)], 0.012f, 360f, CapPlan, 90f, 18), cap);
        for (int k = 0; k < Lames; k++)
        {
            float r = 0.1f - (k * 0.005f);
            Matrix4x4 lame = Rot(0, 0, -90) * At(joint.X + 0.065f + (k * 0.05f), joint.Y - 0.03f, joint.Z) * droop * grow;
            Seat.Pair(u, Shell(Plate, [V(r, 0), V(r + 0.012f, 0.058f)], 0.012f, Sweep, null, 180f, 14), lame);
            if (k == Lames - 1) Seat.Pair(u, Shell(Trim, [V(r + 0.012f, 0.046f), V(r + 0.014f, 0.062f)], 0.013f, Sweep,
                null, 180f, 14), lame);
        }
    }
}
