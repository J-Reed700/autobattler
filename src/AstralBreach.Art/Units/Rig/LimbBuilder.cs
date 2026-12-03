using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>
/// Two-bone IK arm and leg geometry builders yielding elbow/wrist joints and visible bright-armored limb silhouettes.
/// </summary>
public static class LimbBuilder
{
    /// <summary>Constructs an armored IK arm in world space and returns the solved limb, wrist at its end.</summary>
    public static Limb Arm(ModelBuilder model, Vector3 shoulder, Vector3 hand, float thickness)
    {
        ArgumentNullException.ThrowIfNull(model);
        return ArmWithPole(model, shoulder, hand, thickness, DefaultArmPole(shoulder));
    }

    /// <summary>Constructs an armored IK leg in world space anchored to the specified foot height.</summary>
    public static void Leg(ModelBuilder model, Vector3 hip, Vector3 foot, float thickness)
    {
        ArgumentNullException.ThrowIfNull(model);
        LegWithPole(model, hip, foot, thickness, DefaultLegPole(hip));
    }

    /// <summary>Constructs an armored IK arm directly along a pre-solved <see cref="Limb"/> without losing joint position.</summary>
    public static void Arm(ModelBuilder model, Limb limb, float thickness)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(limb);
        SculptArm(model, limb, thickness);
    }

    /// <summary>Constructs an armored IK leg directly along a pre-solved <see cref="Limb"/>.</summary>
    public static void Leg(ModelBuilder model, Limb limb, float thickness)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(limb);
        SculptLeg(model, limb, thickness, limb.End.Y - 0.09f);
    }

    private static Limb ArmWithPole(ModelBuilder model, Vector3 shoulder, Vector3 hand, float thickness, Vector3 pole)
    {
        float span = MathF.Max(Vector3.Distance(shoulder, hand) * 0.58f, 0.27f);
        (Vector3 elbow, Vector3 wrist) = InverseKinematics.SolveTwoBone(shoulder, hand, span, span * 0.96f, pole);
        var limb = new Limb(shoulder, elbow, wrist);
        SculptArm(model, limb, thickness);
        return limb;
    }

    private static void SculptArm(ModelBuilder model, Limb limb, float thickness) =>
        new SculptBuilder(model).NewGroup()
            .Tube(limb.Root, limb.Joint, thickness * 1.06f, thickness * 0.90f, MaterialSlot.Armor, 0.025f)
            .Tube(limb.Joint, limb.End, thickness * 1.12f, thickness * 0.96f, MaterialSlot.Plate, 0.025f)
            .BevelBox(limb.Joint, new Vector3(thickness * 1.05f, thickness * 0.88f, thickness * 1.05f), thickness * 0.35f, MaterialSlot.Trim)
            .BevelBox(limb.End, new Vector3(thickness * 0.92f, thickness * 0.82f, thickness * 0.96f), thickness * 0.3f, MaterialSlot.Gunmetal);

    private static void LegWithPole(ModelBuilder model, Vector3 hip, Vector3 foot, float thickness, Vector3 pole)
    {
        Vector3 ankle = foot + new Vector3(0f, 0.09f, 0f);
        float segment = MathF.Max(Vector3.Distance(hip, ankle) * 0.53f, 0.32f);
        (Vector3 knee, Vector3 solvedAnkle) = InverseKinematics.SolveTwoBone(hip, ankle, segment, segment, pole);
        SculptLeg(model, new Limb(hip, knee, solvedAnkle), thickness, foot.Y);
    }

    private static void SculptLeg(ModelBuilder model, Limb limb, float thickness, float footY)
    {
        Vector3 bootCenter = new(limb.End.X, footY + 0.065f, limb.End.Z + 0.045f);
        new SculptBuilder(model).NewGroup()
            .Tube(limb.Root, limb.Joint, thickness * 1.18f, thickness * 0.96f, MaterialSlot.Armor, 0.025f)
            .Tube(limb.Joint, limb.End, thickness * 1.08f, thickness * 0.90f, MaterialSlot.Plate, 0.025f)
            .BevelBox(limb.Joint + new Vector3(0f, 0f, 0.04f), new Vector3(thickness * 0.92f, thickness * 0.80f, thickness * 0.80f), thickness * 0.28f, MaterialSlot.Trim)
            .BevelBox(bootCenter, new Vector3(thickness * 1.05f, 0.065f, thickness * 1.6f), 0.025f, MaterialSlot.Plate);
    }

    private static Vector3 DefaultArmPole(Vector3 shoulder)
    {
        float side = shoulder.X == 0f ? 1f : MathF.Sign(shoulder.X);
        return new Vector3(side * 1.0f, -0.25f, -0.20f);
    }

    private static Vector3 DefaultLegPole(Vector3 hip)
    {
        float side = hip.X == 0f ? 1f : MathF.Sign(hip.X);
        return new Vector3(side * 0.28f, 0f, 1f);
    }
}
