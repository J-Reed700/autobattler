using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An eclipse corona hung behind the head in the viewer's plane: a black moon disc edged by a burning ring and
/// ringed by alternating long and short rays. Laid out in <see cref="ViewerFrame"/> so it stands square behind the
/// head whatever way the head turns.
/// </summary>
public sealed record Corona : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The corona's centre in the bone's bind space; its Z sets how far behind the head it sits.</summary>
    public Vector3 Centre { get; init; } = new(0f, 1.72f, -0.22f);

    /// <summary>The black moon disc's radius.</summary>
    public float Radius { get; init; } = 0.19f;

    /// <summary>The black disc in the middle.</summary>
    public MaterialSlot Disc { get; init; } = MaterialSlot.Abyss;

    /// <summary>The burning ring round the disc's rim, when set.</summary>
    public MaterialSlot? Rim { get; init; } = MaterialSlot.Lava;

    /// <summary>The rays radiating from the disc.</summary>
    public MaterialSlot Rays { get; init; } = MaterialSlot.Trim;

    /// <summary>Total number of alternating long and short rays around the ring.</summary>
    public int RayCount { get; init; } = 16;

    /// <summary>Length of the long rays past the disc's rim.</summary>
    public float Long { get; init; } = 0.14f;

    /// <summary>Length of the short rays past the disc's rim.</summary>
    public float Short { get; init; } = 0.08f;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, Centre with { Z = 0f }, -Centre.Z);
        u.Rigid(Seat.Bone, Slab(Disc, 0.016f, 0.004f, Polygons.Regular(24, Radius)), At(0f, 0f, 0.004f) * frame);
        if (Rim is { } rim)
            u.Rigid(Seat.Bone, Slab(rim, 0.014f, 0.003f, Polygons.Regular(24, Radius + 0.024f)), At(0f, 0f,
                -0.004f) * frame);
        float root = Radius + 0.016f;
        for (int k = 0; k < RayCount; k++)
        {
            float a = MathF.Tau * k / RayCount, len = k % 2 == 0 ? Long : Short;
            Shape ray = Shape.BladeSlab(Rays, [V(-0.032f, 0f), V(0.032f, 0f), V(0.010f, len), V(-0.010f, len)], 0.014f);
            u.Rigid(Seat.Bone, ray.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f)) * At(root * MathF.Cos(a),
                root * MathF.Sin(a), -0.006f)), frame);
        }
    }
}
