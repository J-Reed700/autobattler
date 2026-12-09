using System.Collections.Immutable;
using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace PixelForge.Anatomy;

/// <summary>
/// Solved six-legged arthropod skeleton with M-arched two-bone IK legs and raptorial forelimb sockets.
/// </summary>
public sealed record ArachnidSkeleton(
    Vector3 Thorax,
    Vector3 Abdomen,
    Vector3 Head,
    Quaternion Facing,
    Quaternion AbdomenRotation,
    ImmutableArray<Limb> Legs,
    Limb RightScytheArm,
    Limb LeftScytheArm)
{
    public static ArachnidSkeleton Solve(float abdomenMultiplier, ArachnidPose pose)
    {
        ArgumentNullException.ThrowIfNull(pose);
        float ab = pose.AbdomenScale * abdomenMultiplier;
        Quaternion facing = Quaternion.Concatenate(Rotations.AboutX(pose.PitchDegrees), Rotations.AboutY(pose.YawDegrees));
        var pivot = new Vector3(0f, pose.BodyHeight, 0f);
        Vector3 W(Vector3 local) => pivot + Vector3.Transform(local, facing);

        Vector3 thorax = W(new Vector3(0f, 0.02f, 0.12f));
        Vector3 abdomen = W(new Vector3(0f, 0.04f + (0.06f * ab), -0.20f - (0.24f * ab)));
        Vector3 head = W(new Vector3(0f, 0.06f, 0.42f));
        Quaternion yawOnly = Rotations.AboutY(pose.YawDegrees);
        ImmutableArray<Limb> legs = SolveLegs(pivot, facing, yawOnly, pose.LegSpread);
        Limb rightScythe = SolveScythe(W, 1f);
        Limb leftScythe = SolveScythe(W, -1f);
        return new ArachnidSkeleton(
            thorax,
            abdomen,
            head,
            facing,
            Quaternion.Concatenate(Rotations.AboutX(-12f), facing),
            legs,
            rightScythe,
            leftScythe);
    }

    public SculptBuilder ThoraxFrame(ModelBuilder model) => new(model, Thorax, Facing);

    public SculptBuilder AbdomenFrame(ModelBuilder model) => new(model, Abdomen, AbdomenRotation);

    public SculptBuilder HeadFrame(ModelBuilder model) => new(model, Head, Facing);

    private static ImmutableArray<Limb> SolveLegs(Vector3 pivot, Quaternion facing, Quaternion yawOnly, float spread)
    {
        var builder = ImmutableArray.CreateBuilder<Limb>(6);
        for (int pair = 0; pair < 3; pair++)
        {
            float z = 0.20f - (pair * 0.17f);
            float splay = (pair - 1) * 0.22f;
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 hip = pivot + Vector3.Transform(new Vector3(side * 0.14f, -0.04f, z), facing);
                Vector3 foot = Vector3.Transform(new Vector3(side * spread, 0.02f, z + (splay * 1.4f)), yawOnly);
                Vector3 pole = Vector3.Transform(new Vector3(side * 0.5f, 1.5f, splay), yawOnly);
                (Vector3 knee, Vector3 solved) = InverseKinematics.SolveTwoBone(hip, foot, 0.48f, 0.68f, pole);
                builder.Add(new Limb(hip, knee, solved));
            }
        }

        return builder.MoveToImmutable();
    }

    private static Limb SolveScythe(Func<Vector3, Vector3> toWorld, float side)
    {
        Vector3 shoulder = toWorld(new Vector3(side * 0.16f, 0.08f, 0.26f));
        Vector3 wristTarget = toWorld(new Vector3(side * 0.38f, 0.44f, 0.42f));
        Vector3 pole = toWorld(new Vector3(side * 0.9f, -0.3f, 0.4f)) - toWorld(Vector3.Zero);
        (Vector3 elbow, Vector3 wrist) = InverseKinematics.SolveTwoBone(shoulder, wristTarget, 0.34f, 0.34f, pole);
        return new Limb(shoulder, elbow, wrist);
    }
}
