using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>A skirmisher's fitted leathers: gloves, a bandolier across the chest, wrapped forearms and a trailing scarf.</summary>
public static class LeatherOutfit
{
    public static BodyCovering Covering { get; } = BodyCovering.Uniform(MaterialSlot.Armor)
        .With(MaterialSlot.Hide, BodyRegion.Pelvis, BodyRegion.Thigh)
        .With(MaterialSlot.Gunmetal, BodyRegion.Hand, BodyRegion.Foot)
        .With(MaterialSlot.Cloth, BodyRegion.Neck);

    public static void Dress(ModelBuilder model, HumanSkeleton skeleton)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.Height;
        float g = skeleton.Build.Girth;
        ArmourKit.Belt(model, skeleton, MaterialSlot.Gunmetal);
        skeleton.TorsoFrame(model)
            .Tube(new Vector3(0.15f * g, 0.16f, 0.06f) * h, new Vector3(-0.13f * g, -0.16f, 0.11f) * h, 0.016f * h, 0.016f * h, MaterialSlot.Gunmetal)
            .RoundBox(new Vector3(0.02f, 0f, 0.13f * g) * h, new Vector3(0.026f, 0.02f, 0.012f) * h, 0.006f * h, MaterialSlot.Trim)
            .Tube(new Vector3(0f, 0.25f, -0.04f) * h, new Vector3(-0.14f, 0.18f, -0.2f) * h, 0.04f * h, 0.03f * h, MaterialSlot.Trim, 0.02f * h)
            .Tube(new Vector3(-0.14f, 0.18f, -0.2f) * h, new Vector3(-0.34f, -0.02f, -0.3f) * h, 0.03f * h, 0.014f * h, MaterialSlot.Trim, 0.02f * h);
        ArmourKit.Pauldron(model, skeleton, skeleton.LeftArm, (MaterialSlot.Plate, MaterialSlot.Gunmetal, 0.7f));
        ArmourKit.Vambrace(model, skeleton, skeleton.RightArm, MaterialSlot.Gunmetal);
        ArmourKit.Vambrace(model, skeleton, skeleton.LeftArm, MaterialSlot.Gunmetal);
        ArmourKit.Boot(model, skeleton, skeleton.RightLeg, MaterialSlot.Gunmetal);
        ArmourKit.Boot(model, skeleton, skeleton.LeftLeg, MaterialSlot.Gunmetal);
        new SculptBuilder(model).Sphere(skeleton.RightLeg.AlongUpper(0.45f) + (new Vector3(0.07f, 0f, 0.03f) * h), 0.03f * h, MaterialSlot.Gunmetal);
    }
}
