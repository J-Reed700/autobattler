using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>Closed helms built in the skeleton's head frame, so they turn with the head.</summary>
public static class HelmSculptor
{
    /// <summary>
    /// A close helm: a domed bowl, a flat-faced visor with a keel down the middle and a lit eye slit across it, and a
    /// tail flaring down over the nape. Flat faces take hard cel bands, so it reads as forged plate, not a ball.
    /// </summary>
    public static void Sallet(ModelBuilder model, HumanSkeleton skeleton)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.HeadUnit;
        skeleton.HeadFrame(model)
            .Ellipsoid(new Vector3(0f, 0.025f, -0.01f) * h, new Vector3(0.112f, 0.12f, 0.125f) * h, MaterialSlot.Armor)
            .Ellipsoid(new Vector3(0f, -0.07f, -0.08f) * h, new Vector3(0.108f, 0.035f, 0.08f) * h, MaterialSlot.Armor, Rotations.AboutX(-25f), 0.02f * h)
            .BevelBox(new Vector3(0f, -0.04f, 0.045f) * h, new Vector3(0.098f, 0.085f, 0.08f) * h, 0.03f * h, MaterialSlot.Plate)
            .BevelBox(new Vector3(0f, -0.06f, 0.125f) * h, new Vector3(0.014f, 0.055f, 0.015f) * h, 0.007f * h, MaterialSlot.Plate, Rotations.AboutX(-8f))
            .Tube(new Vector3(0f, 0.13f, 0.07f) * h, new Vector3(0f, 0.15f, -0.12f) * h, 0.014f * h, 0.012f * h, MaterialSlot.Trim)
            .RoundBox(new Vector3(0f, 0.008f, 0.122f) * h, new Vector3(0.08f, 0.01f, 0.02f) * h, 0.006f * h, MaterialSlot.Energy);
    }

    /// <summary>A swept plume of cloth trailing back from the crown.</summary>
    public static void Crest(ModelBuilder model, HumanSkeleton skeleton)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.HeadUnit;
        skeleton.HeadFrame(model)
            .Tube(new Vector3(0f, 0.13f, 0.04f) * h, new Vector3(0f, 0.2f, -0.1f) * h, 0.03f * h, 0.035f * h, MaterialSlot.Cloth, 0.02f * h)
            .Tube(new Vector3(0f, 0.2f, -0.1f) * h, new Vector3(0f, 0.1f, -0.26f) * h, 0.035f * h, 0.015f * h, MaterialSlot.Cloth, 0.02f * h);
    }

    /// <summary>Curved horns sweeping up and back from the temples.</summary>
    public static void Horns(ModelBuilder model, HumanSkeleton skeleton)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.HeadUnit;
        SculptBuilder head = skeleton.HeadFrame(model);
        foreach (float side in new[] { 1f, -1f })
        {
            var root = new Vector3(0.1f * side, 0.06f, 0f);
            var bend = new Vector3(0.17f * side, 0.12f, -0.03f);
            var tip = new Vector3(0.17f * side, 0.24f, -0.08f);
            head.Tube(root * h, bend * h, 0.032f * h, 0.022f * h, MaterialSlot.Bone, 0.01f * h)
                .Tube(bend * h, tip * h, 0.022f * h, 0.005f * h, MaterialSlot.Bone, 0.01f * h);
        }
    }
}
