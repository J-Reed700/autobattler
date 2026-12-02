using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A hydraulic recoil spike braced behind <see cref="Bone"/> down into the ground: an anchor collar on the calf, a
/// telescoping gunmetal strut banded in trim, and a heavy flat spade foot planted cleanly on the floor. The plant
/// offset is measured in <see cref="ScreenPlane"/> (X along screen-right, Y toward the viewer) so left/right pairs
/// project symmetrically on screen.
/// </summary>
public sealed record RecoilSpike : IPart
{
    public string Bone { get; init; } = "shin.L";

    /// <summary>Mount point on the calf in the bone's bind space.</summary>
    public Vector3 Mount { get; init; } = new(0.089f, 0.26f, -0.04f);

    /// <summary>
    /// Offset in the picture plane from the mount to the planted spade (X screen-right, Y toward viewer).
    /// </summary>
    public Vector2 Plant { get; init; } = new(0.26f, -0.22f);

    public MaterialSlot Strut { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Band { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Vector3 rootPosed = StanceSpace.Posed(u, Bone, Mount);
        Vector3 footPosed = (rootPosed + (ScreenPlane.Across(u) * Plant.X) + (ScreenPlane.Toward(u) * Plant.Y))
            with { Y = 0.015f };
        Vector3 midPosed = Vector3.Lerp(rootPosed, footPosed, 0.55f);
        Vector3 foot = StanceSpace.Unposed(u, Bone, footPosed);
        Vector3 mid = StanceSpace.Unposed(u, Bone, midPosed);

        u.Rigid(Bone, Ball(Strut, 0.052f, 8), At(Mount));
        u.Rigid(Bone, Tube(Strut, [Mount, mid], [0.038f, 0.038f], 8), Id);
        u.Rigid(Bone, Tube(Band, [mid, Vector3.Lerp(mid, foot, 0.28f)], [0.044f, 0.044f], 8), Id);
        u.Rigid(Bone, Tube(Strut, [Vector3.Lerp(mid, foot, 0.25f), foot], [0.028f, 0.026f], 8), Id);
        Matrix4x4 pad = ViewerFrame.On(u, Bone, foot);
        u.Rigid(Bone, Box(Strut, 0.11f, 0.036f, 0.14f, 0.008f), pad);
    }
}
