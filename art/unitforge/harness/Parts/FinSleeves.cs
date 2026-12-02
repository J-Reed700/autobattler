using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A pair of aquatic fin-sleeve membranes draping in swept scalloped arcs below the outstretched arms in the picture
/// plane, framed by smooth bone fin-spines so they read like lionfish or manta fins. <see cref="Scale"/> widens the
/// drop and thickens the spines for higher tiers, and <see cref="Tip"/> adds bioluminescent beads at the spine tips.
/// </summary>
public sealed record FinSleeves : IPart
{
    public MaterialSlot Membrane { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Rib { get; init; } = MaterialSlot.Bone;

    public MaterialSlot? Tip { get; init; }

    /// <summary>Scales the fin depth and rib thickness (above 1 for elite/champion).</summary>
    public float Scale { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        foreach (float side in new[] { 1f, -1f }) Fin(u, side);
    }

    /// <summary>One swept scalloped fin membrane and its three bone spines hanging below the arm.</summary>
    private void Fin(UnitBuild u, float side)
    {
        string arm = side > 0f ? ".L" : ".R";
        string bone = "upper_arm" + arm;
        Matrix4x4 place = LimbFrame.FromStance(u, bone);
        Vector3 shoulder = StanceSpace.Posed(u, bone, u.Rig.Head[u.Rig[bone]]);
        Vector3 elbow = StanceSpace.Posed(u, "forearm" + arm, u.Rig.Head[u.Rig["forearm" + arm]]);
        Vector3 wrist = StanceSpace.Posed(u, "hand" + arm, u.Rig.Tail[u.Rig["hand" + arm]]);
        Vector3[] top =
        [
            shoulder, Vector3.Lerp(shoulder, elbow, 0.5f), elbow,
            Vector3.Lerp(elbow, wrist, 0.5f), wrist,
        ];
        float[] drops = [0.24f, 0.34f, 0.38f, 0.32f, 0.16f];
        Vector3 across = ScreenPlane.Across(u) * side;
        Vector3[][] grid =
        [
            top,
            [.. top.Select((p, k) => p + new Vector3(0, -drops[k] * 0.5f * Scale, 0) + (across * (0.015f * k)))],
            [.. top.Select((p, k) => p + new Vector3(0, -drops[k] * Scale, 0) + (across * (0.03f * k)))],
        ];
        u.Rigid(bone, Drape.Sheet(Membrane, grid), place);
        Spines(u, bone, place, top, grid[2]);
    }

    /// <summary>Three smooth bone fin-spines fanning across the membrane.</summary>
    private void Spines(UnitBuild u, string bone, Matrix4x4 place, Vector3[] top, Vector3[] bottom)
    {
        float r = 0.015f * Scale;
        foreach (int k in new[] { 1, 2, 3 })
        {
            u.Rigid(bone, Tube(Rib, [top[k], Vector3.Lerp(top[k], bottom[k], 0.55f), bottom[k]], [r, r * 0.85f,
                r * 0.65f], 6), place);
            if (Tip is { } tip && k >= 2) u.Rigid(bone, Ball(tip, 0.024f * Scale, 8), At(bottom[k]) * place);
        }
    }
}
