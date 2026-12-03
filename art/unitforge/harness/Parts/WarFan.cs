using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A rigid semicircular war-fan gripped in <see cref="Hand"/>, pointing along <see cref="Point"/> with its flat turned
/// toward <see cref="Face"/> in the unit's stance: a wrapped handle inside the fist, a gilded hinge ferrule, radial
/// ribs across a cloth semicircle leaf, and a glowing outer rim. Options add metal-shod ribs and solar flame rays
/// along the arc for higher tiers.
/// </summary>
public sealed record WarFan : IPart
{
    private const int ArcSteps = 12;

    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction the fan's spine points from the fist in the unit's stance.</summary>
    public Vector3 Point { get; init; } = new(-0.7f, 0.7f, 0.1f);

    /// <summary>Direction the fan's flat faces in the unit's stance.</summary>
    public Vector3 Face { get; init; } = Vector3.UnitZ;

    /// <summary>Radius of the fan leaf from the ferrule.</summary>
    public float Radius { get; init; } = 0.28f;

    /// <summary>Total angular span of the fan, in degrees.</summary>
    public float Span { get; init; } = 136f;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    public MaterialSlot Fittings { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Leaf { get; init; } = MaterialSlot.Cloth;

    public MaterialSlot Ribs { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Edge { get; init; } = MaterialSlot.Lava;

    /// <summary>Optional burning solar ray points along the outer rim for champion rank.</summary>
    public bool Rays { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = StanceSpace.TurnedToward(u, Hand, Hands.Grip(u, Hand, Point), Face);
        u.Rigid(Hand, Tube(Grip, [new(0f, -0.09f, 0f), new(0f, 0.08f, 0f)], 0.016f, 7), fist);
        u.Rigid(Hand, Ball(Fittings, 0.024f, 8), At(0f, -0.105f, 0f) * fist);
        u.Rigid(Hand, Cyl(Fittings, 0.028f, 0.04f, 10), At(0f, 0.09f, 0f) * fist);
        Matrix4x4 hub = At(0f, 0.11f, 0f) * fist;
        float half = Span * 0.5f * MathF.PI / 180f;
        AttachLeaf(u, hub, half);
        AttachRibs(u, hub, half);
        if (Rays) AttachRays(u, hub, half);
    }

    private void AttachLeaf(UnitBuild u, Matrix4x4 hub, float half)
    {
        var leaf = new List<Vector2>(ArcSteps + 3) { V(0f, 0f) };
        for (int k = 0; k <= ArcSteps; k++)
        {
            float a = (MathF.PI * 0.5f) - half + (2f * half * k / ArcSteps);
            leaf.Add(V(Radius * MathF.Cos(a), Radius * MathF.Sin(a)));
        }
        u.Rigid(Hand, Slab(Leaf, 0.014f, 0.004f, [.. leaf]), hub);
        var rim = new List<Vector2>((ArcSteps + 1) * 2);
        for (int k = 0; k <= ArcSteps; k++)
        {
            float a = (MathF.PI * 0.5f) - half + (2f * half * k / ArcSteps);
            rim.Add(V((Radius + 0.022f) * MathF.Cos(a), (Radius + 0.022f) * MathF.Sin(a)));
        }
        for (int k = ArcSteps; k >= 0; k--)
        {
            float a = (MathF.PI * 0.5f) - half + (2f * half * k / ArcSteps);
            rim.Add(V((Radius - 0.028f) * MathF.Cos(a), (Radius - 0.028f) * MathF.Sin(a)));
        }
        u.Rigid(Hand, Slab(Edge, 0.018f, 0.003f, [.. rim]), hub);
    }

    private void AttachRibs(UnitBuild u, Matrix4x4 hub, float half)
    {
        for (int k = 0; k < 5; k++)
        {
            float a = (MathF.PI * 0.5f) - half + (2f * half * k / 4f);
            Vector3 tip = new(Radius * 0.92f * MathF.Cos(a), Radius * 0.92f * MathF.Sin(a), 0f);
            u.Rigid(Hand, Tube(Ribs, [Vector3.Zero, tip], [0.013f, 0.01f], 6, 0.5f, Vector3.UnitZ), hub);
        }
        u.Rigid(Hand, Ball(Fittings, 0.032f, 0.032f, 0.022f, 10, 6), hub);
    }

    private void AttachRays(UnitBuild u, Matrix4x4 hub, float half)
    {
        for (int k = 0; k < 5; k++)
        {
            float a = (MathF.PI * 0.5f) - (half * 0.85f) + (2f * half * 0.85f * k / 4f);
            float r = Radius + 0.015f;
            Shape ray = Slab(Edge, 0.014f, 0.003f, V(-0.022f, 0f), V(0.022f, 0f), V(0f, 0.085f));
            u.Rigid(Hand, ray.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI * 0.5f)) * At(r * MathF.Cos(a),
                r * MathF.Sin(a), 0f)), hub);
        }
    }
}
