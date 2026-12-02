using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Shared grip-alignment helper for two-handed weapons (<see cref="HarpoonLauncher"/>, <see cref="RecoilCannon"/>,
/// <see cref="BatteringRam"/>): closes the front support fist on a handle reaching cleanly to the weapon's line in the
/// stance so both fists hold the weapon with zero floating gap.
/// </summary>
public static class WeaponGrip
{
    /// <summary>The haft radius inside a fist, thin enough to stay wrapped within the fingers.</summary>
    public const float Haft = 0.016f;

    /// <summary>
    /// Grips <paramref name="fore"/> along the line from its wrist to <paramref name="anchorLocal"/> in
    /// <paramref name="rearHand"/>'s <paramref name="rearFrame"/>, and attaches a handle cylinder of
    /// <paramref name="slot"/> from the fist up to the weapon body.
    /// </summary>
    public static void AttachForegrip(
        UnitBuild u,
        string rearHand,
        Matrix4x4 rearFrame,
        Vector3 anchorLocal,
        string fore,
        Vector3 aim,
        MaterialSlot slot)
    {
        Vector3 origin = StanceSpace.Posed(u, rearHand, Vector3.Transform(anchorLocal, rearFrame));
        AttachAnchorGrip(u, origin, fore, aim, slot, 0.05f);
    }

    /// <summary>
    /// Grips <paramref name="fore"/> onto a weapon line passing through <paramref name="origin"/> along
    /// <paramref name="aim"/>, trimming the handle stub below the fist to <paramref name="tail"/> metres.
    /// </summary>
    public static void AttachAnchorGrip(
        UnitBuild u,
        Vector3 origin,
        string fore,
        Vector3 aim,
        MaterialSlot slot,
        float tail = 0.01f)
    {
        Vector3 line = Vector3.Normalize(aim);
        Matrix4x4 fist = Hands.Grip(u, fore, Vector3.UnitY);
        Vector3 to = Reaching(u, fore, fist, origin, line);
        fist = Hands.Grip(u, fore, to);
        to = Reaching(u, fore, fist, origin, line);
        float span = MathF.Max(0.05f, to.Length());
        u.Rigid(fore, Tube(slot, [new(0f, -tail, 0f), new(0f, span, 0f)], Haft, 8), fist);
        u.Rigid(fore, Cyl(slot, 0.026f, 0.03f, 8), At(0f, span, 0f) * fist);
    }

    private static Vector3 Reaching(UnitBuild u, string fore, Matrix4x4 fist, Vector3 origin, Vector3 line)
    {
        Vector3 held = StanceSpace.Posed(u, fore, Vector3.Transform(Vector3.Zero, fist));
        Vector3 off = held - origin;
        return origin + (Vector3.Dot(off, line) * line) - held;
    }
}
