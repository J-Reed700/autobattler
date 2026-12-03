using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A crescent-moon tower shield strapped to <see cref="Hand"/> and standing upright in the unit's stance: an ivory
/// crescent board bowing forward toward the enemy with its horns sweeping up and down, edged on its outer rim in gold
/// and lit along its inner concave edge with glowing energy. Options add a thick dark backing slab and a gilded
/// moon-boss for higher tiers.
/// </summary>
public sealed record CrescentShield : IPart
{
    private const int ArcSteps = 20;

    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction the shield's face looks in the unit's stance.</summary>
    public Vector3 Face { get; init; } = new(-0.35f, 0f, 1f);

    /// <summary>Total tip-to-tip height of the crescent.</summary>
    public float Height { get; init; } = 1.42f;

    /// <summary>Width of the crescent from its outer belly to its horn tips.</summary>
    public float Width { get; init; } = 0.56f;

    /// <summary>Thickness of the crescent's widest waist.</summary>
    public float Belly { get; init; } = 0.34f;

    /// <summary>Slides the shield across its face (positive shifts toward +X in the face frame).</summary>
    public float Shift { get; init; } = 0.04f;

    /// <summary>Vertical offset of the shield's middle from the fist.</summary>
    public float Lift { get; init; } = 0.08f;

    /// <summary>How far the shield stands out in front of the fist.</summary>
    public float Standoff { get; init; } = 0.08f;

    /// <summary>Depth of the main shield board.</summary>
    public float Depth { get; init; } = 0.032f;

    public MaterialSlot Board { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Rim { get; init; } = MaterialSlot.Trim;

    /// <summary>Glowing inner crescent edge, when set.</summary>
    public MaterialSlot? Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>Optional dark backing slab behind the board for elite thickness.</summary>
    public MaterialSlot? Backing { get; init; }

    /// <summary>Optional gilded boss at the shield's waist for elite/champion rank.</summary>
    public MaterialSlot? Boss { get; init; }

    public void Attach(UnitBuild u)
    {
        Hands.Curl(u, Hand, 70f);
        Vector3 grip = Vector3.Lerp(u.Rig.Head[u.Rig[Hand]], u.Rig.Head[u.Rig[$"f_middle.01{Hand[^2..]}"]], 0.5f);
        Matrix4x4 strap = LimbFrame.Facing(u, Hand, grip, Face, Vector3.UnitY);
        Matrix4x4 board = At(Shift, Lift, Standoff) * strap;
        Vector2[] crescent = CrescentOutline(Height, Width, Belly);
        if (Backing is { } back)
            u.Rigid(Hand, Slab(back, Depth * 1.45f, 0.009f, CrescentOutline(Height + 0.04f, Width + 0.04f,
                Belly + 0.04f)), At(0f, 0f, -Depth * 0.65f) * board);
        u.Rigid(Hand, Slab(Board, Depth, 0.008f, crescent), board);
        OuterRim(u, board);
        if (Glow is { } glow) InnerEdge(u, glow, board);
        if (Boss is { } boss)
        {
            float cx = -(Width * 0.5f) + (Belly * 0.45f);
            u.Rigid(Hand, Slab(boss, 0.022f, 0.006f, Polygons.Regular(12, 0.095f)), At(cx, 0f, Depth * 0.52f) * board);
        }
    }

    private void OuterRim(UnitBuild u, Matrix4x4 board)
    {
        float hh = Height * 0.5f, hw = Width * 0.5f, rimW = 0.06f, over = 0.014f;
        var pts = new List<Vector2>((ArcSteps + 1) * 2);
        for (int k = 0; k <= ArcSteps; k++)
        {
            float t = (k / (float)ArcSteps) * 2f - 1f;
            pts.Add(V(-hw - over + ((Width + over) * t * t), t * hh));
        }
        for (int k = ArcSteps - 1; k >= 1; k--)
        {
            float t = (k / (float)ArcSteps) * 2f - 1f;
            float inset = rimW * (1f - (0.35f * t * t));
            pts.Add(V(-hw + inset + ((Width - inset) * t * t), t * hh));
        }
        u.Rigid(Hand, Slab(Rim, Depth + 0.002f, 0.004f, [.. pts]), board);
    }

    private void InnerEdge(UnitBuild u, MaterialSlot glow, Matrix4x4 board)
    {
        float innerLeft = -(Width * 0.5f) + Belly;
        float span = (Width * 0.5f) - innerLeft;
        Vector3[] inner = [.. Enumerable.Range(0, ArcSteps + 1).Select(k =>
        {
            float t = (k / (float)ArcSteps) * 2f - 1f;
            float y = t * (Height * 0.5f);
            float x = innerLeft + (span * t * t);
            return new Vector3(x, y, 0f);
        })];
        u.Rigid(Hand, Tube(glow, inner, 0.017f, 6, 0.65f, Vector3.UnitZ), At(0f, 0f, Depth * 0.12f) * board);
    }

    private static Vector2[] CrescentOutline(float height, float width, float belly)
    {
        float hh = height * 0.5f, hw = width * 0.5f, innerLeft = -hw + belly, span = hw - innerLeft;
        var pts = new List<Vector2>(ArcSteps * 2 + 2);
        for (int k = 0; k <= ArcSteps; k++)
        {
            float t = (k / (float)ArcSteps) * 2f - 1f;
            pts.Add(V(-hw + (width * t * t), t * hh));
        }
        for (int k = ArcSteps - 1; k >= 1; k--)
        {
            float t = (k / (float)ArcSteps) * 2f - 1f;
            pts.Add(V(innerLeft + (span * t * t), t * hh));
        }
        return [.. pts];
    }
}
