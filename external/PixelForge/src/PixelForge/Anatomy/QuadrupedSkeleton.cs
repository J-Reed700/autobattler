using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace PixelForge.Anatomy;

/// <summary>
/// A posed four-legged skeleton: withers and hips joined by the spine, a neck rising to the head, a tail root,
/// and four solved legs. Forelegs fold back at the elbow; hind legs fold forward at the stifle and back again at
/// the hock, the digitigrade stance of dogs, cats and most monsters drawn after them.
/// </summary>
public sealed record QuadrupedSkeleton(float Size, Vector3 Withers, Vector3 Hips, Vector3 Head, Quaternion Facing, Quaternion HeadRotation, QuadrupedLegs Legs)
{
    private const float Upper = 0.24f;
    private const float Lower = 0.24f;
    private const float Cannon = 0.13f;

    public static QuadrupedSkeleton Solve(float size, QuadrupedPose pose)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        ArgumentNullException.ThrowIfNull(pose);
        Quaternion facing = Rotations.AboutY(pose.YawDegrees);
        Vector3 W(Vector3 local) => Vector3.Transform(local * size, facing);
        float drop = pose.Crouch * 0.14f;
        Vector3 withers = W(new Vector3(0f, 0.6f - drop, 0.3f));
        Vector3 hips = W(new Vector3(0f, 0.58f - (drop * 0.7f), -0.32f));
        Vector3 head = W(new Vector3(0f, 0.74f - (drop * 1.3f), 0.64f));
        Vector3 forePole = Vector3.Transform(-Vector3.UnitZ, facing);
        Vector3 hindPole = Vector3.Transform(Vector3.UnitZ, facing);
        var legs = new QuadrupedLegs(
            Foreleg(W(new Vector3(0.12f, 0.48f - drop, 0.34f)), W(pose.FrontRight), forePole, size),
            Foreleg(W(new Vector3(-0.12f, 0.48f - drop, 0.34f)), W(pose.FrontLeft), forePole, size),
            Hindleg(W(new Vector3(0.12f, 0.5f - (drop * 0.7f), -0.34f)), W(pose.HindRight), (hindPole, facing), size),
            Hindleg(W(new Vector3(-0.12f, 0.5f - (drop * 0.7f), -0.34f)), W(pose.HindLeft), (hindPole, facing), size));
        Quaternion headRotation = Quaternion.Concatenate(Rotations.AboutX(-pose.HeadPitchDegrees), facing);
        return new QuadrupedSkeleton(size, withers, hips, head, facing, headRotation, legs);
    }

    /// <summary>A frame at the head, local +Z along the snout.</summary>
    public SculptBuilder HeadFrame(ModelBuilder model) => new(model, Head, HeadRotation);

    /// <summary>A frame at the middle of the back, local +Z toward the head.</summary>
    public SculptBuilder BodyFrame(ModelBuilder model) => new(model, Vector3.Lerp(Withers, Hips, 0.5f), Facing);

    private static Limb Foreleg(Vector3 shoulder, Vector3 paw, Vector3 pole, float size)
    {
        Vector3 wrist = paw + new Vector3(0f, 0.06f * size, 0f);
        (Vector3 elbow, Vector3 solved) = InverseKinematics.SolveTwoBone(shoulder, wrist, Upper * size, (Lower + 0.04f) * size, pole);
        return new Limb(shoulder, elbow, solved);
    }

    /// <summary>Solves hip to hock with the stifle forward; the hock then drops a cannon bone to the paw.</summary>
    private static HindLimb Hindleg(Vector3 hip, Vector3 paw, (Vector3 Pole, Quaternion Facing) frame, float size)
    {
        Vector3 hock = paw + Vector3.Transform(new Vector3(0f, Cannon, -0.05f) * size, frame.Facing);
        (Vector3 stifle, Vector3 solved) = InverseKinematics.SolveTwoBone(hip, hock, (Upper + 0.04f) * size, Lower * size, frame.Pole);
        return new HindLimb(new Limb(hip, stifle, solved), paw + new Vector3(0f, 0.035f * size, 0f));
    }
}
