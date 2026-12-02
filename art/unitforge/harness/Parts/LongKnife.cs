using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A fighting blade held in <see cref="Hand"/>, pointing along <see cref="Point"/>, a direction in the unit's stance: a
/// short wrapped grip, a crossguard and a pommel, and a flat blade drawn from <see cref="Outline"/>, by default a
/// slender single-edged knife whose spine runs straight to a dropped point. The blade leaves the thumb side of the
/// fist. Pose the arm so the blade stands off the forearm at a wide angle and clear of the body: a blade lying along a
/// forearm or across the chest merges with the arm into one shape at board size. The hand grips it (<see
/// cref="Hands.Grip"/>).
/// </summary>
public sealed record LongKnife : IPart
{
    /// <summary>
    /// The grip's half-length either side of the fist's centre, and where the blade starts past the fist.
    /// </summary>
    private const float Handle = 0.09f, Root = 0.1f;

    /// <summary>A knife: straight back to a dropped point, the edge curving up to meet it.</summary>
    public static Vector2[] Knife => [new(1f, 0f), new(0.9f, 0.72f), new(0.2f, 1f), new(-1f, 0.84f), new(-1f, 0f)];

    public string Hand { get; init; } = "hand.R";

    /// <summary>The way the blade points from the fist, in the unit's stance.</summary>
    public Vector3 Point { get; init; } = new(0f, -1f, 0f);

    /// <summary>
    /// The way the blade's flat turns as near as it can, in the unit's stance; the wrist rolls to carry it there.
    /// </summary>
    public Vector3 Face { get; init; } = new(0f, 0f, 1f);

    /// <summary>The blade's length past the guard and its width at the root.</summary>
    public Vector2 Blade { get; init; } = new(0.5f, 0.07f);

    /// <summary>
    /// The blade's outline as (across, along): across in half-widths, positive on the knuckle side, and along as a
    /// share of the length from the guard. Run it round from the guard on one side to the guard on the other.
    /// </summary>
    public IReadOnlyList<Vector2> Outline { get; init; } = Knife;

    public float Thickness { get; init; } = 0.016f;

    public MaterialSlot Steel { get; init; } = MaterialSlot.Bone;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    /// <summary>The guard and the pommel.</summary>
    public MaterialSlot Fittings { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The guard's span across the blade's root, beyond the blade's own width.</summary>
    public float Guard { get; init; } = 0.045f;

    /// <summary>
    /// The radius of a round cup guard over the fist, in the fittings' metal, as a fencer's rapier has; none when 0.
    /// </summary>
    public float Cup { get; init; }

    /// <summary>
    /// The material of a jagged shard hung a hand's width past the blade's tip, as if snapped off it; none by default.
    /// </summary>
    public MaterialSlot? Fragment { get; init; }

    /// <summary>An inlaid strip along the middle of the blade, when set.</summary>
    public MaterialSlot? Fuller { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 knife = Hold(u);
        if (Fragment is { } shard) u.Rigid(Hand, Slab(shard, Thickness, Thickness * 0.3f, Shard(Root + Blade.X + 0.07f,
            Blade.Y)), knife);
        if (Cup > 0f) u.Rigid(Hand, Ball(Fittings, Cup, 0.018f, Cup, 12, 5), At(0, Root - 0.03f, 0) * knife);
        u.Rigid(Hand, Tube(Grip, [new(0, -Handle, 0), new(0, Handle, 0)], 0.016f, 7), knife);
        u.Rigid(Hand, Ball(Fittings, 0.024f, 0.024f, 0.016f, 10, 5), At(0, -Handle - 0.018f, 0) * knife);
        u.Rigid(Hand, Box(Fittings, Blade.Y + Guard, 0.024f, Thickness + 0.018f, 0.005f), At(0, Root - 0.012f,
            0) * knife);
        float w = Blade.Y / 2f;
        u.Rigid(Hand, Slab(Steel, Thickness, Thickness * 0.3f, [.. Outline.Select(p => V(p.X * w,
            Root + (p.Y * Blade.X)))]), knife);
        if (Fuller is { } fuller) u.Rigid(Hand, Slab(fuller, Thickness + 0.006f, 0.002f, V(-w * 0.42f, Root + 0.02f),
            V(w * 0.42f, Root + 0.02f), V(w * 0.24f, Root + (Blade.X * 0.78f)), V(0f, Root + (Blade.X * 0.88f)),
            V(-w * 0.24f, Root + (Blade.X * 0.78f))), knife);
    }

    /// <summary>
    /// A snapped-off sliver: a jagged lozenge starting <paramref name="from"/> along the blade, as wide as the blade.
    /// </summary>
    private static Vector2[] Shard(float from, float width) =>
        [V(-width * 0.4f, from), V(width * 0.5f, from + 0.03f), V(width * 0.2f, from + 0.1f), V(-width * 0.1f,
            from + 0.14f), V(-width * 0.5f, from + 0.07f)];

    /// <summary>
    /// Closes <see cref="Hand"/> round the knife and turns the wrist to hold it, returning the knife's frame in the
    /// hand's bind space: +Y along the blade.
    /// </summary>
    private Matrix4x4 Hold(UnitBuild u)
    {
        Vector3 face = LimbFrame.InFrame(u, Hand, Hands.Grip(u, Hand, Point), Face);
        float roll = face.Z == 0f ? 90f : MathF.Atan(face.X / face.Z) * 180f / MathF.PI;
        return Hands.Grip(u, Hand, Point, roll);
    }
}
