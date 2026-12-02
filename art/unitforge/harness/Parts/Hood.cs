using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A deep hood over a hemmed shoulder mantle. The back of the hood and its brow are two bands of one surface, so the cowl
/// closes over the crown and its rim sits low on the forehead while the face stays open from brow to chin. Drawn to frame a
/// <see cref="SageHead"/>; the mantle rides the upper chest.
/// </summary>
public sealed record Hood : IPart
{
    private static readonly Vector2 Plan = new(1f, 1.12f);

    private static readonly Vector2 MantlePlan = new(1f, 0.72f);

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Hide;

    /// <summary>The mantle's hem.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Vector2[] crown = [V(0.106f, 1.755f), V(0.09f, 1.795f), V(0.062f, 1.82f), V(0.03f, 1.834f), V(0.004f, 1.838f)];
        Vector2[] back = [V(0.125f, 1.5f), V(0.118f, 1.6f), V(0.114f, 1.7f), .. crown];
        Vector2[] brow = [V(0.108f, 1.745f), .. crown];
        Seat.Rigid(u, Shell(Cloth, back, 0.014f, 206f, Plan, 270f, 16), At(0, 0, -0.03f));
        Seat.Rigid(u, Shell(Cloth, brow, 0.014f, 154f, Plan, 90f, 12), At(0, 0, -0.03f));
        Vector3[] rim = [new(0.108f, 1.53f, 0.02f), new(0.104f, 1.62f, 0.028f), new(0.096f, 1.69f, 0.042f), new(0.072f, 1.735f, 0.066f), new(0.038f, 1.752f, 0.082f), new(0, 1.757f, 0.088f)];
        Seat.Rigid(u, Tube(Cloth, [.. rim, .. rim.Reverse().Skip(1).Select(p => p with { X = -p.X })], 0.012f, 6), Id);
        Vector2[] mantle = [V(0.235f, 1.33f), V(0.22f, 1.42f), V(0.17f, 1.5f), V(0.1f, 1.53f)];
        u.Rigid("spine.003", Shell(Cloth, mantle, 0.014f, 360f, MantlePlan, 90f, 18), At(0, 0, -0.02f));
        u.Rigid("spine.003", Shell(Trim, [V(0.236f, 1.322f), V(0.236f, 1.342f)], 0.012f, 360f, MantlePlan, 90f, 18), At(0, 0, -0.02f));
    }
}
