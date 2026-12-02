using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A fitted plate bodice on the standard rig for a slim figure: a shell drawn in at the waist and swelling over the chest,
/// stopping under the collarbones so the robe shows above it, with a gilt band round its hem and a pointed stomacher
/// dipping from the hem over the belly, edged in gilt: one gold girdle with a point, which carries the rank at board size,
/// where a second band round the top only stacks parallel lines and a barrel breastplate turns a dancer into a knight.
/// The girdle is broad: a thin one breaks into gold specks along the robe's folds.
/// Bends with the spine.
/// </summary>
public sealed record Bodice : IPart
{
    private static string[] Torso => ["spine.003", "spine.002", "spine.001"];

    /// <summary>The plan's depth against its width.</summary>
    private static readonly Vector2 Plan = new(1f, 0.78f);

    /// <summary>The shell's fall as (radius, height), hem to top.</summary>
    private static Vector2[] Fall => [V(0.176f, 1.02f), V(0.172f, 1.1f), V(0.192f, 1.2f), V(0.214f, 1.3f), V(0.206f, 1.37f)];

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The band round the hem and the stomacher's edge.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>How far the stomacher's point dips below the hem at the front.</summary>
    public float Point { get; init; } = 0.11f;

    public void Attach(UnitBuild u)
    {
        const float T = 0.016f;
        u.Soft(Shell(Plate, Fall, T, 360f, Plan, 90f, 20), Id, Torso);
        Vector2 hem = Fall[0];
        u.Soft(Shell(Trim, [V(hem.X + 0.006f, hem.Y - 0.022f), V(hem.X + 0.006f, hem.Y + 0.022f)], T + 0.01f, 360f, Plan, 90f, 20), Id, Torso);

        Stomacher(u);
    }

    /// <summary>The stomacher: a plate point over the belly from just above the hem down past it, edged in gilt along its two lower sides.</summary>
    private void Stomacher(UnitBuild u)
    {
        const float W = 0.075f;
        float hem = Fall[0].Y, front = (Fall[0].X * Plan.Y) + 0.006f, tip = hem - Point;
        u.Soft(Slab(Plate, 0.012f, 0.003f, V(-W, hem + 0.04f), V(0, tip), V(W, hem + 0.04f)).Moved(At(0, 0, front)), Id, Torso);
        Vector3[] edge = [new(-W, hem + 0.01f, front + 0.008f), new(0, tip, front + 0.008f), new(W, hem + 0.01f, front + 0.008f)];
        u.Soft(Tube(Trim, edge, 0.016f, 6), Id, Torso);
    }
}
