using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace PixelForge.Anatomy;

/// <summary>Hair and beards over a <see cref="FaceSculptor"/> head, in the skeleton's head frame.</summary>
public static class HairSculptor
{
    public static void Sculpt(ModelBuilder model, HumanSkeleton skeleton, HairStyle style, MaterialSlot hair)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(skeleton);
        if (style == HairStyle.Bald)
        {
            return;
        }

        float h = skeleton.Build.HeadUnit;
        SculptBuilder head = skeleton.HeadFrame(model);
        head.Ellipsoid(new Vector3(0f, 0.045f, -0.018f) * h, new Vector3(0.103f, 0.09f, 0.112f) * h, hair);
        switch (style)
        {
            case HairStyle.Swept:
                head.BezierTube(new Vector3(0f, 0.03f, -0.06f) * h, new Vector3(0.03f, -0.08f, -0.10f) * h, new Vector3(0f, -0.22f, -0.11f) * h, 0.085f * h, 0.042f * h, hair, 0.025f * h);
                break;
            case HairStyle.Flowing:
                head.BezierTube(new Vector3(0f, 0.01f, -0.05f) * h, new Vector3(0f, -0.15f, -0.11f) * h, new Vector3(0.02f, -0.32f, -0.08f) * h, 0.1f * h, 0.075f * h, hair, 0.025f * h)
                    .Pair(new QuadraticBezierShape(Vector3.Zero, new Vector3(0.03f, -0.12f, 0.02f) * h, new Vector3(0.01f, -0.24f, 0.03f) * h, 0.04f * h, 0.025f * h), new Vector3(0.085f, -0.01f, 0.01f) * h, hair, null, 0.02f * h);
                break;
            case HairStyle.Topknot:
                head.Sphere(new Vector3(0f, 0.13f, -0.06f) * h, 0.045f * h, hair, 0.015f * h);
                break;
            case HairStyle.Crest:
                head.RoundBox(new Vector3(0f, 0.12f, -0.02f) * h, new Vector3(0.022f, 0.045f, 0.1f) * h, 0.015f * h, hair, null, 0.02f * h);
                break;
            case HairStyle.Cropped:
                break;
            case HairStyle.Bald:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(style), style, "Unsupported hair style.");
        }
    }

    /// <summary>A full beard along the jaw and chin.</summary>
    public static void Beard(ModelBuilder model, HumanSkeleton skeleton, MaterialSlot hair)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.HeadUnit;
        skeleton.HeadFrame(model)
            .Ellipsoid(new Vector3(0f, -0.09f, 0.05f) * h, new Vector3(0.078f, 0.06f, 0.065f) * h, hair)
            .Ellipsoid(new Vector3(0f, -0.14f, 0.07f) * h, new Vector3(0.04f, 0.04f, 0.035f) * h, hair, null, 0.02f * h);
    }
}
