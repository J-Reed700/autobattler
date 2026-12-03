using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A triangular brass drafting set square gripped in one fist: an open triangular frame with crisp
/// chamfered legs turned square to the viewer, gripped cleanly along its inner handle stem, with optional
/// diagonal brace and bevelled glowing calibration edge.
/// </summary>
public sealed record SetSquare : IPart
{
    /// <summary>The hand bone gripping the set square.</summary>
    public string Hand { get; init; } = "hand.L";

    /// <summary>Direction the held edge points from the fist in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(0.55f, 0.8f, 0.2f);

    /// <summary>Length of the upright and horizontal triangle legs in metres.</summary>
    public float Size { get; init; } = 0.36f;

    /// <summary>Width of the frame bars in metres.</summary>
    public float BarWidth { get; init; } = 0.044f;

    /// <summary>Adds an internal graduated cross-strut when true.</summary>
    public bool Brace { get; init; }

    /// <summary>Adds a glowing calibration fin on the outer hypotenuse when set.</summary>
    public MaterialSlot? EdgeGlow { get; init; }

    /// <summary>The brass frame bars.</summary>
    public MaterialSlot Frame { get; init; } = MaterialSlot.Plate;

    /// <summary>The gilt corner caps and trim.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>The handle shaft inside the fist.</summary>
    public MaterialSlot Grip { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        Matrix4x4 frame = StanceSpace.TurnedToward(u, Hand, fist, ScreenPlane.Toward(u));
        u.Rigid(Hand, Tube(Grip, [new(0f, -0.09f, 0f), new(0f, 0.09f, 0f)], 0.015f, 8), frame);
        Matrix4x4 tri = At(0.02f, 0.05f, 0f) * frame;
        float s = Size, w = BarWidth;
        Vector3 a = new(0f, 0f, 0f), b = new(0f, s, 0f), c = new(s * 0.88f, 0f, 0f);
        u.Rigid(Hand, Tube(Frame, [a, b], [w * 0.5f, w * 0.5f], 4, 0.55f, Vector3.UnitZ, faceted: true), tri);
        u.Rigid(Hand, Tube(Frame, [a, c], [w * 0.5f, w * 0.5f], 4, 0.55f, Vector3.UnitZ, faceted: true), tri);
        u.Rigid(Hand, Tube(Trim, [b, c], [w * 0.45f, w * 0.45f], 4, 0.55f, Vector3.UnitZ, faceted: true), tri);
        foreach (Vector3 corner in new[] { a, b, c })
        {
            u.Rigid(Hand, Box(Trim, w * 1.08f, w * 1.08f, 0.026f, 0.005f), At(corner) * tri);
        }
        if (Brace)
        {
            Vector3 midHyp = (b + c) * 0.5f;
            u.Rigid(Hand, Tube(Trim, [a, midHyp], 0.013f, 6), tri);
        }
        if (EdgeGlow is { } glow)
        {
            u.Rigid(Hand, Tube(glow, [Vector3.Lerp(b, c, 0.14f), Vector3.Lerp(b, c, 0.86f)], 0.009f, 5),
                At(0.012f, 0.012f, 0f) * tri);
        }
    }
}
