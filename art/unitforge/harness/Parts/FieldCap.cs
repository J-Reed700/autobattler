using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A peaked field technician's cap worn high on a <see cref="HumanHead"/>: a snug rounded cloth crown with a forward
/// visor brim and a strap band wrapped around the temples. Leaves the face clear below the brim.
/// </summary>
public sealed record FieldCap : IPart
{
    private static readonly Vector2 Plan = new(1f, 1.08f);

    public Seat Seat { get; init; } = Seat.On("head");

    public Vector3 Base { get; init; } = new(0f, 1.765f, -0.008f);

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    public MaterialSlot Strap { get; init; } = MaterialSlot.Hide;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 at = At(Base);
        Seat.Rigid(u, Dome(Cloth, 0.092f, 0.09f, seg: 18, ellipse: Plan), at);
        Seat.Rigid(u, Shell(Strap, [V(0.094f, -0.004f), V(0.095f, 0.018f)], 0.01f, 360f, Plan, 90f, 18), at);
        Seat.Rigid(u, Slab(Cloth, 0.014f, 0.004f,
            V(-0.068f, 0.078f), V(0.068f, 0.078f), V(0.052f, 0.136f), V(0f, 0.148f), V(-0.052f, 0.136f))
            .Moved(Rot(78f)), At(0, 0.006f, 0.005f) * at);
    }
}
