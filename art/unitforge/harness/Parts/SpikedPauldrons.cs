using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A domed pauldron on each shoulder (<see cref="DomePauldrons"/>) with a spike thrusting up and out from its crown.
/// Mounted symmetrically in viewer space so raised weapon arms never lift one pauldron into the neck.
/// </summary>
public sealed record SpikedPauldrons : IPart
{
    public Seat Seat { get; init; } = Seat.On("upper_arm.L");

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The spikes.</summary>
    public MaterialSlot Fittings { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        new DomePauldrons { Seat = Seat, Plate = Plate, Screen = true }.Attach(u);
        Vector3 l = Limbs.Head(u, "upper_arm.L"), r = Limbs.Head(u, "upper_arm.R");
        Vector3 mid = (l + r) * 0.5f, across = ScreenPlane.Across(u);
        float span = MathF.Max(0.18f, MathF.Abs(Vector3.Dot(l - r, across)) * 0.5f) + 0.05f;
        float baseY = MathF.Max(l.Y, r.Y) + 0.055f;
        foreach (float side in new[] { 1f, -1f })
        {
            Vector3 target = new Vector3(mid.X, baseY, mid.Z) + (across * (span * side));
            target.Y += ScreenPlane.Lift(u, target - mid);
            Matrix4x4 frame = ViewerFrame.On(u, "spine.003", StanceSpace.Unposed(u, "spine.003", target), 0f);
            u.Rigid("spine.003", Spike(Fittings, 0.022f, 0.10f, 5).Moved(Rot(0, 0, -40f * side)), frame);
        }
    }
}
