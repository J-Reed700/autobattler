using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A curved mantis talon-scythe gripped in <see cref="Hand"/>, pointing along <see cref="Point"/> with its flat turned
/// toward <see cref="Face"/>. A wrapped hilt, pommel and guard clearly separate the fist from the sweeping blade.
/// </summary>
public sealed record TalonBlade : IPart
{
    private const int Steps = 9;

    public string Hand { get; init; } = "hand.R";

    public Vector3 Point { get; init; } = new(-0.4f, -0.9f, 0.2f);

    public Vector3 Face { get; init; } = new(0f, 0f, 1f);

    public float Length { get; init; } = 0.66f;

    public float Width { get; init; } = 0.068f;

    public float Curve { get; init; } = 0.16f;

    /// <summary>Direction of curvature in the blade's X axis (+1 or -1 to bow outward/inward symmetrically).</summary>
    public float BendSign { get; init; } = 1f;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Fittings { get; init; } = MaterialSlot.Armor;

    /// <summary>Optional socket/collar accent above the guard.</summary>
    public MaterialSlot? Collar { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hold(u);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.062f, 0), new(0, 0.088f, 0)], 0.015f, 7), fist);
        u.Rigid(Hand, Ball(Fittings, 0.021f, 0.018f, 0.015f, 10, 5), At(0, -0.072f, 0) * fist);
        u.Rigid(Hand, Box(Fittings, Width + 0.036f, 0.024f, 0.032f, 0.005f), At(0, 0.095f, 0) * fist);
        if (Collar is { } c) u.Rigid(Hand, Box(c, Width * 0.9f, 0.05f, 0.022f, 0.004f), At(0, 0.132f, 0) * fist);
        Vector2[] outer = Edge(1f), inner = Edge(-1f);
        u.Rigid(Hand, Slab(Blade, 0.015f, 0.004f, [.. outer, .. inner.Reverse()]), fist);
    }

    private Vector2[] Edge(float side)
    {
        var pts = new Vector2[Steps];
        for (int k = 0; k < Steps; k++)
        {
            float t = k / (Steps - 1f);
            float half = Width * 0.5f * (1f - (0.85f * MathF.Pow(t, 2.1f)));
            float x = (BendSign * Curve * t * t) + (side * half);
            pts[k] = V(x, 0.105f + (Length * t));
        }
        return pts;
    }

    private Matrix4x4 Hold(UnitBuild u)
    {
        Vector3 face = LimbFrame.InFrame(u, Hand, Hands.Grip(u, Hand, Point), Face);
        float roll = MathF.Atan2(face.X, face.Z) * 180f / MathF.PI;
        return Hands.Grip(u, Hand, Point, roll);
    }
}
