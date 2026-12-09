using System.Numerics;

namespace PixelForge.Anatomy;

/// <summary>Pose parameters for a heavy bipedal dreadnought/titan mech.</summary>
public sealed record MechPose(
    Vector3 RightHand,
    Vector3 LeftHand,
    Vector3 RightFoot,
    Vector3 LeftFoot,
    float YawDegrees = 12f,
    float LeanDegrees = 4f,
    float HeadTurnDegrees = 0f,
    float WaistHeight = 0.94f)
{
    public static MechPose Sentinel { get; } = new(
        new Vector3(0.56f, 1.18f, 0.34f),
        new Vector3(-0.56f, 1.18f, 0.34f),
        new Vector3(0.38f, 0f, 0.08f),
        new Vector3(-0.38f, 0f, 0.08f),
        YawDegrees: 6f,
        LeanDegrees: 2f);

    public static MechPose Striding { get; } = new(
        new Vector3(0.55f, 1.16f, 0.38f),
        new Vector3(-0.55f, 1.12f, 0.28f),
        new Vector3(0.34f, 0.04f, 0.24f),
        new Vector3(-0.34f, 0f, -0.20f),
        YawDegrees: 12f,
        LeanDegrees: 6f,
        HeadTurnDegrees: -6f,
        WaistHeight: 0.92f);

    public static MechPose SiegeBraced { get; } = new(
        new Vector3(0.58f, 1.18f, 0.34f),
        new Vector3(-0.58f, 1.18f, 0.34f),
        new Vector3(0.45f, 0f, 0.14f),
        new Vector3(-0.45f, 0f, 0.14f),
        YawDegrees: 6f,
        LeanDegrees: 0f,
        WaistHeight: 0.86f);
}
