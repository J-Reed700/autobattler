using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A spiked iron pot helm whose banded brim sits above the brows. Drawn to fit a <see cref="GoblinHead"/>.
/// </summary>
public sealed record PotHelm : IPart
{
    /// <summary>The brim's centre in the head's bind space, sitting cleanly above the brows.</summary>
    public static readonly Vector3 Brim = new(0, 1.734f, -0.01f);

    /// <summary>The helm is deeper front to back than it is wide.</summary>
    public static readonly Vector2 Plan = new(1f, 1.1f);

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Metal { get; init; } = MaterialSlot.Armor;

    /// <summary>The brim band and the spike.</summary>
    public MaterialSlot Band { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 brim = At(Brim);
        Seat.Rigid(u, Dome(Metal, 0.088f, 0.062f, seg: 16, ellipse: Plan), brim);
        Seat.Rigid(u, Shell(Band, [V(0.09f, -0.008f), V(0.093f, 0.01f)], 0.014f, 360f, Plan, 90f, 18), brim);
        Seat.Rigid(u, Spike(Band, 0.018f, 0.07f, 6), At(0, 0.056f, 0) * brim);
    }
}
