using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace PixelForge.Anatomy;

/// <summary>
/// Lays a human body over a <see cref="HumanSkeleton"/>: a ribcage that tapers from broad shoulders to the waist,
/// pectorals, abdomen and pelvis, trapezius and deltoids, tapered limbs with muscle bellies, hands and feet, all
/// smooth-blended so they read as one body. Every region
/// takes its material from a <see cref="BodyCovering"/>. The head is left to <see cref="FaceSculptor"/>, so a
/// helmet can replace it.
/// </summary>
public static class HumanSculptor
{
    private const float FleshBlend = 0.035f;

    public static void Sculpt(ModelBuilder model, HumanSkeleton skeleton, BodyCovering covering)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(skeleton);
        ArgumentNullException.ThrowIfNull(covering);
        Torso(model, skeleton, covering);
        Arm(new SculptBuilder(model), skeleton, skeleton.RightArm, covering);
        Arm(new SculptBuilder(model), skeleton, skeleton.LeftArm, covering);
        Leg(new SculptBuilder(model), skeleton, skeleton.RightLeg, covering);
        Leg(new SculptBuilder(model), skeleton, skeleton.LeftLeg, covering);
    }

    private static void Torso(ModelBuilder model, HumanSkeleton skeleton, BodyCovering covering)
    {
        BodyBuild b = skeleton.Build;
        float h = b.Height;
        float g = b.Girth;
        float span = g * b.Proportions.Shoulders;
        Spine spine = skeleton.Spine;
        MaterialSlot chest = covering[BodyRegion.Chest];
        skeleton.TorsoFrame(model)
            .TaperedBox(new Vector3(0f, 0.01f, -0.005f) * h, new Vector3(0.13f * span, 0.17f, 0.085f * g) * h, 1.32f, 0.07f * h, chest)
            .Pair(new EllipsoidShape(new Vector3(0.07f * span, 0.055f, 0.04f * g) * h), new Vector3(0.062f * span, 0.07f, 0.075f * g) * h, chest, null, FleshBlend * h);
        var flesh = new SculptBuilder(model);
        flesh.Ellipsoid(spine.Waist, new Vector3(0.115f * b.Breadth, 0.11f, 0.085f * b.Breadth) * h, covering[BodyRegion.Abdomen], spine.TorsoRotation, 0.06f * h)
             .Ellipsoid(spine.Pelvis, new Vector3(0.15f * b.Breadth, 0.10f, 0.10f * b.Breadth) * h, covering[BodyRegion.Pelvis], null, 0.05f * h);

        Vector3 up = Vector3.Transform(Vector3.UnitY, spine.TorsoRotation);
        Vector3 back = Vector3.Transform(-Vector3.UnitZ, spine.TorsoRotation);
        Vector3 trapezius = spine.Neck - (up * 0.04f * h) + (back * 0.02f * h);
        flesh.Tube(spine.Neck - (up * 0.07f * h), spine.Neck + (up * 0.09f * h), 0.052f * g * h, 0.045f * h, covering[BodyRegion.Neck], FleshBlend * h)
             .Tube(trapezius, skeleton.RightArm.Root, 0.05f * g * h, 0.045f * g * h, covering[BodyRegion.Chest], 0.05f * h)
             .Tube(trapezius, skeleton.LeftArm.Root, 0.05f * g * h, 0.045f * g * h, covering[BodyRegion.Chest], 0.05f * h);
    }

    private static void Arm(SculptBuilder s, HumanSkeleton skeleton, Limb arm, BodyCovering covering)
    {
        float h = skeleton.Build.Height;
        float g = skeleton.Build.Girth;
        MaterialSlot upper = covering[BodyRegion.UpperArm];
        MaterialSlot lower = covering[BodyRegion.Forearm];
        float shoulder = 0.058f * g * h;
        float elbow = 0.044f * g * h;
        float wrist = 0.034f * h;
        float upperLength = Vector3.Distance(arm.Root, arm.Joint);
        float lowerLength = Vector3.Distance(arm.Joint, arm.End);
        s.Sphere(arm.Root, 0.068f * g * h, upper, FleshBlend * h)
         .Tube(arm.Root, arm.Joint, shoulder, elbow, upper, 0.03f * h)
         .Ellipsoid(arm.AlongUpper(0.45f), new Vector3(shoulder * 0.95f, upperLength * 0.3f, shoulder * 0.95f), upper, Rotations.AimY(arm.UpperDirection), 0.03f * h)
         .Tube(arm.Joint, arm.End, elbow * 1.02f, wrist, lower, 0.03f * h)
         .Ellipsoid(arm.AlongLower(0.3f), new Vector3(elbow * 1.08f, lowerLength * 0.25f, elbow * 1.08f), lower, Rotations.AimY(arm.LowerDirection), 0.03f * h);
        Fist(s, arm, covering[BodyRegion.Hand], skeleton.Build.HandUnit);
    }

    /// <summary>A closed hand: a squarish fist past the wrist with the thumb laid along it.</summary>
    private static void Fist(SculptBuilder s, Limb arm, MaterialSlot material, float unit)
    {
        Quaternion along = Rotations.AimY(arm.LowerDirection);
        s.RoundBox(arm.Beyond(HandGrip.FistOffset * unit), new Vector3(0.036f, 0.042f, 0.03f) * unit, 0.02f * unit, material, along, 0.02f * unit)
         .Ellipsoid(arm.Beyond(0.025f * unit) + (Vector3.Transform(new Vector3(0f, 0f, 0.028f), along) * unit), new Vector3(0.014f, 0.028f, 0.014f) * unit, material, along, 0.012f * unit);
    }

    private static void Leg(SculptBuilder s, HumanSkeleton skeleton, Limb leg, BodyCovering covering)
    {
        float h = skeleton.Build.Height;
        float g = skeleton.Build.Girth;
        MaterialSlot thigh = covering[BodyRegion.Thigh];
        MaterialSlot shin = covering[BodyRegion.Shin];
        float hip = 0.088f * g * h;
        float knee = 0.058f * g * h;
        float ankle = 0.04f * h;
        float thighLength = Vector3.Distance(leg.Root, leg.Joint);
        float shinLength = Vector3.Distance(leg.Joint, leg.End);
        s.Tube(leg.Root, leg.Joint, hip, knee, thigh, 0.03f * h)
         .Ellipsoid(leg.AlongUpper(0.4f) + (new Vector3(0f, 0f, 0.015f) * h), new Vector3(hip * 0.98f, thighLength * 0.32f, hip * 0.98f), thigh, Rotations.AimY(leg.UpperDirection), 0.03f * h)
         .Tube(leg.Joint, leg.End, knee, ankle, shin, 0.03f * h)
         .Ellipsoid(leg.AlongLower(0.28f) - (new Vector3(0f, 0f, 0.022f) * h), new Vector3(knee * 1.05f, shinLength * 0.22f, knee * 1.05f), shin, Rotations.AimY(leg.LowerDirection), 0.03f * h);
        Foot(s, leg, covering[BodyRegion.Foot], skeleton.Build.FootUnit);
    }

    /// <summary>A foot flat on the ground, pointing where the knee bends.</summary>
    private static void Foot(SculptBuilder s, Limb leg, MaterialSlot material, float unit)
    {
        Vector3 toes = HumanSkeleton.ToesOf(leg);
        Vector3 centre = (leg.End + (toes * 0.055f * unit)) with { Y = 0.038f * unit };
        s.Ellipsoid(centre, new Vector3(0.045f, 0.038f, 0.11f) * unit, material, Rotations.Heading(toes), 0.03f * unit);
    }
}
