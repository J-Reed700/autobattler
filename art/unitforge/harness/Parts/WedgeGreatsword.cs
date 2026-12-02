using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A chisel-tipped wedge greatsword gripped in <see cref="Hand"/> along <see cref="Aim"/>: a heavy tapered blade
/// widening into a flat wedge tip, with a racing stripe down the fuller, an angular crossguard, and a faceted pommel.
/// Options add reinforcing blade bands for an elite and an energised glowing wedge edge for a champion.
/// </summary>
public sealed record WedgeGreatsword : IPart
{
    private const float GripRadius = 0.016f;

    public string Hand { get; init; } = "hand.R";

    /// <summary>The direction from pommel to tip in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.58f, 0.82f, 0.25f);

    /// <summary>The direction the blade's flat faces in the stance.</summary>
    public Vector3 Facing { get; init; } = new(0.25f, 0.2f, 0.95f);

    /// <summary>Length of the blade past the guard.</summary>
    public float Length { get; init; } = 0.88f;

    /// <summary>Half-width of the blade at its widest wedge shoulder near the tip.</summary>
    public float TipWidth { get; init; } = 0.115f;

    /// <summary>Adds reinforcing bands across the blade, for an elite.</summary>
    public bool Banded { get; init; }

    /// <summary>Lights the flat wedge tip edge, for a champion.</summary>
    public bool Energised { get; init; }

    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Stripe { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Guard { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Edge { get; init; } = MaterialSlot.Energy;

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
        u.Rigid(Hand, Tube(Haft, [new(0, -0.15f, 0), new(0, 0.11f, 0)], GripRadius, 8), grip);
        u.Rigid(Hand, Box(Guard, 0.055f, 0.036f, 0.042f, 0.008f), At(0f, -0.165f, 0f) * grip);
        Vector2[] guard = [V(-0.14f, 0.08f), V(0.14f, 0.08f), V(0.11f, 0.135f), V(-0.11f, 0.135f)];
        u.Rigid(Hand, Slab(Guard, 0.034f, 0.006f, guard), grip);
    }

    private void AttachBlade(UnitBuild u, Matrix4x4 grip)
    {
        float root = 0.13f, top = root + Length, shoulder = root + (Length * 0.84f);
        float w0 = TipWidth * 0.44f, w1 = TipWidth;
        Vector2[] blade = [V(-w0, root), V(w0, root), V(w1, shoulder), V(w1 * 0.72f, top),
            V(-w1 * 0.72f, top), V(-w1, shoulder)];
        u.Rigid(Hand, Slab(Blade, 0.016f, 0.003f, blade), grip);
        float s0 = w0 * 0.34f, s1 = w1 * 0.28f;
        Vector2[] stripe = [V(-s0, root + 0.02f), V(s0, root + 0.02f), V(s1, shoulder),
            V(0f, top - 0.02f), V(-s1, shoulder)];
        u.Rigid(Hand, Slab(Stripe, 0.022f, 0.003f, stripe), grip);
        if (Banded)
        {
            foreach (float f in new[] { 0.34f, 0.64f })
            {
                float y = root + (Length * f), bw = float.Lerp(w0, w1, f) + 0.008f;
                u.Rigid(Hand, Box(Guard, bw * 2f, 0.038f, 0.028f, 0.005f), At(0f, y, 0f) * grip);
            }
        }
        if (Energised)
        {
            Vector2[] edge = [V(-w1 * 0.9f, shoulder + 0.02f), V(w1 * 0.9f, shoulder + 0.02f),
                V(w1 * 0.72f, top + 0.015f), V(-w1 * 0.72f, top + 0.015f)];
            u.Rigid(Hand, Slab(Edge, 0.022f, 0.003f, edge), grip);
        }
    }
}
