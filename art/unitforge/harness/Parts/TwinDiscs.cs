using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Overlapping solar sun disc and umbral black-moon disc hovering squarely above the head in <see cref="ViewerFrame"/>:
/// the sun glows in <see cref="Sun"/> and the black moon in <see cref="Moon"/> ringed with <see cref="MoonRim"/>.
/// </summary>
public sealed record TwinDiscs : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>Centre between the twin discs above the head in bind space.</summary>
    public Vector3 Centre { get; init; } = new(0, 2.04f, -0.02f);

    /// <summary>Radius of each disc.</summary>
    public float Radius { get; init; } = 0.135f;

    /// <summary>Horizontal separation from midline to each disc's centre (smaller means more overlap).</summary>
    public float Offset { get; init; } = 0.095f;

    public MaterialSlot Sun { get; init; } = MaterialSlot.Lava;

    /// <summary>Optional ring around the solar disc.</summary>
    public MaterialSlot? SunRim { get; init; } = MaterialSlot.Lava;

    /// <summary>The black moon disc; use an emissive pitch-black slot so the astral disc hovers cleanly.</summary>
    public MaterialSlot Moon { get; init; } = MaterialSlot.Plinth;

    public MaterialSlot MoonRim { get; init; } = MaterialSlot.Energy;

    /// <summary>Optional four diagonal solar rays on the sun disc for higher tiers.</summary>
    public bool SolarRays { get; init; }

    /// <summary>Optional central behind-the-head stem mounting the twin discs without temple protrusions.</summary>
    public MaterialSlot? Cradle { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, Centre with { Z = 0 }, -Centre.Z);
        if (Cradle is { } cradle)
        {
            Vector3[] ring = [.. Enumerable.Range(0, 25).Select(k =>
            {
                float a = MathF.Tau * k / 24f;
                return new Vector3(0.14f * MathF.Cos(a), -0.2f + (0.17f * MathF.Sin(a)), -0.045f);
            })];
            u.Rigid(Seat.Bone, Tube(cradle, ring, 0.011f, 6), frame);
        }
        Matrix4x4 sunAt = At(-Offset, 0, -0.012f) * frame;
        Matrix4x4 moonAt = At(Offset, 0, 0.014f) * frame;
        u.Rigid(Seat.Bone, Slab(Sun, 0.014f, 0.003f, Polygons.Regular(24, Radius)), sunAt);
        if (SunRim is { } sRim) u.Rigid(Seat.Bone, Tube(sRim, Circle(Radius + 0.004f, 0.004f), 0.012f, 6), sunAt);
        if (SolarRays)
        {
            for (int k = 0; k < 4; k++)
            {
                float a = (k * MathF.PI / 2f) + (MathF.PI / 4f);
                Shape ray = Slab(SunRim ?? Sun, 0.012f, 0.003f, V(-0.026f, 0), V(0.026f, 0), V(0, 0.07f));
                Matrix4x4 at = Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f)) * At((Radius - 0.01f) * MathF.Cos(a),
                    (Radius - 0.01f) * MathF.Sin(a), -0.006f);
                u.Rigid(Seat.Bone, ray.Moved(at), sunAt);
            }
        }
        u.Rigid(Seat.Bone, Slab(Moon, 0.014f, 0.003f, Polygons.Regular(24, Radius)), moonAt);
        u.Rigid(Seat.Bone, Tube(MoonRim, Circle(Radius + 0.005f, 0.005f), 0.014f, 6), moonAt);
    }

    private static Vector3[] Circle(float r, float z) =>
        [.. Enumerable.Range(0, 29).Select(k => new Vector3(r * MathF.Cos(MathF.Tau * k / 28f),
            r * MathF.Sin(MathF.Tau * k / 28f), z))];
}
