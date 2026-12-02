using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A thin, aerodynamic cyber-kinetic dorsal blade fin seated on a helm's midline: a narrow swept dorsal blade (under
/// 0.04m thick so it reads as a crisp fin head-on rather than a wide cone) mounted on a stepped trim rail plinth on
/// the crown, edged along its swept leading spine in trim.
/// </summary>
public sealed record VectorCrest : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>Where the crest's mounting plinth sits in the seat's bind space.</summary>
    public Vector3 Crown { get; init; } = Greathelm.Crown;

    /// <summary>The crest's main fin material.</summary>
    public MaterialSlot Metal { get; init; } = MaterialSlot.Armor;

    /// <summary>The mounting plinth and swept leading-edge bezel material.</summary>
    public MaterialSlot Edge { get; init; } = MaterialSlot.Trim;

    /// <summary>How far the crest rises above the crown, in metres.</summary>
    public float Height { get; init; } = 0.22f;

    /// <summary>Full blade thickness across the midline (head-on width), in metres.</summary>
    public float Thickness { get; init; } = 0.036f;

    public void Attach(UnitBuild u)
    {
        float h = Height, t = MathF.Min(Thickness, 0.044f);
        Matrix4x4 at = At(Crown);
        Seat.Rigid(u, Box(Edge, 0.068f, 0.028f, 0.175f, 0.005f), At(0f, -0.012f, -0.025f) * at);

        Vector2[] blade =
        [
            V(-0.055f, -0.015f),
            V(-0.005f, h * 0.52f),
            V(0.09f, h),
            V(0.155f, h * 0.84f),
            V(0.105f, h * 0.36f),
            V(0.12f, -0.015f),
        ];
        Seat.Rigid(u, Slab(Metal, t, 0.006f, blade), Rot(0f, 90f, 0f) * at);

        Vector2[] bezel =
        [
            V(-0.068f, -0.01f),
            V(-0.015f, h * 0.56f),
            V(0.088f, h * 1.03f),
            V(0.104f, h * 0.94f),
            V(0.01f, h * 0.48f),
            V(-0.042f, -0.01f),
        ];
        Seat.Rigid(u, Slab(Edge, t * 0.72f, 0.004f, bezel), Rot(0f, 90f, 0f) * at);
    }
}
