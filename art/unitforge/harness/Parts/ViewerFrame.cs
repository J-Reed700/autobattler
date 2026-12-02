using System.Numerics;

/// <summary>
/// A frame that stands square to the token camera, for parts hung on a head that turns three-quarter on: pairs laid out in
/// it land as mirror images on screen, which they would not if they rode the turned head's own axes.
/// </summary>
public static class ViewerFrame
{
    /// <summary>
    /// The frame, in <paramref name="bone"/>'s bind space, whose X runs screen-right, Y up and Z toward the viewer, its origin
    /// at <paramref name="at"/> (a bind-space point on the bone) pushed <paramref name="behind"/> metres back from the viewer.
    /// </summary>
    public static Matrix4x4 On(UnitBuild u, string bone, Vector3 at, float behind = 0f)
    {
        Vector3 across = ScreenPlane.Across(u), toward = ScreenPlane.Toward(u);
        Vector3 origin = StanceSpace.Posed(u, bone, at) - (toward * behind);
        var frame = new Matrix4x4(across.X, across.Y, across.Z, 0, 0, 1, 0, 0, toward.X, toward.Y, toward.Z, 0, origin.X, origin.Y, origin.Z, 1);
        return StanceSpace.Unposed(u, bone, frame);
    }
}
