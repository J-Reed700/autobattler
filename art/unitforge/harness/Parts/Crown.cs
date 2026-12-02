using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A circlet ringing a helm's brim or a bare head, with five points across the front, tall and short in turn, leaning out so
/// they never cut into what they sit on. Fit it with the brim's centre and plan, or the head's own.
/// </summary>
public sealed record Crown : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Material { get; init; } = MaterialSlot.Gold;

    public required Vector3 Centre { get; init; }

    public required float Radius { get; init; }

    /// <summary>Stretches the ring front to back to match the helm.</summary>
    public required Vector2 Plan { get; init; }

    /// <summary>The tall points' height; the short points are three fifths of it.</summary>
    public required float Tall { get; init; }

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Shell(Material, [V(Radius, -0.004f), V(Radius, 0.02f)], 0.01f, 360f, Plan, 90f, 20), At(Centre));
        for (int k = -2; k <= 2; k++)
        {
            float a = (MathF.PI / 2) + (k * 0.55f), h = k % 2 == 0 ? Tall : Tall * 0.6f;
            Matrix4x4 lean = Rot(10) * Matrix4x4.CreateRotationY((MathF.PI / 2) - a);
            Vector3 at = Centre + new Vector3(Radius * MathF.Cos(a), 0.016f, Radius * Plan.Y * MathF.Sin(a));
            Seat.Rigid(u, Slab(Material, 0.008f, 0.002f, V(-0.015f, 0), V(0.015f, 0), V(0, h)).Moved(lean), At(at));
        }
    }
}
