using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// The Eclipse faction's champion crown: a black disc framed in a gilt ring and alternating rays standing square to the
/// viewer behind the head. Uses <see cref="ViewerFrame"/> so the disc stays centred behind the head regardless of head
/// turn.
/// </summary>
public sealed record LunarCorona : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public Vector3 Centre { get; init; } = new(0, 1.74f, -0.22f);

    /// <summary>Radius of the inner black disc.</summary>
    public float Radius { get; init; } = 0.23f;

    /// <summary>Length of the primary rays beyond the ring.</summary>
    public float Long { get; init; } = 0.14f;

    /// <summary>Length of the alternating secondary rays beyond the ring.</summary>
    public float Short { get; init; } = 0.11f;

    /// <summary>Number of rays around the ring (alternating long/short).</summary>
    public int Rays { get; init; } = 8;

    public MaterialSlot Disc { get; init; } = MaterialSlot.Abyss;

    public MaterialSlot Ring { get; init; } = MaterialSlot.Trim;

    public MaterialSlot RayA { get; init; } = MaterialSlot.Trim;

    public MaterialSlot RayB { get; init; } = MaterialSlot.Armor;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, Centre with { Z = 0 }, -Centre.Z);
        u.Rigid(Seat.Bone, Slab(Disc, 0.014f, 0.003f, Polygons.Regular(24, Radius)), frame);
        Vector3[] ring = Enumerable.Range(0, 33).Select(k =>
        {
            float a = MathF.Tau * k / 32f;
            return new Vector3((Radius + 0.006f) * MathF.Cos(a), (Radius + 0.006f) * MathF.Sin(a), 0.005f);
        }).ToArray();
        u.Rigid(Seat.Bone, Tube(Ring, ring, 0.016f, 6), frame);
        float root = Radius - 0.005f;
        for (int k = 0; k < Rays; k++)
        {
            float a = MathF.Tau * k / Rays, len = k % 2 == 0 ? Long : Short;
            MaterialSlot slot = k % 2 == 0 ? RayA : RayB;
            Shape ray = Slab(slot, 0.014f, 0.003f, V(-0.042f, 0), V(0.042f, 0), V(0.01f, len), V(-0.01f, len));
            Matrix4x4 place = Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f)) * At(root * MathF.Cos(a),
                root * MathF.Sin(a), -0.003f);
            u.Rigid(Seat.Bone, ray.Moved(place), frame);
        }
    }
}
