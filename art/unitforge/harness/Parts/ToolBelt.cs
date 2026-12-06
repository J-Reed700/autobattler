using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A craftsman's broad belt with a square buckle and a pair of calipers clipped on the far hip. No hammer hangs at the
/// near hip: its haft trailing down the coat read as a dotted chain at board size, beside the tool in the hand.
/// </summary>
public sealed record ToolBelt : IPart
{
    public MaterialSlot Belt { get; init; } = MaterialSlot.Hide;

    public MaterialSlot Buckle { get; init; } = MaterialSlot.Trim;

    /// <summary>The calipers (kept for API compatibility).</summary>
    public MaterialSlot Iron { get; init; } = MaterialSlot.Plate;

    /// <summary>Scales the belt radius outward to sit proud over scaled cuirasses or aprons.</summary>
    public float Width { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        Vector2 beltPlan = new(1.02f * Width, 0.94f * Width);
        u.Rigid("hips", Shell(Belt, [V(0.188f, 0.986f), V(0.196f, 0.996f), V(0.196f, 1.044f), V(0.188f, 1.054f)],
            0.022f, 360f, beltPlan, 90f, 20), Id);
        u.Rigid("hips", Box(Buckle, 0.055f, 0.05f, 0.02f, 0.006f), At(0, 1.02f, 0.184f * Width));
        u.Rigid("hips", Box(Belt, 0.028f, 0.03f, 0.016f, 0.004f), At(0, 1.02f, 0.192f * Width));
    }
}
