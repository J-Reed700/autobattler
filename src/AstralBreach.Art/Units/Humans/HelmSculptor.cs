using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>Closed helms built in the skeleton's head frame, so they turn with the head.</summary>
public static class HelmSculptor
{
    /// <summary>
    /// A close helm: a domed bowl, a flat-faced visor with a keel down the middle and a lit eye slit across it, and a
    /// tail flaring down over the nape. Flat faces take hard cel bands, so it reads as forged plate, not a ball.
    /// </summary>
    public static void Sallet(ModelBuilder model, HumanSkeleton skeleton, EyeDetail eyes)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.HeadUnit;
        MaterialSlot slitSlot = eyes switch
        {
            EyeDetail.Sculpted3D => MaterialSlot.Energy,
            EyeDetail.RecessedForStamp => MaterialSlot.Abyss,
            _ => throw new ArgumentOutOfRangeException(nameof(eyes), eyes, "Unsupported eye detail."),
        };
        skeleton.HeadFrame(model)
            .Ellipsoid(new Vector3(0f, 0.025f, -0.01f) * h, new Vector3(0.112f, 0.12f, 0.125f) * h, MaterialSlot.Armor)
            .Ellipsoid(new Vector3(0f, -0.07f, -0.08f) * h, new Vector3(0.108f, 0.035f, 0.08f) * h, MaterialSlot.Armor, Rotations.AboutX(-25f), 0.02f * h)
            .BevelBox(new Vector3(0f, -0.04f, 0.045f) * h, new Vector3(0.098f, 0.085f, 0.08f) * h, 0.03f * h, MaterialSlot.Plate)
            .BevelBox(new Vector3(0f, -0.06f, 0.125f) * h, new Vector3(0.014f, 0.055f, 0.015f) * h, 0.007f * h, MaterialSlot.Plate, Rotations.AboutX(-8f))
            .Tube(new Vector3(0f, 0.13f, 0.07f) * h, new Vector3(0f, 0.15f, -0.12f) * h, 0.014f * h, 0.012f * h, MaterialSlot.Trim)
            .RoundBox(new Vector3(0f, 0.008f, 0.122f) * h, new Vector3(0.08f, 0.012f, 0.02f) * h, 0.006f * h, slitSlot);
    }

    /// <summary>A swept plume of cloth trailing back from the crown.</summary>
    public static void Crest(ModelBuilder model, HumanSkeleton skeleton)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.HeadUnit;
        skeleton.HeadFrame(model).NewGroup()
            .BezierTube(new Vector3(0f, 0.13f, 0.04f) * h, new Vector3(0f, 0.24f, -0.10f) * h, new Vector3(0f, 0.10f, -0.28f) * h, 0.034f * h, 0.012f * h, MaterialSlot.Cloth);
    }

    /// <summary>Curved horns sweeping up and back from the temples.</summary>
    public static void Horns(ModelBuilder model, HumanSkeleton skeleton)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.HeadUnit;
        skeleton.HeadFrame(model).NewGroup()
            .Pair(new QuadraticBezierShape(Vector3.Zero, new Vector3(0.08f, 0.08f, -0.02f) * h, new Vector3(0.07f, 0.20f, -0.09f) * h, 0.032f * h, 0.005f * h), new Vector3(0.1f, 0.06f, 0f) * h, MaterialSlot.Bone);
    }
}
