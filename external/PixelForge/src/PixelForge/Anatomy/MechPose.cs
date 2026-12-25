using System.Numerics;

namespace PixelForge.Anatomy;

/// <summary>Pose parameters for a heavy bipedal dreadnought/titan mech.</summary>
public sealed record MechPose(
    MechLimbTargets Hands,
    MechLimbTargets Feet,
    MechAngles Angles,
    float WaistHeight = 0.94f)
{
    public static MechPose Sentinel { get; } = new(
        new MechLimbTargets(new Vector3(0.56f, 1.18f, 0.34f), new Vector3(-0.56f, 1.18f, 0.34f)),
        new MechLimbTargets(new Vector3(0.38f, 0f, 0.08f), new Vector3(-0.38f, 0f, 0.08f)),
        new MechAngles(YawDegrees: 6f, LeanDegrees: 2f));

    public static MechPose Striding { get; } = new(
        new MechLimbTargets(new Vector3(0.55f, 1.16f, 0.38f), new Vector3(-0.55f, 1.12f, 0.28f)),
        new MechLimbTargets(new Vector3(0.34f, 0.04f, 0.24f), new Vector3(-0.34f, 0f, -0.20f)),
        new MechAngles(YawDegrees: 12f, LeanDegrees: 6f, HeadTurnDegrees: -6f),
        WaistHeight: 0.92f);

    public static MechPose SiegeBraced { get; } = new(
        new MechLimbTargets(new Vector3(0.58f, 1.18f, 0.34f), new Vector3(-0.58f, 1.18f, 0.34f)),
        new MechLimbTargets(new Vector3(0.45f, 0f, 0.14f), new Vector3(-0.45f, 0f, 0.14f)),
        new MechAngles(YawDegrees: 6f, LeanDegrees: 0f),
        WaistHeight: 0.86f);
}
