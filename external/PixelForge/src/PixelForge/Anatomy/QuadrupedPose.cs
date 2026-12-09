using System.Numerics;

namespace PixelForge.Anatomy;

/// <summary>
/// Where a four-legged animal plants its paws, authored for a wolf-sized body (shoulders about 0.6 units high)
/// facing +Z with its right side toward +X; the whole animal is then turned by <see cref="YawDegrees"/>.
/// <see cref="Crouch"/> in [0, 1] sinks the body toward the ground like a stalking predator, and
/// <see cref="HeadPitchDegrees"/> raises (positive) or lowers the head.
/// </summary>
public sealed record QuadrupedPose(Vector3 FrontRight, Vector3 FrontLeft, Vector3 HindRight, Vector3 HindLeft)
{
    /// <summary>Standing square, one forepaw a little ahead.</summary>
    public static QuadrupedPose Standing { get; } = new(
        new Vector3(0.15f, 0f, 0.42f),
        new Vector3(-0.15f, 0f, 0.28f),
        new Vector3(0.15f, 0f, -0.36f),
        new Vector3(-0.15f, 0f, -0.48f));

    /// <summary>Crouched low in a forward predatory pounce.</summary>
    public static QuadrupedPose Lunging { get; } = new(
        new Vector3(0.16f, 0.08f, 0.52f),
        new Vector3(-0.16f, 0.02f, 0.36f),
        new Vector3(0.17f, 0f, -0.34f),
        new Vector3(-0.17f, 0f, -0.46f))
    {
        Crouch = 0.52f,
        HeadPitchDegrees = 4f,
        YawDegrees = 56f,
    };

    /// <summary>Forelegs planted forward with head thrown high.</summary>
    public static QuadrupedPose Howling { get; } = new(
        new Vector3(0.15f, 0f, 0.38f),
        new Vector3(-0.15f, 0f, 0.32f),
        new Vector3(0.16f, 0f, -0.38f),
        new Vector3(-0.16f, 0f, -0.42f))
    {
        Crouch = 0.14f,
        HeadPitchDegrees = 24f,
        YawDegrees = 48f,
    };

    /// <summary>Heavy wide stance braced against impact.</summary>
    public static QuadrupedPose Braced { get; } = new(
        new Vector3(0.19f, 0f, 0.40f),
        new Vector3(-0.19f, 0f, 0.34f),
        new Vector3(0.18f, 0f, -0.38f),
        new Vector3(-0.18f, 0f, -0.44f))
    {
        Crouch = 0.28f,
        HeadPitchDegrees = -12f,
        YawDegrees = 68f,
    };

    public float YawDegrees { get; init; }

    public float Crouch { get; init; }

    public float HeadPitchDegrees { get; init; }
}
