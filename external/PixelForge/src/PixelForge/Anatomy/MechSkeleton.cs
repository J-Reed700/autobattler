using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace PixelForge.Anatomy;

/// <summary>
/// Solved biomechanical frame for heavy mechs and titans with waist twist, articulated legs/arms,
/// and typed shoulder and dorsal weapon sockets.
/// </summary>
public sealed record MechSkeleton(float Girth, MechSpine Spine, MechLimbs Limbs)
{
    public Vector3 Pelvis => Spine.Pelvis;

    public Vector3 Waist => Spine.Waist;

    public Vector3 Chest => Spine.Chest;

    public Vector3 Head => Spine.Head;

    public Quaternion TorsoRotation => Spine.TorsoRotation;

    public Quaternion HeadRotation => Spine.HeadRotation;

    public Limb RightArm => Limbs.RightArm;

    public Limb LeftArm => Limbs.LeftArm;

    public Limb RightLeg => Limbs.RightLeg;

    public Limb LeftLeg => Limbs.LeftLeg;

    public static MechSkeleton Solve(float girth, MechPose pose)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(girth);
        ArgumentNullException.ThrowIfNull(pose);
        Quaternion torso = Quaternion.Concatenate(Rotations.AboutX(pose.Angles.LeanDegrees), Rotations.AboutY(pose.Angles.YawDegrees));
        var waist = new Vector3(0f, pose.WaistHeight, 0f);
        Vector3 Upper(Vector3 p) => waist + Vector3.Transform(p - waist, torso);

        Vector3 pelvis = Upper(new Vector3(0f, pose.WaistHeight - 0.14f, 0f));
        Vector3 chest = Upper(new Vector3(0f, pose.WaistHeight + 0.30f, 0f));
        Vector3 head = Upper(new Vector3(0f, pose.WaistHeight + 0.74f, 0.10f));
        float hipX = 0.24f * girth;
        float shoulderX = 0.46f * girth;
        Vector3 rightShoulder = Upper(new Vector3(shoulderX, pose.WaistHeight + 0.46f, 0f));
        Vector3 leftShoulder = Upper(new Vector3(-shoulderX, pose.WaistHeight + 0.46f, 0f));

        var spine = new MechSpine(pelvis, waist, chest, head, torso, Quaternion.Concatenate(Rotations.AboutY(pose.Angles.HeadTurnDegrees), torso));
        var limbs = new MechLimbs(
            SolveArm(rightShoulder, pose.Hands.Right with { X = pose.Hands.Right.X * girth }, new Vector3(0.55f, -0.5f, -0.35f)),
            SolveArm(leftShoulder, pose.Hands.Left with { X = pose.Hands.Left.X * girth }, new Vector3(-0.55f, -0.5f, -0.35f)),
            SolveLeg(Upper(new Vector3(hipX, pelvis.Y - 0.02f, 0f)), pose.Feet.Right with { X = MathF.Sign(pose.Feet.Right.X) * (hipX + 0.14f) }, Vector3.UnitZ),
            SolveLeg(Upper(new Vector3(-hipX, pelvis.Y - 0.02f, 0f)), pose.Feet.Left with { X = MathF.Sign(pose.Feet.Left.X) * (hipX + 0.14f) }, Vector3.UnitZ));
        return new MechSkeleton(girth, spine, limbs);
    }

    public Vector3 RightShoulderMount => Waist + Vector3.Transform(new Vector3(0.46f * Girth, 0.60f, 0f), TorsoRotation);

    public Vector3 LeftShoulderMount => Waist + Vector3.Transform(new Vector3(-0.46f * Girth, 0.60f, 0f), TorsoRotation);

    public Vector3 DorsalSocket => Waist + Vector3.Transform(new Vector3(0f, 0.50f, -0.26f * Girth), TorsoRotation);

    public SculptBuilder TorsoFrame(ModelBuilder model) => new(model, Waist, TorsoRotation);

    public SculptBuilder PelvisFrame(ModelBuilder model) => new(model, Pelvis, TorsoRotation);

    public SculptBuilder HeadFrame(ModelBuilder model) => new(model, Head, HeadRotation);

    private static Limb SolveArm(Vector3 shoulder, Vector3 wristTarget, Vector3 pole)
    {
        (Vector3 elbow, Vector3 wrist) = InverseKinematics.SolveTwoBone(shoulder, wristTarget, 0.34f, 0.32f, pole);
        return new Limb(shoulder, elbow, wrist);
    }

    private static Limb SolveLeg(Vector3 hip, Vector3 footTarget, Vector3 pole)
    {
        Vector3 ankle = footTarget + new Vector3(0f, 0.09f, 0f);
        (Vector3 knee, Vector3 solved) = InverseKinematics.SolveTwoBone(hip, ankle, 0.42f, 0.44f, pole);
        return new Limb(hip, knee, solved);
    }
}
