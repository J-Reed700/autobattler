using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Massive anvil-shaped pauldrons on both shoulders: a broad flared iron anvil crown with upturned gold horns over a
/// domed shoulder plate, seated on the collarbones (<see cref="Seat"/>) so they stay level even when an arm is raised.
/// <see cref="Double"/> adds a stepped outer shoulder guard rimmed in gold while keeping the upper-arm joint clear.
/// </summary>
public sealed record AnvilPauldrons : IPart
{
    private static readonly Vector3 Joint = new(0.245f, 1.515f, -0.055f);

    public Seat Seat { get; init; } = Seat.On("shoulder.L");

    public MaterialSlot Plate { get; init; } = MaterialSlot.Plate;

    /// <summary>The anvil horns and trim bands.</summary>
    public MaterialSlot Horns { get; init; } = MaterialSlot.Gold;

    /// <summary>Scales the pauldrons about the shoulder joint.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>Adds a stepped outer shoulder plate edged in gold for an elite rank.</summary>
    public bool Double { get; init; }

    /// <summary>Mirrored bind-space offset from the shoulder joint (+X shifts both pauldrons outward, +Y raises both).</summary>
    public Vector3 Offset { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 joint = Joint + Offset;
        Matrix4x4 grow = Matrix4x4.CreateScale(Size, joint);
        Matrix4x4 seat = Rot(0, 0, -20f) * At(joint) * grow;
        Seat.Pair(u, Dome(Plate, 0.135f, 0.095f, seg: 16, lip: 0.015f), seat);
        Vector2[] anvil =
        [
            V(-0.105f, 0.02f), V(0.11f, 0.02f), V(0.085f, 0.075f), V(0.175f, 0.14f),
            V(0.15f, 0.17f), V(-0.12f, 0.17f), V(-0.145f, 0.135f), V(-0.08f, 0.075f),
        ];
        Seat.Pair(u, Slab(Plate, 0.175f, 0.016f, anvil), At(0.015f, 0.028f, 0) * seat);
        Seat.Pair(u, Spike(Horns, 0.036f, 0.105f, 6).Moved(Rot(0, 0, -76f)), At(0.14f, 0.16f, 0) * seat);
        Seat.Pair(u, Spike(Horns, 0.03f, 0.07f, 6).Moved(Rot(0, 0, 76f)), At(-0.115f, 0.155f, 0) * seat);
        if (Double)
        {
            Matrix4x4 step = Rot(0, 0, -28f) * At(joint + new Vector3(0.055f, -0.035f, 0)) * grow;
            Seat.Pair(u, Dome(Plate, 0.145f, 0.085f, seg: 16, lip: 0.018f), step);
            Seat.Pair(u, Shell(Horns, [V(0.144f, -0.02f), V(0.149f, 0.002f)], 0.012f, 360f, null, 90f, 16), step);
        }
    }
}
