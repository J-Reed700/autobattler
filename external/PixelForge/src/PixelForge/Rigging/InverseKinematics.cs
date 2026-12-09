using System.Numerics;

namespace PixelForge.Rigging;

/// <summary>
/// Analytical two-bone inverse kinematics solver using the Law of Cosines, keeping bone lengths invariant
/// so limbs bend consistently along a pole vector without stretching or dislocating joints.
/// </summary>
public static class InverseKinematics
{
    public static (Vector3 Joint, Vector3 Effector) SolveTwoBone(
        Vector3 root,
        Vector3 target,
        float upperLength,
        float lowerLength,
        Vector3 poleDirection)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(upperLength);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(lowerLength);
        Vector3 toTarget = target - root;
        float rawDist = toTarget.Length();
        Vector3 dir = rawDist > 1e-6f ? toTarget / rawDist : Vector3.UnitY;

        float minReach = MathF.Abs(upperLength - lowerLength) + 1e-4f;
        float maxReach = upperLength + lowerLength - 1e-4f;
        float d = Math.Clamp(rawDist, minReach, maxReach);

        float cosAlpha = Math.Clamp(((upperLength * upperLength) + (d * d) - (lowerLength * lowerLength)) / (2f * upperLength * d), -1f, 1f);
        float sinAlpha = MathF.Sqrt(MathF.Max(0f, 1f - (cosAlpha * cosAlpha)));

        Vector3 bendDir = OrthogonalPole(poleDirection, dir);
        Vector3 joint = root + (dir * (upperLength * cosAlpha)) + (bendDir * (upperLength * sinAlpha));
        Vector3 effector = root + (dir * d);
        return (joint, effector);
    }

    private static Vector3 OrthogonalPole(Vector3 poleDirection, Vector3 axis)
    {
        Vector3 proj = poleDirection - (axis * Vector3.Dot(poleDirection, axis));
        if (proj.LengthSquared() > 1e-8f)
        {
            return Vector3.Normalize(proj);
        }

        Vector3 fallback = MathF.Abs(axis.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX;
        return Vector3.Normalize(Vector3.Cross(axis, fallback));
    }
}
