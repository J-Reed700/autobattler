using System.Numerics;

namespace PixelForge.Anatomy;

/// <summary>
/// A haft closed in a fist: where it passes through the hand and which way it runs. A haft crosses the palm, so it
/// leaves the fist square to the forearm, and the wrist can tilt it at most <see cref="MaxWristTiltDegrees"/> toward
/// or away from the elbow. <see cref="Solve"/> turns the direction a pose asks for into the nearest one a hand can
/// hold and reports in <see cref="DeviationDegrees"/> how far it had to move it, so a pose that asks for a blade
/// along its own forearm is caught instead of drawn.
/// </summary>
public sealed record HandGrip(Vector3 Center, Vector3 Axis, float DeviationDegrees)
{
    public const float MaxWristTiltDegrees = 30f;

    /// <summary>How far past the wrist the fist closes, in hand units.</summary>
    public const float FistOffset = 0.05f;

    public static HandGrip Solve(Limb arm, Vector3 wanted, float handUnit)
    {
        ArgumentNullException.ThrowIfNull(arm);
        if (wanted.LengthSquared() < 1e-12f)
        {
            throw new ArgumentException("A grip needs a direction to hold the haft in.", nameof(wanted));
        }

        Vector3 forearm = arm.LowerDirection;
        Vector3 desired = Vector3.Normalize(wanted);
        float along = Vector3.Dot(desired, forearm);
        Vector3 square = desired - (forearm * along);
        square = square.LengthSquared() > 1e-8f ? Vector3.Normalize(square) : AnyPerpendicular(forearm);
        float wantedTilt = MathF.Asin(Math.Clamp(along, -1f, 1f));
        float maxTilt = MaxWristTiltDegrees * MathF.PI / 180f;
        float tilt = Math.Clamp(wantedTilt, -maxTilt, maxTilt);
        Vector3 axis = Vector3.Normalize((square * MathF.Cos(tilt)) + (forearm * MathF.Sin(tilt)));
        float deviation = MathF.Acos(Math.Clamp(Vector3.Dot(axis, desired), -1f, 1f)) * 180f / MathF.PI;
        return new HandGrip(arm.Beyond(FistOffset * handUnit), axis, deviation);
    }

    /// <summary>A point on the haft <paramref name="distance"/> along it from the fist (negative runs toward the pommel).</summary>
    public Vector3 Along(float distance) => Center + (Axis * distance);

    private static Vector3 AnyPerpendicular(Vector3 v)
    {
        Vector3 reference = MathF.Abs(v.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX;
        return Vector3.Normalize(Vector3.Cross(v, reference));
    }
}
