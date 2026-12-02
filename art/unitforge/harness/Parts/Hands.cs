using System.Numerics;

/// <summary>
/// The standard rig's hands: four fingers and a thumb, each a chain of three bones, a side. Closes them, and grips a haft so
/// the fingers wrap it instead of the haft running through an open palm.
/// </summary>
public static class Hands
{
    public static readonly IReadOnlyList<string> Fingers = ["f_index", "f_middle", "f_ring", "f_pinky"];

    /// <summary>How far each thumb joint bends for every degree the fingers do: the animator's own sword grip bends the thumb 12°, 26° and 87° against the fingers' 77°.</summary>
    private static readonly IReadOnlyList<float> ThumbShare = [0.16f, 0.34f, 1.13f];

    /// <summary>Every bone of one hand, the palm, fingers and thumb: for painting a bare or gloved hand with <see cref="UnitBuild.Paint"/>.</summary>
    public static string[] Of(string hand) => [hand, .. Digits(hand)];

    /// <summary>The finger and thumb bones of one hand without the palm: for thickening fingers so a closed fist shows no gaps between them.</summary>
    public static string[] Digits(string hand)
    {
        string side = hand[^2..];
        return [.. Fingers.Append("thumb").SelectMany(f => Enumerable.Range(1, 3).Select(k => $"{f}.0{k}{side}"))];
    }

    /// <summary>
    /// Bends every finger joint of <paramref name="hand"/> to <paramref name="degrees"/> from the rig's straight rest pose and
    /// wraps the thumb over them, closing the hand round a grip. The bend replaces whatever the stance clip does to the hand
    /// (the sword idles already close the sword hand), so a curl never stacks on the clip's own.
    /// </summary>
    public static void Curl(UnitBuild u, string hand, float degrees)
    {
        string side = hand[^2..];
        foreach (string f in Fingers.Append("thumb"))
        {
            for (int k = 1; k <= 3; k++)
            {
                float share = f == "thumb" ? ThumbShare[k - 1] : 1f;
                Bend(u, $"{f}.0{k}{side}", k == 1 ? hand : $"{f}.0{k - 1}{side}", degrees * share);
            }
        }
    }

    /// <summary>Sets <paramref name="bone"/> to its rest turn against <paramref name="parent"/> bent <paramref name="degrees"/> about its own X axis, the rig's flexing axis.</summary>
    private static void Bend(UnitBuild u, string bone, string parent, float degrees)
    {
        Quaternion bend = Quaternion.CreateFromAxisAngle(Vector3.UnitX, degrees * MathF.PI / 180f);
        Posing.Set(u, bone, parent, Quaternion.Concatenate(bend, Posing.Local(u, bone, parent, "-", 0f)));
    }

    /// <summary>
    /// Closes <paramref name="hand"/> into a fist and turns the wrist so the haft through the fist runs along
    /// <paramref name="aim"/> (a direction in the unit's stance), thumb end first; then rolls the fist a further
    /// <paramref name="roll"/> degrees about the haft. Returns the frame to build the held prop in: origin in the fist, +Y along the haft toward the
    /// thumb, +X toward the knuckles (so a blade edge or an axe head drawn toward +X leads with the fist). Place every held
    /// weapon, staff or tool with this rather than aiming the prop on its own.
    /// </summary>
    public static Matrix4x4 Grip(UnitBuild u, string hand, Vector3 aim, float roll = 0f)
    {
        Curl(u, hand, 75f);
        Vector3 haft = Haft(u, hand), target = Vector3.Normalize(aim);
        for (int pass = 0; pass < 2; pass++) Swing(u, hand, Kit.Between(Posed(u, hand, haft), target));
        if (roll != 0f) Swing(u, hand, Quaternion.CreateFromAxisAngle(target, roll * MathF.PI / 180f));
        return Frame(u, hand, haft);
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

    /// <summary>Where <paramref name="axis"/>, a bind-space direction carried by <paramref name="bone"/>, points in the unit's stance.</summary>
    private static Vector3 Posed(UnitBuild u, string bone, Vector3 axis)
    {
        var (clip, phase) = Posing.Stance(u);
        return Vector3.Normalize(Vector3.TransformNormal(axis, u.Skin(clip, phase)[u.Rig[bone]] * u.Turn(clip)));
    }

    /// <summary>The haft's line through the fist in bind space: across the knuckles from the little finger to the index finger.</summary>
    private static Vector3 Haft(UnitBuild u, string hand)
    {
        string side = hand[^2..];
        Vector3 across = u.Rig.Head[u.Rig[$"f_index.01{side}"]] - u.Rig.Head[u.Rig[$"f_pinky.01{side}"]];
        Vector3 along = Along(u, hand);
        return Vector3.Normalize(across - (Vector3.Dot(across, along) * along));
    }

    /// <summary>The hand bone's direction in bind space, from the wrist toward the knuckles.</summary>
    private static Vector3 Along(UnitBuild u, string hand) => Vector3.Normalize(u.Rig.Tail[u.Rig[hand]] - u.Rig.Head[u.Rig[hand]]);

    /// <summary>The held prop's frame in bind space: origin in the fist's hollow, +Y along the haft, +X toward the knuckles.</summary>
    private static Matrix4x4 Frame(UnitBuild u, string hand, Vector3 haft)
    {
        Vector3 along = Along(u, hand);
        Vector3 x = Vector3.Normalize(along - (Vector3.Dot(along, haft) * haft)), z = Vector3.Cross(x, haft);
        Vector3 o = Hollow(u, hand);
        return new Matrix4x4(x.X, x.Y, x.Z, 0, haft.X, haft.Y, haft.Z, 0, z.X, z.Y, z.Z, 0, o.X, o.Y, o.Z, 1);
    }

    /// <summary>
    /// The middle of the loop the curled fingers close, in the hand's bind space (where a prop riding the hand is built): the
    /// mean of every finger joint and fingertip as posed, carried back through the hand's skin.
    /// </summary>
    private static Vector3 Hollow(UnitBuild u, string hand)
    {
        var (clip, phase) = Posing.Stance(u);
        Matrix4x4[] skin = u.Skin(clip, phase);
        Matrix4x4.Invert(skin[u.Rig[hand]], out Matrix4x4 toHand);
        string side = hand[^2..];
        var sum = Vector3.Zero;
        foreach (string f in Fingers)
        {
            for (int k = 1; k <= 3; k++)
            {
                int b = u.Rig[$"{f}.0{k}{side}"];
                sum += Vector3.Transform(u.Rig.Head[b], skin[b] * toHand);
                if (k == 3) sum += Vector3.Transform(u.Rig.Tail[b], skin[b] * toHand);
            }
        }
        return sum / (Fingers.Count * 4);
    }
}
