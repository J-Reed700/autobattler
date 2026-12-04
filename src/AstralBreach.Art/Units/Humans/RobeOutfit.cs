using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>A caster's robes: floor-length skirt, a stiff mantle, bell sleeves, a sash and a hanging stole.</summary>
public static class RobeOutfit
{
    public static BodyCovering Covering { get; } = BodyCovering.Uniform(MaterialSlot.Cloth)
        .With(MaterialSlot.Skin, BodyRegion.Neck, BodyRegion.Hand);

    public static void Dress(ModelBuilder model, HumanSkeleton skeleton, SurfacePattern? pattern = null)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.Height;
        float floor = skeleton.Spine.Pelvis.Y / h;
        ArmourKit.Skirt(model, skeleton, (floor - 0.13f, 0.15f), MaterialSlot.Cloth, pattern);
        ArmourKit.Belt(model, skeleton, MaterialSlot.Trim);
        ArmourKit.Boot(model, skeleton, skeleton.RightLeg, MaterialSlot.Hide);
        ArmourKit.Boot(model, skeleton, skeleton.LeftLeg, MaterialSlot.Hide);
        skeleton.TorsoFrame(model).NewGroup().WithPattern(pattern)
            .FlutedLathe(new Vector3(0f, 0.12f, -0.01f) * h, [new Vector2(0.27f, -0.02f) * h, new Vector2(0.22f, 0.07f) * h, new Vector2(0.09f, 0.14f) * h, new Vector2(0.06f, 0.14f) * h, new Vector2(0.19f, 0.05f) * h, new Vector2(0.24f, -0.02f) * h], 0.014f * h, 6, MaterialSlot.Armor, 0.01f * h)
            .WithPattern(null)
            .TaperedBox(new Vector3(0f, -0.06f, 0.115f) * h, new Vector3(0.045f, 0.16f, 0.012f) * h, 0.8f, 0.006f * h, MaterialSlot.Armor);
        skeleton.PelvisFrame(model).NewGroup()
            .TaperedBox(new Vector3(0f, -0.4f, 0.16f) * h, new Vector3(0.05f, 0.36f, 0.014f) * h, 0.75f, 0.006f * h, MaterialSlot.Armor, PixelForge.Sdf.Rotations.AboutX(-9f));
        foreach (Limb arm in new[] { skeleton.RightArm, skeleton.LeftArm })
        {
            Sleeve(model, arm, h);
        }
    }

    private static void Sleeve(ModelBuilder model, Limb arm, float h) =>
        new PixelForge.Rigging.SculptBuilder(model).NewGroup()
            .Tube(arm.Joint, arm.AlongLower(0.85f), 0.06f * h, 0.085f * h, MaterialSlot.Cloth, 0.02f * h)
            .Tube(arm.AlongLower(0.8f), arm.AlongLower(0.9f), 0.088f * h, 0.088f * h, MaterialSlot.Trim);
}
