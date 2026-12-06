using System.Numerics;

/// <summary>
/// Squares a humanoid's shoulders for a pose with both arms posed alike: the collarbones mirrored, then the chest turned
/// about its own base until the shoulder joints stand level and square across the stance, so arms reached to mirrored
/// points land as mirror images on screen. Stance clips roll and twist the chest: one shoulder higher and further
/// forward, and an arm reached out from it lands higher and longer or shorter on screen than its twin.
/// </summary>
public static class ChestSquare
{
    /// <summary>Levels <paramref name="u"/>'s shoulders. Call it before <see cref="TokenStance.Square"/>, which then turns the head the way the squared chest faces.</summary>
    public static void Level(UnitBuild u)
    {
        u.ChestSquared = true;
        LevelToViewer(u);
    }

    /// <summary>Squares <paramref name="u"/>'s spine column and shoulders toward the camera so chest and waist armor stay straight.</summary>
    public static void LevelToViewer(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        foreach (string spine in new[] { "spine.001", "spine.002" })
        {
            if (u.Rig.Index.ContainsKey(spine)) LevelSpineBone(u, spine);
        }
        for (int pass = 0; pass < 2; pass++)
        {
            Vector3 line = Vector3.Normalize(Limbs.Head(u, "upper_arm.L") - Limbs.Head(u, "upper_arm.R"));
            Swing(u, "spine.003", Kit.Between(line, Vector3.UnitX));
        }
    }

    private static void LevelSpineBone(UnitBuild u, string bone)
    {
        var (clip, phase) = Posing.Stance(u);
        Matrix4x4 posed = u.Skin(clip, phase)[u.Rig[bone]] * u.Turn(clip);
        Vector3 right = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitX, posed));
        Vector3 flat = new(right.X, 0f, right.Z);
        if (flat.LengthSquared() < 1e-6f) return;
        Swing(u, bone, Kit.Between(right, Vector3.UnitX));
    }

    /// <summary>Turns <paramref name="bone"/> about its head by <paramref name="swing"/>, a rotation in the unit's stance, on top of its standing bend.</summary>
    private static void Swing(UnitBuild u, string bone, Quaternion swing)
    {
        var (clip, phase) = Posing.Stance(u);
        Matrix4x4 frame = Posing.Rotation(u.Joints(clip, phase)[u.Rig[bone]] * u.Turn(clip));
        Matrix4x4.Invert(frame, out Matrix4x4 inverse);
        Quaternion local = Quaternion.CreateFromRotationMatrix(frame * Matrix4x4.CreateFromQuaternion(swing) * inverse);
        u.Tilt(bone, Quaternion.Normalize(Quaternion.Concatenate(local, u.TiltOf(bone))));
    }
}
