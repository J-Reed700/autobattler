using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>Full harness over mail: breastplate, faulds and tabard, layered pauldrons, plate limbs, a gorget.</summary>
public static class KnightOutfit
{
    public static BodyCovering Covering { get; } = BodyCovering.Uniform(MaterialSlot.Gunmetal);

    public static void Dress(ModelBuilder model, HumanSkeleton skeleton, SurfacePattern? pattern = null)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        ArmourKit.Cuirass(model, skeleton, (MaterialSlot.Armor, MaterialSlot.Trim, 1f), pattern);
        ArmourKit.Faulds(model, skeleton, MaterialSlot.Plate, MaterialSlot.Trim);
        ArmourKit.Tabard(model, skeleton, 0.36f, MaterialSlot.Cloth);
        Gorget(model, skeleton);
        foreach (Limb arm in new[] { skeleton.RightArm, skeleton.LeftArm })
        {
            ArmourKit.Pauldron(model, skeleton, arm, (MaterialSlot.Plate, MaterialSlot.Trim, 1f));
            ArmourKit.ArmHarness(model, skeleton, arm, (MaterialSlot.Plate, MaterialSlot.Trim, 1f));
            ArmourKit.Gauntlet(model, skeleton, arm, MaterialSlot.Gunmetal);
        }

        foreach (Limb leg in new[] { skeleton.RightLeg, skeleton.LeftLeg })
        {
            ArmourKit.LegHarness(model, skeleton, leg, (MaterialSlot.Plate, MaterialSlot.Trim, 1f));
        }
    }

    private static void Gorget(ModelBuilder model, HumanSkeleton skeleton)
    {
        float h = skeleton.Build.Height;
        skeleton.TorsoFrame(model).Tube(new Vector3(0f, 0.22f, 0f) * h, new Vector3(0f, 0.29f, 0f) * h, 0.085f * h, 0.062f * h, MaterialSlot.Plate);
    }
}
