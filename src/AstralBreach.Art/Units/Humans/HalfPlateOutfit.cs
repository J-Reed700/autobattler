using PixelForge.Anatomy;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>A line soldier's kit: breastplate over a padded coat, one heavy pauldron, vambraces and greaves.</summary>
public static class HalfPlateOutfit
{
    public static BodyCovering Covering { get; } = BodyCovering.Uniform(MaterialSlot.Cloth)
        .With(MaterialSlot.Hide, BodyRegion.Hand, BodyRegion.Shin, BodyRegion.Foot)
        .With(MaterialSlot.Skin, BodyRegion.Neck);

    public static void Dress(ModelBuilder model, HumanSkeleton skeleton, SurfacePattern? pattern = null)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        ArmourKit.Cuirass(model, skeleton, (MaterialSlot.Armor, MaterialSlot.Trim, 1f), pattern);
        ArmourKit.Belt(model, skeleton, MaterialSlot.Hide);
        ArmourKit.Tabard(model, skeleton, 0.3f, MaterialSlot.Cloth);
        ArmourKit.Pauldron(model, skeleton, skeleton.RightArm, (MaterialSlot.Plate, MaterialSlot.Trim, 1.1f));
        ArmourKit.Pauldron(model, skeleton, skeleton.LeftArm, (MaterialSlot.Armor, MaterialSlot.Trim, 0.8f));
        ArmourKit.Vambrace(model, skeleton, skeleton.RightArm, MaterialSlot.Plate);
        ArmourKit.Vambrace(model, skeleton, skeleton.LeftArm, MaterialSlot.Plate);
        ArmourKit.Greave(model, skeleton, skeleton.RightLeg, MaterialSlot.Plate);
        ArmourKit.Greave(model, skeleton, skeleton.LeftLeg, MaterialSlot.Plate);
    }
}
