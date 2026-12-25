using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace PixelForge.Anatomy;

/// <summary>
/// Sculpts a head in the skeleton's head frame: cranium, jaw and chin, brow ridge, nose, ears, dark eyes and
/// brows. Proportions are an adult's; at portrait sizes the eyes and brows land as the one or two pixels a
/// pixel artist would place by hand.
/// </summary>
public static class FaceSculptor
{
    public static void Sculpt(
        ModelBuilder model,
        HumanSkeleton skeleton,
        MaterialSlot skin,
        MaterialSlot brows,
        EyeDetail eyes)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.HeadUnit;
        float jaw = 1f + (0.12f * skeleton.Build.Muscle);
        SculptBuilder head = skeleton.HeadFrame(model);
        head.Ellipsoid(Vector3.Zero, new Vector3(0.095f, 0.115f, 0.11f) * h, skin)
            .Ellipsoid(new Vector3(0f, -0.07f, 0.035f) * h, new Vector3(0.07f * jaw, 0.06f, 0.075f) * h, skin, null, 0.04f * h)
            .Ellipsoid(new Vector3(0f, -0.105f, 0.07f) * h, new Vector3(0.03f * jaw, 0.025f, 0.03f) * h, skin, null, 0.03f * h)
            .Ellipsoid(new Vector3(0f, 0.02f, 0.085f) * h, new Vector3(0.075f, 0.02f, 0.03f) * h, skin, null, 0.02f * h)
            .Add(new RoundConeShape(new Vector3(0f, 0f, 0.105f) * h, new Vector3(0f, -0.045f, 0.125f) * h, 0.008f * h, 0.016f * h), Vector3.Zero, skin, null, 0.015f * h)
            .Pair(new EllipsoidShape(new Vector3(0.015f, 0.03f, 0.02f) * h), new Vector3(0.095f, -0.01f, 0f) * h, skin, null, 0.01f * h);
        switch (eyes)
        {
            case EyeDetail.Sculpted3D:
                Features(head, h, brows);
                break;
            case EyeDetail.RecessedForStamp:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(eyes), eyes, "Unsupported eye detail.");
        }
    }

    /// <summary>
    /// Only the eyes and brows, for a head whose skull is someone else's: a hood's shadowed face. The eyes are small
    /// boxes, not ellipsoids, because an ellipse two or three pixels across rasterises as a plus sign whenever its
    /// centre lands on a pixel, while a box always lands as the solid block a pixel artist would place.
    /// </summary>
    public static void Features(SculptBuilder head, float height, MaterialSlot brows)
    {
        ArgumentNullException.ThrowIfNull(head);
        head.Pair(new RoundBoxShape(new Vector3(0.011f, 0.014f, 0.01f) * height, 0.002f * height), new Vector3(0.037f, -0.004f, 0.102f) * height, MaterialSlot.Abyss)
            .Pair(new EllipsoidShape(new Vector3(0.03f, 0.008f, 0.012f) * height), new Vector3(0.038f, 0.026f, 0.1f) * height, brows, Rotations.AboutZ(-8f));
    }
}
