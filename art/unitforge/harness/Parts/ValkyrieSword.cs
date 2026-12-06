using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An elongated kinetic valkyrie broadsword gripped in <see cref="Hand"/> along <see cref="Aim"/>: a long two-handed
/// grip with faceted pommel, swept chevron crossguard, and a straight double-edged tapering blade. Options add a
/// central fuller strip and guard side-wings for an elite, and a radiant glowing core fuller for a champion.
/// </summary>
public sealed record ValkyrieSword : IPart
{
    private const float GripRadius = 0.016f;

    public string Hand { get; init; } = "hand.R";

    /// <summary>The direction from pommel to tip in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.28f, 0.94f, 0.18f);

    /// <summary>The direction the blade's flat faces in the stance.</summary>
    public Vector3 Facing { get; init; } = new(0.25f, 0.15f, 0.95f);

    /// <summary>Length of the blade past the crossguard.</summary>
    public float Length { get; init; } = 0.94f;

    /// <summary>Half-width of the blade at the crossguard.</summary>
    public float Width { get; init; } = 0.044f;

    /// <summary>Length of the hilt extending behind the fist.</summary>
    public float Below { get; init; } = 0.22f;

    /// <summary>Span of each crossguard wing from the midline.</summary>
    public float Quillons { get; init; } = 0.13f;

    /// <summary>Optional inlaid fuller strip down the blade's centre.</summary>
    public MaterialSlot? Fuller { get; init; }

    /// <summary>Adds secondary swept guard plates above the crossguard, for an elite.</summary>
    public bool Winged { get; init; }

    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Guard { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Haft { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 grip = Hands.Grip(u, Hand, Vector3.Normalize(Aim));
        grip = StanceSpace.TurnedToward(u, Hand, grip, Facing);
        AttachHilt(u, grip);
        AttachBlade(u, grip);
    }

    private void AttachHilt(UnitBuild u, Matrix4x4 grip)
    {
        u.Rigid(Hand, Tube(Haft, [new(0, -Below, 0), new(0, 0.1f, 0)], GripRadius, 8), grip);
        u.Rigid(Hand, Box(Guard, 0.05f, 0.036f, 0.04f, 0.008f), At(0f, -Below - 0.015f, 0f) * grip);
        float q = Quillons;
        Vector2[] guard = [V(-q, 0.12f), V(-q * 0.45f, 0.085f), V(q * 0.45f, 0.085f), V(q, 0.12f),
            V(q * 0.72f, 0.145f), V(0f, 0.115f), V(-q * 0.72f, 0.145f)];
        u.Rigid(Hand, Slab(Guard, 0.03f, 0.005f, guard), grip);
        if (Winged)
        {
            Vector2[] wings = [V(-q * 0.65f, 0.105f), V(q * 0.65f, 0.105f), V(q * 0.92f, 0.175f),
                V(q * 0.42f, 0.185f), V(-q * 0.42f, 0.185f), V(-q * 0.92f, 0.175f)];
            u.Rigid(Hand, Slab(Blade, 0.032f, 0.005f, wings), grip);
        }
    }

    private void AttachBlade(UnitBuild u, Matrix4x4 grip)
    {
        float root = 0.12f, top = root + Length, shoulder = root + (Length * 0.8f);
        float w = Width, wMid = w * 0.82f;
        Vector2[] blade = [V(-w, root), V(w, root), V(wMid, shoulder), V(0f, top), V(-wMid, shoulder)];
        u.Rigid(Hand, Shape.BladeSlab(Blade, blade, 0.016f), grip);
        if (Fuller is { } fuller)
        {
            float fw = w * 0.46f, start = root + 0.05f, end = root + (Length * 0.74f);
            Vector2[] strip = [V(-fw, start), V(fw, start), V(fw * 0.65f, end),
                V(0f, end + 0.06f), V(-fw * 0.65f, end)];
            u.Rigid(Hand, Shape.Inlay(fuller, strip, 0.018f), grip);
        }
    }
}
