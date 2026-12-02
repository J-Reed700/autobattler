using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Cyber shin guards on both legs of the standard rig: a curved greave down the front of each shin from the knee to the
/// ankle, a cuff round the ankle, and a piston on the outer side of the calf driving down into the cuff.
/// <see cref="Knees"/> adds a domed plate over each knee for a fully plated leg.
/// </summary>
public sealed record ShinGuards : IPart
{
    /// <summary>The ankle on the left shin in bind space, where the greave's foot sits.</summary>
    private static readonly Vector3 Ankle = new(0.089f, 0.104f, -0.036f);

    /// <summary>The greave's profile as (radius, height above the ankle), ankle to knee.</summary>
    private static Vector2[] Greave => [V(0.047f, 0.05f), V(0.05f, 0.16f), V(0.056f, 0.28f), V(0.06f, 0.36f), V(0.054f, 0.4f)];

    public Seat Seat { get; init; } = Seat.On("shin.L");

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The ankle cuff and the piston.</summary>
    public MaterialSlot Works { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>How far round the front of the shin the greave wraps, in degrees.</summary>
    public float Sweep { get; init; } = 150f;

    /// <summary>Scales the greave's girth: above 1 it stands out from the shin as a broad plate rather than a sleeve.</summary>
    public float Girth { get; init; } = 1f;

    /// <summary>When set, a domed plate of this material covers each knee.</summary>
    public MaterialSlot? Knees { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 shin = Rot(4.7f) * At(Ankle);
        float side = 0.064f * Girth;
        Seat.Pair(u, Shell(Plate, [.. Greave.Select(p => p with { X = p.X * Girth })], 0.014f, Sweep, new(1f, 1.1f), 90f, 12), shin);
        Seat.Pair(u, Shell(Works, [V(0.05f, 0.005f), V(0.05f, 0.045f)], 0.012f, 360f, null, 90f, 12), shin);
        Seat.Pair(u, Cyl(Works, 0.018f, 0.12f, 8), At(side, 0.25f, -0.022f) * shin);
        Seat.Pair(u, Tube(Works, [new(side, 0.19f, -0.022f), new(0.058f, 0.03f, -0.02f)], 0.01f, 6), shin);
        if (Knees is { } knee) Seat.Pair(u, Dome(knee, 0.088f, 0.046f, seg: 12).Moved(Rot(80)), At(0.089f, 0.52f, 0.05f));
    }
}
