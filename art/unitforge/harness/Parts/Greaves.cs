using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Plate for the lower legs: a greave closed round each shin and swelling over the calf, a knee cop with a fan on its outer
/// side (or a pointed, ridged poleyn), and a plain sabaton over the foot to a blunt plated toe. Drawn for the
/// standard rig's legs.
/// </summary>
public sealed record Greaves : IPart
{
    private static readonly Vector2 ShinPlan = new(1f, 1.12f);

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The edges.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>The knee cop: trim by default; the plate's own slot makes it part of the greave rather than a bright disc.</summary>
    public MaterialSlot Knee { get; init; } = MaterialSlot.Trim;

    /// <summary>Swaps the round knee cop for a poleyn: a ridged plate drawn to a point above and below the knee.</summary>
    public bool Pointed { get; init; }

    /// <summary>Widens the sabatons: above 1 for an elite's heavier footing.</summary>
    public float Sabatons { get; init; } = 1f;

    /// <summary>Scales the shin plate radius and knee standoff for heavier-girth legs.</summary>
    public float Girth { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 shin = At(0.089f, 0, -0.022f);
        u.Pair("shin.L", Shell(Plate, [V(0.06f * Girth, 0.11f), V(0.066f * Girth, 0.24f), V(0.074f * Girth, 0.36f), V(0.07f * Girth, 0.44f), V(0.064f * Girth, 0.49f)], 0.012f, 360f, ShinPlan, 90f, 16), shin);
        u.Pair("shin.L", Shell(Trim, [V(0.062f * Girth, 0.1f), V(0.064f * Girth, 0.122f)], 0.012f, 360f, ShinPlan, 90f, 16), shin);
        if (Pointed) Poleyn(u);
        else u.Pair("shin.L", Dome(Knee, 0.062f, 0.044f, seg: 14, ellipse: new Vector2(1f, 1.24f), lip: 0.014f).Moved(Rot(78)), At(0.089f, 0.525f, 0.058f + ((Girth - 1f) * 0.12f)));
        u.Pair("shin.L", Slab(Plate, 0.012f, 0.004f, V(0, -0.045f), V(0.05f, -0.03f), V(0.06f, 0.02f), V(0.02f, 0.05f), V(0, 0.04f)).Moved(Rot(0, 80)), At(0.142f + ((Girth - 1f) * 0.06f), 0.52f, 0.012f));
        Matrix4x4 foot = Matrix4x4.CreateScale(Sabatons, 1f, 1f, new Vector3(0.089f, 0, 0));
        Vector3[] instep = [new(0.089f, 0.1f, -0.03f), new(0.089f, 0.085f, 0.02f), new(0.089f, 0.065f, 0.07f), new(0.089f, 0.05f, 0.115f)];
        u.Pair("foot.L", Shape.Sweep(Plate, instep, [0.058f, 0.06f, 0.06f, 0.056f], [0.04f, 0.042f, 0.038f, 0.032f], 12, Vector3.UnitY), foot);
        Vector3[] toe = [new(0.089f, 0.045f, 0.11f), new(0.089f, 0.04f, 0.16f), new(0.089f, 0.034f, 0.2f), new(0.089f, 0.03f, 0.225f)];
        u.Pair("toe.L", Shape.Sweep(Plate, toe, [0.056f, 0.054f, 0.046f, 0.026f], [0.032f, 0.03f, 0.026f, 0.016f], 12, Vector3.UnitY), foot);
    }

    /// <summary>The poleyn: a chamfered plate pointed above and below the knee, leaning back with the thigh, a ridge down its middle.</summary>
    private void Poleyn(UnitBuild u)
    {
        Matrix4x4 knee = Matrix4x4.CreateRotationX(-0.2f) * At(0.089f, 0.53f, 0.058f + ((Girth - 1f) * 0.18f));
        u.Pair("shin.L", Slab(Knee, 0.024f, 0.01f, V(0, 0.1f), V(0.052f, 0.035f), V(0.06f, -0.01f), V(0.034f, -0.055f), V(0, -0.08f), V(-0.034f, -0.055f), V(-0.06f, -0.01f), V(-0.052f, 0.035f)), knee);
        u.Pair("shin.L", Tube(Knee, [new(0, 0.085f, 0.012f), new(0, 0.01f, 0.02f), new(0, -0.065f, 0.012f)], 0.011f, 6), knee);
    }
}
