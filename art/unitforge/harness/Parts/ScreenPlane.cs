using System.Numerics;
using PixelForge.Rendering;

/// <summary>
/// The token camera's picture plane, as directions in a unit's stance: <see cref="Across"/> runs screen-right along the
/// ground and <see cref="Toward"/> looks back at the viewer. The stance's own X runs three-quarter on, so a point out at
/// +X also sits nearer the camera, and the pitched camera draws it lower on screen than its mirror image at −X: fists
/// spread half a metre apart land 7 px apart in height on the ladder. Points mirrored about the midline along
/// <see cref="Across"/> at one height, and directions mirrored the same way, land as mirror images on screen.
/// </summary>
public static class ScreenPlane
{
    /// <summary>Screen-right along the ground, in <paramref name="u"/>'s stance.</summary>
    public static Vector3 Across(UnitBuild u)
    {
        float yaw = Yaw(u);
        return new Vector3(MathF.Cos(yaw), 0f, -MathF.Sin(yaw));
    }

    /// <summary>Toward the viewer along the ground, in <paramref name="u"/>'s stance: a flat turned this way is seen square-on.</summary>
    public static Vector3 Toward(UnitBuild u)
    {
        float yaw = Yaw(u);
        return new Vector3(MathF.Sin(yaw), 0f, MathF.Cos(yaw));
    }

    /// <summary>
    /// The offset <paramref name="side"/> (+1 screen-right, −1 screen-left) of the midline: <paramref name="spread"/> along
    /// <see cref="Across"/> and <paramref name="rise"/> up. The two sides' offsets land as mirror images on screen.
    /// </summary>
    public static Vector3 Mirrored(UnitBuild u, float side, float spread, float rise) => (Across(u) * (spread * side)) + new Vector3(0f, rise, 0f);

    /// <summary>
    /// How far to raise a point <paramref name="offset"/> from a reference point so the two land level on screen: the
    /// pitched camera draws a point nearer the viewer lower, by the tangent of its pitch for every metre nearer.
    /// </summary>
    public static float Lift(UnitBuild u, Vector3 offset) => Vector3.Dot(offset, Toward(u)) * MathF.Tan(CameraAngle.ThreeQuarter.PitchDegrees * MathF.PI / 180f);

    private static float Yaw(UnitBuild u) => (CameraAngle.ThreeQuarter.YawDegrees - u.Facing) * MathF.PI / 180f;
}
