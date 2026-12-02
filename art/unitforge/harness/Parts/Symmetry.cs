using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Viewer-aligned bilateral symmetry helpers so chest cores, shoulder pauldrons, wing mounts, thruster jets, and
/// gyroscopic rings align onto one crisp screen-space centerline regardless of idle clip twist or 3/4 yaw.
/// </summary>
public static class Symmetry
{
    /// <summary>
    /// A bind-space frame on <paramref name="bone"/> centered horizontally between the posed shoulders at height
    /// <paramref name="y"/> (bind-space Y) pushed <paramref name="forward"/> toward the viewer, with X screen-right,
    /// Y up, and Z toward the camera.
    /// </summary>
    public static Matrix4x4 ChestFrame(UnitBuild u, float y, float forward = 0f, string bone = "spine.003")
    {
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 level = StanceSpace.Posed(u, bone, new Vector3(0f, y, 0f));
        Vector3 across = ScreenPlane.Across(u), toward = ScreenPlane.Toward(u);
        Vector3 origin = (mid with { Y = level.Y }) + (toward * forward);
        var frame = new Matrix4x4(
            across.X, across.Y, across.Z, 0f,
            0f, 1f, 0f, 0f,
            toward.X, toward.Y, toward.Z, 0f,
            origin.X, origin.Y, origin.Z, 1f);
        return StanceSpace.Unposed(u, bone, frame);
    }

    /// <summary>
    /// Attaches <paramref name="shape"/> at <paramref name="placeInFrame"/> and its exact screen-space mirror image
    /// inside <paramref name="frame"/>, both bound to <paramref name="bone"/> so left and right stay identical.
    /// </summary>
    public static void Pair(UnitBuild u, string bone, Shape shape, Matrix4x4 placeInFrame, Matrix4x4 frame)
    {
        u.Rigid(bone, shape, placeInFrame * frame);
        u.Rigid(bone, shape, placeInFrame * Mirror * frame);
    }

    /// <summary>
    /// Attaches every shape in <paramref name="shapes"/> as a mirror pair inside <paramref name="frame"/> on
    /// <paramref name="bone"/>.
    /// </summary>
    public static void Pair(
        UnitBuild u,
        string bone,
        IEnumerable<Shape> shapes,
        Matrix4x4 placeInFrame,
        Matrix4x4 frame)
    {
        foreach (Shape shape in shapes) Pair(u, bone, shape, placeInFrame, frame);
    }

    /// <summary>
    /// Places a matched equal-radius pair of tilted rings at symmetric <c>+/-tiltZ</c> rotations inside
    /// <paramref name="centerFrame"/> so gyroscopic cages and armillary rings never look lopsided.
    /// </summary>
    public static void MatchedRings(
        UnitBuild u,
        string bone,
        Shape ring,
        float tiltX,
        float tiltZ,
        Matrix4x4 centerFrame)
    {
        u.Rigid(bone, ring, Rot(tiltX, 0f, tiltZ) * centerFrame);
        u.Rigid(bone, ring, Rot(tiltX, 0f, -tiltZ) * centerFrame);
    }

    /// <summary>
    /// Places a paired shape via <paramref name="seat"/> with <paramref name="outwardShift"/> applied before mirroring,
    /// avoiding the <see cref="Seat.Then"/> trap where positive X shifts the right side inward.
    /// </summary>
    public static void SeatPair(
        UnitBuild u,
        Seat seat,
        Shape shape,
        Matrix4x4 place,
        Vector3 outwardShift = default)
    {
        string partner = seat.Bone.Replace(".L", ".R", StringComparison.Ordinal);
        u.Rigid(seat.Bone, shape, place * At(outwardShift) * seat.Move);
        u.Rigid(partner, shape, place * At(outwardShift) * Mirror * seat.Move);
    }
}
