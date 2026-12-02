using System.Numerics;
using PixelForge.Rendering;

/// <summary>
/// Poses the standard rig's limbs by direction instead of by angle: turns a bone about its own head until it runs the way
/// it is told, seen in the unit's stance, on top of the clip's bend and any tilt already set. Aim a chain from the root
/// down (upper arm, then forearm, then hand), since each bone carries its children with it; or reach a wrist to a point.
/// </summary>
public static class Limbs
{
    /// <summary>Turns <paramref name="bone"/> so it runs from its head along <paramref name="direction"/>, a direction in the unit's stance.</summary>
    public static void Aim(UnitBuild u, string bone, Vector3 direction)
    {
        var (clip, phase) = u.Stance ?? throw new InvalidOperationException("Give the unit a stance before aiming a limb.");
        int k = u.Rig[bone];
        Vector3 axis = Vector3.Normalize(u.Rig.Tail[k] - u.Rig.Head[k]), target = Vector3.Normalize(direction);
        for (int pass = 0; pass < 2; pass++)
        {
            Vector3 now = Vector3.Normalize(Vector3.TransformNormal(axis, u.Skin(clip, phase)[k] * u.Turn(clip)));
            Matrix4x4 frame = Posing.Rotation(u.Joints(clip, phase)[k] * u.Turn(clip));
            Matrix4x4.Invert(frame, out Matrix4x4 inverse);
            Quaternion local = Quaternion.CreateFromRotationMatrix(frame * Matrix4x4.CreateFromQuaternion(Kit.Between(now, target)) * inverse);
            u.Tilt(bone, Quaternion.Normalize(Quaternion.Concatenate(local, u.TiltOf(bone))));
        }
    }

    /// <summary>
    /// Bends the arm on <paramref name="side"/> (".L" or ".R") so its wrist lands on <paramref name="wrist"/>, a point in the
    /// stance, with the elbow swung out toward <paramref name="bend"/>: crossed guards, a fist at the chin. A wrist out of
    /// reach is taken as far along the line as the arm goes. Aim the hand afterwards.
    /// </summary>
    public static void Reach(UnitBuild u, string side, Vector3 wrist, Vector3 bend)
    {
        string upper = $"upper_arm{side}", fore = $"forearm{side}";
        Vector3 shoulder = Head(u, upper), span = wrist - shoulder, n = Vector3.Normalize(span);
        float a = Vector3.Distance(Head(u, upper), Tail(u, upper)), b = Vector3.Distance(Head(u, fore), Tail(u, fore));
        float d = MathF.Min(span.Length(), (a + b) * 0.999f), along = ((a * a) - (b * b) + (d * d)) / (2f * d);
        Vector3 pole = Vector3.Normalize(bend - (Vector3.Dot(bend, n) * n));
        Vector3 elbow = shoulder + (n * along) + (pole * MathF.Sqrt(MathF.Max(0f, (a * a) - (along * along))));
        Aim(u, upper, elbow - shoulder);
        Aim(u, fore, shoulder + (n * d) - elbow);
    }

    /// <summary>Where <paramref name="bone"/>'s head (its joint with the parent) sits in the unit's stance.</summary>
    public static Vector3 Head(UnitBuild u, string bone) => Posed(u, bone, u.Rig.Head[u.Rig[bone]]);

    /// <summary>Where <paramref name="bone"/>'s tail sits in the unit's stance.</summary>
    public static Vector3 Tail(UnitBuild u, string bone) => Posed(u, bone, u.Rig.Tail[u.Rig[bone]]);

    private static Vector3 Posed(UnitBuild u, string bone, Vector3 bind)
    {
        var (clip, phase) = u.Stance ?? throw new InvalidOperationException("Give the unit a stance before reading a limb.");
        return Vector3.Transform(bind, u.Skin(clip, phase)[u.Rig[bone]] * u.Turn(clip));
    }
}
