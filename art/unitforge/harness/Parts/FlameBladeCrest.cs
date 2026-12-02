using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A fan of flame-shaped blades standing on a helm's crown, all flat to the viewer: one tall blade in the middle and a
/// shorter, outward-leaning one either side, each leaf-shaped with its tip curling a little away from the centre. The
/// pair match left and right, so the crest is symmetric by construction. Seat it at the crown of the helm it stands on.
/// </summary>
public sealed record FlameBladeCrest : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The crown of the helm, where the blades' feet are sunk.</summary>
    public Vector3 Crown { get; init; } = new(0, 1.83f, 0.01f);

    public MaterialSlot Metal { get; init; } = MaterialSlot.Gold;

    /// <summary>How far the middle blade rises above the crown.</summary>
    public float Height { get; init; } = 0.25f;

    /// <summary>The degrees each side blade leans out from upright.</summary>
    public float Lean { get; init; } = 32f;

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Slab(Metal, 0.03f, 0.008f, Flame(Height, 1f)), At(Crown));
        foreach (float side in new[] { 1f, -1f })
        {
            Matrix4x4 lean = Rot(0, 0, -side * Lean) * At(Crown + new Vector3(side * 0.03f, -0.01f, 0));
            Seat.Rigid(u, Slab(Metal, 0.03f, 0.008f, Flame(Height * 0.72f, side)), lean);
        }
    }

    /// <summary>
    /// A flame's outline in the viewer's plane, foot at the origin, its tip curling toward <paramref name="curl"/>.
    /// </summary>
    private static Vector2[] Flame(float h, float curl) =>
    [
        V(-0.03f, -0.02f), V(0.03f, -0.02f), V(0.036f, h * 0.3f), V(0.024f + (0.01f * curl), h * 0.62f),
        V(0.012f + (0.03f * curl), h), V(-0.012f + (0.004f * curl), h * 0.66f), V(-0.034f, h * 0.35f),
    ];
}
