using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A knight's sword raised from <see cref="Hand"/> along <see cref="Aim"/> in the unit's stance: a straight blade tapering
/// to its point, a broad straight crossguard with rounded ends, a hand-and-a-half grip and a wheel pommel. The fittings
/// are gilded by default. Shorten it and iron its fittings for a plain arming sword; set <see cref="Star"/> for a
/// signature blade whose guard is the faction's four-point star round a burning gem, or widen it for a broad blade. The
/// hand grips it (<see cref="Hands.Grip"/>).
/// </summary>
public sealed record GildedLongsword : IPart
{
    /// <summary>Where the guard sits along the haft from the middle of the fist.</summary>
    private const float GuardY = 0.1f;

    public string Hand { get; init; } = "hand.R";

    public Vector3 Aim { get; init; } = new(-0.45f, 1f, 0.35f);

    public float Roll { get; init; }

    /// <summary>When set, the fist turns about the grip so the blade's flat faces this way in the stance, after <see cref="Roll"/>.</summary>
    public Vector3? Facing { get; init; }

    public float Size { get; init; } = 1f;

    /// <summary>The blade from the guard to the point, before <see cref="Size"/>.</summary>
    public float Length { get; init; } = 0.86f;

    /// <summary>The blade's half-width at the guard.</summary>
    public float Width { get; init; } = 0.032f;

    /// <summary>How far each quillon reaches from the middle of the guard.</summary>
    public float Quillons { get; init; } = 0.13f;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    /// <summary>The crossguard and the pommel.</summary>
    public MaterialSlot Fittings { get; init; } = MaterialSlot.Gold;

    /// <summary>When set, the guard is a four-point star of the fittings with a gem of this slot burning at its heart.</summary>
    public MaterialSlot? Star { get; init; }

    /// <summary>When set, a strip of this slot is inlaid down the middle of the blade from the guard.</summary>
    public MaterialSlot? Fuller { get; init; }

    /// <summary>A plate mitt of this slot closed over the fingers, when set, so the fist reads as one clean block round the hilt.</summary>
    public MaterialSlot? Mitt { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 grip = Hands.Grip(u, Hand, Aim, Roll);
        if (Facing is { } facing) grip = StanceSpace.TurnedToward(u, Hand, grip, facing);
        Matrix4x4 fist = Matrix4x4.CreateScale(Size) * grip;
        if (Mitt is { } mitt) u.Rigid(Hand, Ball(mitt, 0.064f, 0.072f, 0.064f, 14, 7), fist);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.115f, 0), new(0, 0.09f, 0)], 0.016f, 7), fist);
        u.Rigid(Hand, Cyl(Fittings, 0.034f, 0.024f, 14).Moved(Rot(90)), At(0, -0.135f, 0) * fist);
        if (Star is { } gem) StarGuard(u, gem, fist);
        else CrossGuard(u, fist);
        float root = GuardY + 0.015f, tip = root + Length, shoulder = root + (Length * 0.82f), narrow = Width * 0.8125f;
        Vector2[] blade = [V(-Width, root), V(Width, root), V(narrow, shoulder), V(0, tip), V(-narrow, shoulder)];
        u.Rigid(Hand, Slab(Blade, 0.012f, 0.004f, blade), fist);
        if (Fuller is { } fuller)
        {
            float w = Width * 0.42f, end = root + (Length * 0.7f);
            u.Rigid(Hand, Slab(fuller, 0.016f, 0.003f, V(-w, root), V(w, root), V(w * 0.6f, end), V(0, end + 0.04f), V(-w * 0.6f, end)), fist);
        }
    }

    /// <summary>The plain guard: a straight bar with rounded ends and a block over the blade's root.</summary>
    private void CrossGuard(UnitBuild u, Matrix4x4 fist)
    {
        float q = Quillons, h = q * 6f / 13f;
        Vector3[] guard = [new(-q, GuardY + 0.006f, 0), new(-h, GuardY, 0), new(0, GuardY, 0), new(h, GuardY, 0), new(q, GuardY + 0.006f, 0)];
        u.Rigid(Hand, Tube(Fittings, guard, [0.017f, 0.013f, 0.016f, 0.013f, 0.017f], 6), fist);
        u.Rigid(Hand, Box(Fittings, 0.05f, 0.04f, 0.03f, 0.008f), At(0, GuardY + 0.004f, 0) * fist);
    }

    /// <summary>
    /// The signature guard: a four-point star flat in the blade's plane, its side points the quillons, its top point
    /// running up over the blade's root and its short foot over the grip, with a gem of <paramref name="gem"/> through its heart.
    /// </summary>
    private void StarGuard(UnitBuild u, MaterialSlot gem, Matrix4x4 fist)
    {
        float q = Quillons, w = 0.03f, up = GuardY + 0.11f, down = GuardY - 0.035f;
        Vector2[] star = [V(0, up), V(w, GuardY + w), V(q, GuardY), V(w, GuardY - w), V(0, down), V(-w, GuardY - w), V(-q, GuardY), V(-w, GuardY + w)];
        u.Rigid(Hand, Slab(Fittings, 0.032f, 0.006f, star), fist);
        u.Rigid(Hand, Ball(gem, 0.02f, 0.02f, 0.021f, 10, 6), At(0, GuardY + 0.004f, 0) * fist);
    }
}
