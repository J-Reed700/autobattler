using System.Numerics;

/// <summary>
/// Reads and sets a bone's turn against its parent in the unit's stance, on top of whatever the stance clip does to it:
/// the joint maths under <see cref="Hands"/>, and mirroring one side's pose onto the other.
/// </summary>
public static class Posing
{
    /// <summary>The unit's stance clip and phase; holding props and posing limbs both need one.</summary>
    public static (string Clip, float Phase) Stance(UnitBuild u) =>
        u.Stance ?? throw new InvalidOperationException("Give the unit a stance before posing it.");

    /// <summary>The clip's own turn of <paramref name="bone"/> against <paramref name="parent"/> (clip "-" is the rest pose), without the unit's standing bend on it.</summary>
    public static Quaternion Local(UnitBuild u, string bone, string parent, string clip, float phase)
    {
        Matrix4x4[] joints = u.Joints(clip, phase);
        Matrix4x4.Invert(joints[u.Rig[parent]], out Matrix4x4 toParent);
        Quaternion bent = Quaternion.CreateFromRotationMatrix(Rotation(joints[u.Rig[bone]] * toParent));
        return Quaternion.Concatenate(Quaternion.Inverse(u.TiltOf(bone)), bent);
    }

    /// <summary>Bends <paramref name="bone"/> so that, in the stance, its turn against <paramref name="parent"/> is exactly <paramref name="turn"/>.</summary>
    public static void Set(UnitBuild u, string bone, string parent, Quaternion turn)
    {
        var (clip, phase) = Stance(u);
        u.Tilt(bone, Quaternion.Normalize(Quaternion.Concatenate(turn, Quaternion.Inverse(Local(u, bone, parent, clip, phase)))));
    }

    /// <summary>
    /// Poses the <paramref name="side"/> (".L" or ".R") copy of a limb as the mirror image of the other side's, as the stance
    /// poses that one: a second weapon held the way the first is. <paramref name="chain"/> runs from the limb's root to its
    /// tip; <paramref name="root"/> is the middle bone the chain hangs from (the arm's "spine.003").
    /// </summary>
    public static void Mirror(UnitBuild u, string side, string root, params string[] chain)
    {
        string other = side == ".L" ? ".R" : ".L";
        var (clip, phase) = Stance(u);
        string parent = root, source = root;
        foreach (string bone in chain)
        {
            Quaternion turn = Quaternion.Concatenate(u.TiltOf(bone + other), Local(u, bone + other, source, clip, phase));
            Set(u, bone + side, parent, new Quaternion(turn.X, -turn.Y, -turn.Z, turn.W));
            (parent, source) = (bone + side, bone + other);
        }
    }

    /// <summary>The rotation part of a joint matrix, its scale (a bone's proportion edit) removed.</summary>
    public static Matrix4x4 Rotation(Matrix4x4 m)
    {
        Vector3 x = Vector3.Normalize(new(m.M11, m.M12, m.M13)), y = Vector3.Normalize(new(m.M21, m.M22, m.M23)), z = Vector3.Normalize(new(m.M31, m.M32, m.M33));
        return new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, 0, 0, 0, 1);
    }
}
