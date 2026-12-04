using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>
/// Massive powered plate over a bodyglove: an oversized cuirass and stacked pauldrons that bury the neck, thick
/// armoured limbs, heavy gauntlets and sabatons. The wearer is still a person underneath, so it moves like one.
/// </summary>
public static class PowerArmourOutfit
{
    private const float Plate = 1.28f;

    public static BodyCovering Covering { get; } = BodyCovering.Uniform(MaterialSlot.Gunmetal);

    public static void Dress(ModelBuilder model, HumanSkeleton skeleton, SurfacePattern? pattern = null)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.Height;
        ArmourKit.Cuirass(model, skeleton, (MaterialSlot.Armor, MaterialSlot.Trim, Plate), pattern);
        skeleton.TorsoFrame(model)
            .Ellipsoid(new Vector3(0f, -0.2f, 0.03f) * h, new Vector3(0.19f, 0.09f, 0.15f) * h, MaterialSlot.Plate)
            .Tube(new Vector3(0f, 0.2f, -0.02f) * h, new Vector3(0f, 0.29f, -0.01f) * h, 0.12f * h, 0.09f * h, MaterialSlot.Gunmetal);
        ArmourKit.Faulds(model, skeleton, MaterialSlot.Plate, MaterialSlot.Trim);
        ArmourKit.Tabard(model, skeleton, 0.3f, MaterialSlot.Cloth);
        foreach (Limb arm in new[] { skeleton.RightArm, skeleton.LeftArm })
        {
            ArmourKit.Pauldron(model, skeleton, arm, (MaterialSlot.Armor, MaterialSlot.Trim, 1.55f));
            ArmourKit.ArmHarness(model, skeleton, arm, (MaterialSlot.Plate, MaterialSlot.Gunmetal, Plate));
            ArmourKit.Gauntlet(model, skeleton, arm, MaterialSlot.Armor);
        }

        foreach (Limb leg in new[] { skeleton.RightLeg, skeleton.LeftLeg })
        {
            ArmourKit.LegHarness(model, skeleton, leg, (MaterialSlot.Armor, MaterialSlot.Gunmetal, Plate));
        }
    }
}
