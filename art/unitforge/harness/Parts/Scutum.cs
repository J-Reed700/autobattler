using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A tall curved scutum gripped in <see cref="Hand"/> and grounded in front of the bearer: an iron face curved round
/// them, bound in a rim along all four edges, with glowing molten seams crossing at its middle. It is laid out in the
/// stance (see <see cref="StanceSpace"/>): its foot rests on the ground in front of the fist and its face looks along
/// <see cref="Facing"/>, whatever the clip does to the arm. The fist closes on a grip bar behind the face.
/// <see cref="Emblem"/> lays a four-point star over the crossing and <see cref="Boss"/> a round boss on that;
/// <see cref="Corners"/> sets a smaller star in each quarter of the face between the seams.
/// </summary>
public sealed record Scutum : IPart
{
    public string Hand { get; init; } = "hand.L";

    /// <summary>The way the face looks, in the stance; only its level part counts.</summary>
    public Vector3 Facing { get; init; } = new(0.25f, 0, 1f);

    public float Height { get; init; } = 1.2f;

    /// <summary>The face's width, round its curve.</summary>
    public float Width { get; init; } = 0.7f;

    /// <summary>The radius the face curves on.</summary>
    public float Curve { get; init; } = 0.55f;

    public float Thickness { get; init; } = 0.03f;

    /// <summary>How wide the molten seams are: two pixels at token size.</summary>
    public float Seam { get; init; } = 0.05f;

    public MaterialSlot Face { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Rim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Seams { get; init; } = MaterialSlot.Lava;

    /// <summary>The grip bar behind the face.</summary>
    public MaterialSlot Iron { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>A round boss over the seams' crossing, when set.</summary>
    public MaterialSlot? Boss { get; init; }

    /// <summary>A four-point star over the seams' crossing, its points running out along them, when set.</summary>
    public MaterialSlot? Emblem { get; init; }

    /// <summary>A small four-point star in each quarter of the face, between the seams, when set.</summary>
    public MaterialSlot? Corners { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 ahead = Vector3.Normalize(Facing with { Y = 0 }), across = Vector3.Cross(Vector3.UnitY, ahead);
        Matrix4x4 fist = Hands.Grip(u, Hand, -across);
        u.Rigid(Hand, Cyl(Iron, 0.014f, 0.16f, 8), fist);
        Vector3 grip = (fist * StanceSpace.Of(u, Hand)).Translation;
        Vector3 axis = new Vector3(grip.X, 0, grip.Z) - (ahead * (Curve - Thickness - 0.05f));
        var frame = new Matrix4x4(across.X, 0, across.Z, 0, 0, 1, 0, 0, ahead.X, 0, ahead.Z, 0, axis.X, 0, axis.Z, 1);
        Matrix4x4 at = StanceSpace.Unposed(u, Hand, frame);
        float sweep = Width / Curve * 180f / MathF.PI, r = Curve, t = Thickness;
        u.Rigid(Hand, Shell(Face, [V(r, 0.03f), V(r, Height - 0.03f)], t, sweep, null, 90f, 18), at);
        Vector2[] foot = [V(r + 0.005f, 0), V(r + 0.005f, 0.03f), V(r, 0.046f)], head = [V(r, Height - 0.046f), V(r + 0.005f, Height - 0.03f), V(r + 0.005f, Height)];
        foreach (Vector2[] band in new[] { foot, head })
        {
            u.Rigid(Hand, Shell(Rim, band, t + 0.013f, sweep, null, 90f, 18), at);
        }
        foreach (float side in new[] { -1f, 1f })
        {
            float a = (90f + (side * sweep / 2f)) * MathF.PI / 180f, mid = r - (t / 2f);
            Matrix4x4 edge = Matrix4x4.CreateRotationY((MathF.PI / 2f) - a) * At(mid * MathF.Cos(a), Height / 2f, mid * MathF.Sin(a));
            u.Rigid(Hand, Box(Rim, 0.045f, Height, t + 0.04f, 0.006f), edge * at);
        }
        u.Rigid(Hand, Box(Seams, Seam, Height - 0.08f, t + 0.008f, 0.004f), At(0, Height / 2f, r - (t / 2f)) * at);
        u.Rigid(Hand, Shell(Seams, [V(r + 0.004f, (Height - Seam) / 2f), V(r + 0.004f, (Height + Seam) / 2f)], t + 0.008f, sweep - 8f, null, 90f, 18), at);
        Matrix4x4 middle = Rot(90f) * At(0, Height / 2f, Curve + 0.002f) * at;
        if (Emblem is { } emblem)
        {
            float lift = Curve + 0.01f;
            u.Rigid(Hand, Wrap.Around(Stars.FourPoint(emblem, Width * 0.32f, 0.016f, 0.32f), lift), At(0, Height / 2f, lift) * at);
        }
        if (Boss is { } boss) BossOn(u, boss, middle);
        if (Corners is { } corners) CornerStars(u, corners, at);
    }

    /// <summary>A small star of <paramref name="slot"/> bent onto the face in the middle of each quarter between the seams.</summary>
    private void CornerStars(UnitBuild u, MaterialSlot slot, Matrix4x4 at)
    {
        float lift = Curve + 0.008f;
        foreach (float across in new[] { -1f, 1f })
        {
            foreach (float up in new[] { 0.25f, 0.75f })
            {
                Shape star = Stars.FourPoint(slot, Width * 0.11f, 0.014f, 0.34f).Moved(At(across * Width * 0.25f, 0, 0));
                u.Rigid(Hand, Wrap.Around(star, lift), At(0, Height * up, lift) * at);
            }
        }
    }

    /// <summary>
    /// A round boss over the crossing, <paramref name="middle"/> standing out of the face there: small enough that an
    /// <see cref="Emblem"/>'s points still run out round it.
    /// </summary>
    private void BossOn(UnitBuild u, MaterialSlot boss, Matrix4x4 middle) =>
        u.Rigid(Hand, Dome(boss, 0.06f, 0.05f, seg: 18), At(0, 0.02f, 0) * middle);
}
