using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace PixelForge.Anatomy;

/// <summary>
/// A posed human skeleton: the spine plus four solved limbs. Built by <see cref="Solve"/> from a
/// <see cref="BodyBuild"/> and a <see cref="HumanPose"/>, it is what anatomy, clothing and armour are sculpted onto.
/// The chin sits at a fixed height above the hips, so a larger head (<see cref="Proportions.Head"/>) grows upward
/// instead of swallowing the neck.
/// </summary>
public sealed record HumanSkeleton(BodyBuild Build, Spine Spine, Limb RightArm, Limb LeftArm, Limb RightLeg, Limb LeftLeg)
{
    private const float UpperArm = 0.31f;
    private const float Forearm = 0.27f;
    private const float Thigh = 0.47f;
    private const float Shin = 0.46f;
    private const float AnkleHeight = 0.07f;
    private const float FullCrouchDrop = 0.3f;
    private const float ChinHeight = 0.73f;
    private const float ChinBelowSkullCentre = 0.13f;
    private const float CrownAboveSkullCentre = 0.115f;

    public static HumanSkeleton Solve(BodyBuild build, HumanPose pose)
    {
        ArgumentNullException.ThrowIfNull(build);
        ArgumentNullException.ThrowIfNull(pose);
        float h = build.Height;
        float hipY = (1f - (pose.Crouch * FullCrouchDrop)) * h;
        Quaternion torso = Quaternion.Concatenate(Rotations.AboutX(pose.LeanDegrees), Rotations.AboutY(pose.TwistDegrees));
        var waist = new Vector3(0f, hipY + (0.22f * h), 0f);
        Vector3 Upper(Vector3 p) => waist + Vector3.Transform(p - waist, torso);
        float skullCentre = hipY + (ChinHeight * h) + (ChinBelowSkullCentre * build.HeadUnit);

        var spine = new Spine(
            Pelvis: new Vector3(0f, hipY + (0.04f * h), 0f),
            Waist: waist,
            Chest: Upper(new Vector3(0f, hipY + (0.42f * h), 0f)),
            Neck: Upper(new Vector3(0f, hipY + (0.70f * h), 0f)),
            Head: Upper(new Vector3(0f, skullCentre, 0.02f * h)),
            TorsoRotation: torso,
            HeadRotation: Quaternion.Concatenate(Rotations.AboutY(pose.HeadTurnDegrees), torso));

        float shoulderY = hipY + (0.56f * h);
        Vector3 rightShoulder = Upper(new Vector3(build.ShoulderHalfWidth, shoulderY, 0f));
        Vector3 leftShoulder = Upper(new Vector3(-build.ShoulderHalfWidth, shoulderY, 0f));
        return new HumanSkeleton(
            build,
            spine,
            Arm(rightShoulder, pose.RightHand * h, Vector3.Transform(pose.RightElbow, torso), build),
            Arm(leftShoulder, pose.LeftHand * h, Vector3.Transform(pose.LeftElbow, torso), build),
            Leg(new Vector3(build.HipHalfWidth, hipY, 0f), pose.RightFoot * h, pose.RightKnee, h),
            Leg(new Vector3(-build.HipHalfWidth, hipY, 0f), pose.LeftFoot * h, pose.LeftKnee, h));
    }

    /// <summary>The head from chin to crown, as <see cref="FaceSculptor"/> sculpts the skull: the unit figures are measured in.</summary>
    public float HeadHeight => (ChinBelowSkullCentre + CrownAboveSkullCentre) * Build.HeadUnit;

    /// <summary>The joints as a coordinate frame for sculpting in torso space (origin at the chest).</summary>
    public SculptBuilder TorsoFrame(ModelBuilder model) => new(model, Spine.Chest, Spine.TorsoRotation);

    /// <summary>The joints as a coordinate frame for sculpting in head space (origin at the skull's centre, facing +Z).</summary>
    public SculptBuilder HeadFrame(ModelBuilder model) => new(model, Spine.Head, Spine.HeadRotation);

    /// <summary>The joints as a coordinate frame for sculpting at the hips (origin at the pelvis, unrotated).</summary>
    public SculptBuilder PelvisFrame(ModelBuilder model) => new(model, Spine.Pelvis, Quaternion.Identity);

    /// <summary>A haft held in <paramref name="arm"/>'s fist as near to <paramref name="wanted"/> as the wrist allows.</summary>
    public HandGrip Grip(Limb arm, Vector3 wanted) => HandGrip.Solve(arm, wanted, Build.HandUnit);

    /// <summary>This skeleton with the left fist moved to a world-space point, as when it joins the right on a haft.</summary>
    public HumanSkeleton WithLeftFistAt(Vector3 fist, Vector3 elbow) =>
        this with { LeftArm = Arm(LeftArm.Root, fist, Vector3.Transform(elbow, Spine.TorsoRotation), Build) };

    /// <summary>The way a foot points: along the knee's bend, flattened onto the ground.</summary>
    public static Vector3 ToesOf(Limb leg)
    {
        ArgumentNullException.ThrowIfNull(leg);
        Vector3 bend = leg.Bend with { Y = 0f };
        return bend.LengthSquared() > 1e-6f ? Vector3.Normalize(bend) : Vector3.UnitZ;
    }

    /// <summary>Solves the arm so the fist, a little past the wrist, lands on the target.</summary>
    private static Limb Arm(Vector3 shoulder, Vector3 fist, Vector3 pole, BodyBuild build)
    {
        float h = build.Height;
        float offset = HandGrip.FistOffset * build.HandUnit;
        Limb arm = Reach(shoulder, fist, pole, h);
        for (int pass = 0; pass < 2; pass++)
        {
            arm = Reach(shoulder, fist - (arm.LowerDirection * offset), pole, h);
        }

        return arm;
    }

    private static Limb Reach(Vector3 shoulder, Vector3 wrist, Vector3 pole, float h)
    {
        (Vector3 elbow, Vector3 solved) = InverseKinematics.SolveTwoBone(shoulder, wrist, UpperArm * h, Forearm * h, pole);
        return new Limb(shoulder, elbow, solved);
    }

    private static Limb Leg(Vector3 hip, Vector3 foot, Vector3 pole, float h)
    {
        Vector3 ankleTarget = foot + new Vector3(0f, AnkleHeight * h, 0f);
        (Vector3 knee, Vector3 ankle) = InverseKinematics.SolveTwoBone(hip, ankleTarget, Thigh * h, Shin * h, pole);
        return new Limb(hip, knee, ankle);
    }
}
