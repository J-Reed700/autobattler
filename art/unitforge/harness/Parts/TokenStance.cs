using System.Numerics;
using PixelForge.Rendering;

/// <summary>
/// Squares a humanoid's standing token. Stance clips are caught mid-motion: one foot forward, the hips rolled onto one
/// leg, the head cocked, the knees deep in a fighting crouch. A standing token reads straight and symmetrical instead, so
/// once a design's parts are on, the hips are levelled and turned square to the viewer, both legs are planted as mirror
/// images of each other on screen, the unit is raised until its knees stand nearly straight, and the head is levelled
/// and turned the way the chest faces, or square to the viewer for a design that asks. The upper body keeps its exact
/// pose, three-quarter on: the twist is taken up at the waist. A design squares its stance once its proportions are set and before it poses a hand or
/// attaches a part, so every part is placed in the final pose.
/// </summary>
public static class TokenStance
{

    /// <summary>How far each ankle stands out from the middle of the hips, as a share of the hip joints' own half-width.</summary>
    private const float Spread = 2.2f;

    /// <summary>How far each knee bends out from straight at the viewer, as a share of the direction to the viewer.</summary>
    private const float KneeSplay = 0.3f;

    /// <summary>How far each foot turns out from straight at the viewer, as a share of the direction to the viewer.</summary>
    private const float FootSplay = 0.18f;

    /// <summary>
    /// Squares <paramref name="u"/> when it stands on the humanoid rig; other rigs are left as built. The knees stay bent
    /// no more than <paramref name="knees"/> degrees from straight: a crouching design passes a deep bend to keep its crouch.
    /// With <paramref name="headOn"/> the head looks square out of the token at the viewer instead of turning with the
    /// chest: a closed helm's visor, crest and eye line then read straight on.
    /// </summary>
    public static void Square(UnitBuild u, float knees = 30f, bool headOn = false)
    {
        if (u.Stance is not { } stance || !u.Rig.Index.ContainsKey("thigh.L") || !u.Rig.Index.ContainsKey("spine.001")) return;
        _ = u.Turn(stance.Clip);
        LevelHips(u);
        PlantLegs(u, knees);
        if (headOn)
        {
            u.HeadSquared = true;
            FaceViewer(u, stance.Clip);
        }
        else FaceFront(u);
    }

    /// <summary>
    /// Levels the hips square to the viewer: no roll, and turned to face the house camera, keeping their forward lean. The
    /// lowest spine bone is turned back by the same amount, so everything above the hips stays where it was. Hips turned
    /// the way the chest faces would stand the near hip nearer the camera than the far one and so lower on screen, and
    /// carry its knee down with it: one knee plate lower than the other, and a tabard or skirt hung from the hips centred
    /// off the legs, over one knee and clear of the other.
    /// </summary>
    private static void LevelHips(UnitBuild u)
    {
        var (clip, phase) = Posing.Stance(u);
        Matrix4x4[] skin = u.Skin(clip, phase);
        Vector3 hips = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, skin[u.Rig["hips"]]));
        Matrix4x4 spine = World(u, "spine.001");
        Vector3 viewer = Viewer(u, clip);
        Orient(u, "hips", Heading(MathF.Atan2(viewer.X, viewer.Z), MathF.Asin(Math.Clamp(hips.Y, -1f, 1f))));
        Hold(u, "spine.001", spine);
    }

    /// <summary>
    /// Plants both feet as mirror images either side of the hips and raises the unit until neither knee is bent more than
    /// <paramref name="knees"/> degrees: a clip's crouch straightens into a tall stance with both feet still on the floor.
    /// </summary>
    private static void PlantLegs(UnitBuild u, float knees)
    {
        (string Side, Vector3 Ankle, Vector3 Knee, Vector3 Toes)[] legs = Footing(u);
        u.Lifted(u.Lift + legs.Min(l => Rise(u, l.Side, l.Ankle, knees)));
        foreach (var (side, ankle, knee, toes) in legs) Leg(u, side, ankle, knee, toes);
    }

    /// <summary>
    /// Each leg's footing, square to the viewer: the ankle on the clip's ground, out to the side across the screen a little
    /// wider than the hips and as far toward the viewer as the clip's feet stood on average, with the knee bent toward the
    /// viewer and a little out and the toes turned a little out.
    /// </summary>
    private static (string Side, Vector3 Ankle, Vector3 Knee, Vector3 Toes)[] Footing(UnitBuild u)
    {
        var (clip, phase) = Posing.Stance(u);
        Matrix4x4[] joints = u.Joints(clip, phase);
        Vector3 At(string bone) => joints[u.Rig[bone]].Translation;
        Vector3 centre = (At("thigh.L") + At("thigh.R")) * 0.5f, feet = (At("foot.L") + At("foot.R")) * 0.5f;
        Vector3 front = Viewer(u, clip), side = Vector3.Cross(Vector3.UnitY, front);
        float ahead = Vector3.Dot(feet - centre, front), ground = MathF.Min(At("foot.L").Y, At("foot.R").Y) - u.Lift;
        float width = Vector3.Distance(At("thigh.L"), At("thigh.R")) * 0.5f * Spread;
        return [.. new[] { (Side: ".L", Sign: 1f), (Side: ".R", Sign: -1f) }.Select(l => (
            l.Side,
            (centre + (side * (l.Sign * width)) + (front * ahead)) with { Y = ground },
            Vector3.Normalize(front + (side * (l.Sign * KneeSplay))),
            Vector3.Normalize(front + (side * (l.Sign * FootSplay)))))];
    }

    /// <summary>How far the unit must rise for one leg to reach <paramref name="ankle"/> with its knee bent no more than <paramref name="knees"/> degrees.</summary>
    private static float Rise(UnitBuild u, string side, Vector3 ankle, float knees)
    {
        var (hip, upper, lower) = Limb(u, side);
        float reach = MathF.Sqrt((upper * upper) + (lower * lower) + (2f * upper * lower * MathF.Cos(knees * MathF.PI / 180f)));
        Vector3 gap = ankle - hip;
        float across = new Vector2(gap.X, gap.Z).Length();
        return MathF.Max(0f, MathF.Sqrt(MathF.Max(0f, (reach * reach) - (across * across))) + gap.Y);
    }

    /// <summary>
    /// Bends one leg so its ankle reaches <paramref name="ankle"/> with the knee toward <paramref name="knee"/>, then lays
    /// the foot and toes flat, pointing along <paramref name="toes"/>.
    /// </summary>
    private static void Leg(UnitBuild u, string side, Vector3 ankle, Vector3 knee, Vector3 toes)
    {
        var (hip, upper, lower) = Limb(u, side);
        Vector3 reach = ankle - hip, down = Vector3.Normalize(reach);
        float span = MathF.Min(reach.Length(), (upper + lower) * 0.999f);
        float along = ((upper * upper) - (lower * lower) + (span * span)) / (2f * span);
        Vector3 bend = Vector3.Normalize(knee - (Vector3.Dot(knee, down) * down));
        Vector3 kneeAt = hip + (down * along) + (bend * MathF.Sqrt(MathF.Max(0f, (upper * upper) - (along * along))));
        Aim(u, "thigh" + side, kneeAt - hip, knee);
        Aim(u, "shin" + side, hip + (down * span) - kneeAt, knee);
        Orient(u, "foot" + side, toes);
        Orient(u, "toe" + side, toes);
    }

    /// <summary>One leg in the stance: where its hip joint is, and how long its thigh and shin are.</summary>
    private static (Vector3 Hip, float Upper, float Lower) Limb(UnitBuild u, string side)
    {
        var (clip, phase) = Posing.Stance(u);
        Matrix4x4[] joints = u.Joints(clip, phase);
        Vector3 hip = joints[u.Rig["thigh" + side]].Translation, knee = joints[u.Rig["shin" + side]].Translation;
        return (hip, Vector3.Distance(hip, knee), Vector3.Distance(knee, joints[u.Rig["foot" + side]].Translation));
    }

    /// <summary>
    /// Turns the head level and the way the chest faces, square to the line of the shoulders, whatever the clip and the
    /// design did to it: three-quarter on to the camera like the body under it. A head turned square to the viewer over a
    /// three-quarter chest stares out of the token, and a helm's crest and visor read flat.
    /// </summary>
    private static void FaceFront(UnitBuild u)
    {
        var (clip, phase) = Posing.Stance(u);
        Matrix4x4[] joints = u.Joints(clip, phase);
        Vector3 line = joints[u.Rig["upper_arm.L"]].Translation - joints[u.Rig["upper_arm.R"]].Translation;
        Orient(u, "head", Heading(MathF.Atan2(-line.Z, line.X), 0f));
    }

    /// <summary>Turns the head level and square to the house camera, whatever the clip and the design did to it.</summary>
    private static void FaceViewer(UnitBuild u, string clip)
    {
        Vector3 viewer = Viewer(u, clip);
        Orient(u, "head", Heading(MathF.Atan2(viewer.X, viewer.Z), 0f));
    }

    /// <summary>The way to the house camera across the ground, in the clip's joint space before the presentation turn.</summary>
    private static Vector3 Viewer(UnitBuild u, string clip)
    {
        float yaw = (CameraAngle.ThreeQuarter.YawDegrees - u.Facing) * MathF.PI / 180f;
        Matrix4x4.Invert(u.Turn(clip), out Matrix4x4 back);
        return Vector3.TransformNormal(new Vector3(MathF.Sin(yaw), 0f, MathF.Cos(yaw)), back);
    }

    /// <summary>A unit front direction at <paramref name="yaw"/> about the vertical, raised by <paramref name="lift"/> (radians).</summary>
    private static Vector3 Heading(float yaw, float lift) =>
        new(MathF.Sin(yaw) * MathF.Cos(lift), MathF.Sin(lift), MathF.Cos(yaw) * MathF.Cos(lift));

    /// <summary>Turns <paramref name="bone"/> as it rests, but with the unit's front (+Z in bind space) along <paramref name="front"/> and no roll.</summary>
    private static void Orient(UnitBuild u, string bone, Vector3 front) =>
        Hold(u, bone, Rest(u, bone) * Frame(Vector3.Normalize(Vector3.UnitY - (front * front.Y)), front));

    /// <summary>Turns a limb bone from its rest so it runs along <paramref name="along"/>, its front toward <paramref name="toward"/>.</summary>
    private static void Aim(UnitBuild u, string bone, Vector3 along, Vector3 toward)
    {
        int b = u.Rig[bone];
        Matrix4x4.Invert(Frame(Vector3.Normalize(u.Rig.Tail[b] - u.Rig.Head[b]), Vector3.UnitZ), out Matrix4x4 unrest);
        Hold(u, bone, Rest(u, bone) * unrest * Frame(Vector3.Normalize(along), toward));
    }

    /// <summary>The turn taking the unit axes Y to <paramref name="axis"/> and Z toward <paramref name="toward"/>.</summary>
    private static Matrix4x4 Frame(Vector3 axis, Vector3 toward)
    {
        Vector3 z = Vector3.Normalize(toward - (Vector3.Dot(toward, axis) * axis)), x = Vector3.Cross(axis, z);
        return new Matrix4x4(x.X, x.Y, x.Z, 0, axis.X, axis.Y, axis.Z, 0, z.X, z.Y, z.Z, 0, 0, 0, 0, 1);
    }

    /// <summary>Sets <paramref name="bone"/>'s standing bend so that, in the stance, it is turned exactly to <paramref name="target"/>.</summary>
    private static void Hold(UnitBuild u, string bone, Matrix4x4 target)
    {
        Matrix4x4.Invert(World(u, bone), out Matrix4x4 undo);
        Matrix4x4 bend = target * undo * Matrix4x4.CreateFromQuaternion(u.TiltOf(bone));
        u.Tilt(bone, Quaternion.Normalize(Quaternion.CreateFromRotationMatrix(bend)));
    }

    /// <summary>The bone's turn in the stance, as a pure rotation.</summary>
    private static Matrix4x4 World(UnitBuild u, string bone)
    {
        var (clip, phase) = Posing.Stance(u);
        return Posing.Rotation(u.Joints(clip, phase)[u.Rig[bone]]);
    }

    /// <summary>The bone's turn in the rig's rest pose, before any clip or bend.</summary>
    private static Matrix4x4 Rest(UnitBuild u, string bone) =>
        Posing.Rotation(u.Rig.Joints("-", 0f, new Dictionary<int, BoneShape>(), new Dictionary<int, Quaternion>())[u.Rig[bone]]);
}
