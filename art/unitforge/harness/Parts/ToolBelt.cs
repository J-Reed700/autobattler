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

    /// <summary>The calipers.</summary>
    public MaterialSlot Iron { get; init; } = MaterialSlot.Plate;

    public void Attach(UnitBuild u)
    {
        u.Rigid("hips", Shell(Belt, [V(0.168f, 0.99f), V(0.162f, 1.05f)], 0.02f, 360f, new(1f, 0.84f), 90f, 18), Id);
        u.Rigid("hips", Box(Buckle, 0.055f, 0.05f, 0.02f, 0.006f), At(0, 1.02f, 0.15f));
        u.Rigid("hips", Box(Belt, 0.028f, 0.03f, 0.016f, 0.004f), At(0, 1.02f, 0.162f));
        Vector3 clip = new(-0.155f, 1.0f, 0.075f);
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3[] leg = [clip, clip + new Vector3(s * 0.016f, -0.07f, 0.004f), clip + new Vector3(s * 0.006f, -0.15f, 0.008f)];
            u.Soft(Tube(Iron, leg, [0.007f, 0.006f, 0.004f], 5), Id, "hips", "thigh.R");
        }
    }
}
