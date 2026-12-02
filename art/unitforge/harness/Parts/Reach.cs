using System.Numerics;

/// <summary>
/// Points a limb's bones along directions in the unit's stance, on top of the stance clip: an arm levelled to aim a gun,
/// a forearm raised to brace. Aim a chain from its root down, since each bone carries the ones below it.
/// </summary>
public static class Reach
{
    /// <summary>
    /// Swings <paramref name="bone"/> about its head so that, in the stance, it runs head to tail along
    /// <paramref name="aim"/>. <paramref name="parent"/> is the bone it hangs from.
    /// </summary>
    public static void Aim(UnitBuild u, string bone, string parent, Vector3 aim)
    {
        var (clip, phase) = Posing.Stance(u);
        int k = u.Rig[bone];
        Matrix4x4 turn = u.Turn(clip);
        Vector3 now = Vector3.Normalize(Vector3.TransformNormal(u.Rig.Tail[k] - u.Rig.Head[k], u.Skin(clip, phase)[k] * turn));
        Matrix4x4 swing = Matrix4x4.CreateFromQuaternion(Kit.Between(now, Vector3.Normalize(aim)));
        Matrix4x4[] joints = u.Joints(clip, phase);
        Matrix4x4.Invert(Posing.Rotation(joints[u.Rig[parent]] * turn), out Matrix4x4 toParent);
        Posing.Set(u, bone, parent, Quaternion.CreateFromRotationMatrix(Posing.Rotation(joints[k] * turn) * swing * toParent));
    }
}
