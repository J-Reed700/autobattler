using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>A marksman's field kit: uniform shirt and trousers, a plate carrier with pouches, knee pads, gloves and boots.</summary>
public static class FatiguesOutfit
{
    public static BodyCovering Covering { get; } = BodyCovering.Uniform(MaterialSlot.Armor)
        .With(MaterialSlot.Cloth, BodyRegion.Chest, BodyRegion.Abdomen, BodyRegion.UpperArm, BodyRegion.Forearm)
        .With(MaterialSlot.Gunmetal, BodyRegion.Hand)
        .With(MaterialSlot.Skin, BodyRegion.Neck);

    public static void Dress(ModelBuilder model, HumanSkeleton skeleton, SurfacePattern? pattern = null)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.Height;
        float g = skeleton.Build.Girth;
        skeleton.TorsoFrame(model).NewGroup().WithPattern(pattern)
            .Ellipsoid(new Vector3(0f, 0.03f, 0.008f) * h, new Vector3(0.182f * g, 0.15f, 0.128f * g) * h, MaterialSlot.Gunmetal)
            .RoundBox(new Vector3(0f, 0.05f, 0.1f * g) * h, new Vector3(0.12f * g, 0.08f, 0.03f) * h, 0.02f * h, MaterialSlot.Plate)
            .WithPattern(null)
            .Tube(new Vector3(0.1f, 0.17f, 0.06f) * h, new Vector3(0.11f, 0.2f, -0.06f) * h, 0.018f * h, 0.018f * h, MaterialSlot.Gunmetal)
            .Tube(new Vector3(-0.1f, 0.17f, 0.06f) * h, new Vector3(-0.11f, 0.2f, -0.06f) * h, 0.018f * h, 0.018f * h, MaterialSlot.Gunmetal)
            .RoundBox(new Vector3(-0.07f, -0.08f, 0.135f * g) * h, new Vector3(0.035f, 0.04f, 0.025f) * h, 0.012f * h, MaterialSlot.Gunmetal)
            .RoundBox(new Vector3(0f, -0.08f, 0.14f * g) * h, new Vector3(0.03f, 0.04f, 0.025f) * h, 0.012f * h, MaterialSlot.Gunmetal)
            .RoundBox(new Vector3(0.07f, -0.08f, 0.135f * g) * h, new Vector3(0.035f, 0.04f, 0.025f) * h, 0.012f * h, MaterialSlot.Gunmetal)
            .Sphere(new Vector3(0.08f, 0.1f, 0.14f * g) * h, 0.014f * h, MaterialSlot.Energy);
        ArmourKit.Belt(model, skeleton, MaterialSlot.Gunmetal);
        ArmourKit.Pauldron(model, skeleton, skeleton.RightArm, (MaterialSlot.Plate, MaterialSlot.Gunmetal, 0.7f));
        foreach (Limb leg in new[] { skeleton.RightLeg, skeleton.LeftLeg })
        {
            new PixelForge.Rigging.SculptBuilder(model).Ellipsoid(leg.Joint + (new Vector3(0f, 0f, 0.035f) * h), new Vector3(0.06f, 0.06f, 0.045f) * h, MaterialSlot.Plate);
            ArmourKit.Boot(model, skeleton, leg, MaterialSlot.Gunmetal);
        }
    }
}
