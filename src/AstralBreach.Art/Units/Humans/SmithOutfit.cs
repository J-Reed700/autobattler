using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>A forge-worker bared to the waist: leather apron and trousers, a heavy pauldron, smithing gauntlets and boots.</summary>
public static class SmithOutfit
{
    public static BodyCovering Covering { get; } = BodyCovering.Bare
        .With(MaterialSlot.Hide, BodyRegion.Pelvis, BodyRegion.Thigh, BodyRegion.Shin)
        .With(MaterialSlot.Gunmetal, BodyRegion.Foot);

    public static void Dress(ModelBuilder model, HumanSkeleton skeleton, SurfacePattern? pattern = null)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.Height;
        float g = skeleton.Build.Girth;
        skeleton.TorsoFrame(model).NewGroup().WithPattern(pattern)
            .RoundBox(new Vector3(0f, -0.2f, 0.115f * g) * h, new Vector3(0.13f, 0.2f, 0.014f) * h, 0.01f * h, MaterialSlot.Hide)
            .WithPattern(null)
            .Tube(new Vector3(0.11f, 0.0f, 0.125f * g) * h, new Vector3(0.1f, 0.23f, 0.02f) * h, 0.01f * h, 0.01f * h, MaterialSlot.Hide)
            .Tube(new Vector3(-0.11f, 0.0f, 0.125f * g) * h, new Vector3(-0.1f, 0.23f, 0.02f) * h, 0.01f * h, 0.01f * h, MaterialSlot.Hide);
        skeleton.PelvisFrame(model)
            .TaperedBox(new Vector3(0f, -0.26f, 0.13f) * h, new Vector3(0.14f, 0.26f, 0.014f) * h, 0.85f, 0.01f * h, MaterialSlot.Hide, Rotations.AboutX(-6f));
        ArmourKit.Belt(model, skeleton, MaterialSlot.Gunmetal);
        ArmourKit.Pauldron(model, skeleton, skeleton.LeftArm, (MaterialSlot.Armor, MaterialSlot.Trim, 1.2f));
        foreach (Limb arm in new[] { skeleton.RightArm, skeleton.LeftArm })
        {
            ArmourKit.Gauntlet(model, skeleton, arm, MaterialSlot.Gunmetal);
            ArmourKit.Vambrace(model, skeleton, arm, MaterialSlot.Hide);
        }

        ArmourKit.Boot(model, skeleton, skeleton.RightLeg, MaterialSlot.Gunmetal);
        ArmourKit.Boot(model, skeleton, skeleton.LeftLeg, MaterialSlot.Gunmetal);
    }
}
