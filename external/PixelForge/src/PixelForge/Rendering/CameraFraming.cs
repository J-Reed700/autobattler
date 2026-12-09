using System.Numerics;
using PixelForge.Sdf;

namespace PixelForge.Rendering;

/// <summary>
/// Frames a model automatically. The coarse probe starts from the model's projected AABB so models of any scale
/// or world offset are enclosed; a second probe near final zoom measures the silhouette and frames it tightly.
/// </summary>
public static class CameraFraming
{
    private const int CoarseResolution = 72;
    private const float RefineZoomOut = 1.3f;
    private const int ProbeSteps = 128;

    public static OrthoCamera Fit(SdfModel subject, CameraAngle angle, int width, int height, FrameMargins margins)
    {
        ArgumentNullException.ThrowIfNull(subject);
        ArgumentNullException.ThrowIfNull(angle);
        ArgumentNullException.ThrowIfNull(margins);
        ValidateMargins(width, height, margins);
        OrthoCamera coarse = CoarseCamera(subject, angle);
        OrthoCamera estimate = FitTo(coarse, Extent(subject, coarse), width, height, margins);
        OrthoCamera refine = estimate with { PixelWorldSize = estimate.PixelWorldSize * RefineZoomOut };
        return FitTo(refine, Extent(subject, refine), width, height, margins);
    }

    private static void ValidateMargins(int width, int height, FrameMargins margins)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        ArgumentOutOfRangeException.ThrowIfNegative(margins.Left);
        ArgumentOutOfRangeException.ThrowIfNegative(margins.Right);
        ArgumentOutOfRangeException.ThrowIfNegative(margins.Top);
        ArgumentOutOfRangeException.ThrowIfNegative(margins.Bottom);
        if (margins.Left + margins.Right >= width || margins.Top + margins.Bottom >= height)
        {
            throw new ArgumentOutOfRangeException(nameof(margins), "Frame margins leave no drawable pixels.");
        }
    }

    private static OrthoCamera CoarseCamera(SdfModel subject, CameraAngle angle)
    {
        Vector3 center = (subject.BoundsMin + subject.BoundsMax) * 0.5f;
        var probe = new OrthoCamera(center, angle.YawDegrees, angle.PitchDegrees, 1f, CoarseResolution, CoarseResolution);
        float maxU = 0f;
        float maxV = 0f;
        Vector3 half = (subject.BoundsMax - subject.BoundsMin) * 0.5f;
        for (int ix = -1; ix <= 1; ix += 2)
        {
            for (int iy = -1; iy <= 1; iy += 2)
            {
                for (int iz = -1; iz <= 1; iz += 2)
                {
                    var corner = new Vector3(half.X * ix, half.Y * iy, half.Z * iz);
                    maxU = MathF.Max(maxU, MathF.Abs(Vector3.Dot(corner, probe.Right)));
                    maxV = MathF.Max(maxV, MathF.Abs(Vector3.Dot(corner, probe.Up)));
                }
            }
        }

        float coarseSpan = MathF.Max(MathF.Max(maxU, maxV) * 2.3f, 0.05f);
        return probe with { PixelWorldSize = coarseSpan / CoarseResolution };
    }

    private static OrthoCamera FitTo(OrthoCamera probe, (Vector2 Min, Vector2 Max) extent, int width, int height, FrameMargins margins)
    {
        float spanU = extent.Max.X - extent.Min.X + probe.PixelWorldSize;
        float spanV = extent.Max.Y - extent.Min.Y + probe.PixelWorldSize;
        float pixel = MathF.Max(spanU / (width - margins.Left - margins.Right), spanV / (height - margins.Top - margins.Bottom));
        var center = (extent.Min + extent.Max) * 0.5f;
        float shiftU = (margins.Right - margins.Left) * 0.5f * pixel;
        float shiftV = (margins.Bottom - margins.Top) * 0.5f * pixel;
        Vector3 target = probe.Target + (probe.Right * (center.X + shiftU)) + (probe.Up * (center.Y - shiftV));
        return new OrthoCamera(target, probe.YawDegrees, probe.PitchDegrees, pixel, width, height);
    }

    private static (Vector2 Min, Vector2 Max) Extent(SdfModel model, OrthoCamera probe)
    {
        var globalMin = new Vector2(float.MaxValue);
        var globalMax = new Vector2(float.MinValue);
        object mergeLock = new();
        float threshold = probe.PixelWorldSize * 0.42f;
        Parallel.For(0, probe.Height, y =>
        {
            var rowMin = new Vector2(float.MaxValue);
            var rowMax = new Vector2(float.MinValue);
            for (int x = 0; x < probe.Width; x++)
            {
                (Vector3 origin, Vector3 direction) = probe.RayFor(x, y);
                if (Hits(model, origin, direction, threshold))
                {
                    var uv = new Vector2((x + 0.5f - (probe.Width * 0.5f)) * probe.PixelWorldSize, ((probe.Height * 0.5f) - (y + 0.5f)) * probe.PixelWorldSize);
                    rowMin = Vector2.Min(rowMin, uv);
                    rowMax = Vector2.Max(rowMax, uv);
                }
            }

            if (rowMin.X <= rowMax.X)
            {
                lock (mergeLock)
                {
                    globalMin = Vector2.Min(globalMin, rowMin);
                    globalMax = Vector2.Max(globalMax, rowMax);
                }
            }
        });

        return globalMin.X > globalMax.X ? throw new InvalidOperationException("The model is not visible from the probe camera.") : (globalMin, globalMax);
    }

    private static bool Hits(SdfModel model, Vector3 origin, Vector3 direction, float threshold)
    {
        if (!model.IntersectBounds(origin, direction, threshold, out float tEnter, out float tExit))
        {
            return false;
        }

        float t = MathF.Max(0f, tEnter);
        float maxT = MathF.Min(OrthoCamera.MaxDistance, tExit);
        for (int i = 0; i < ProbeSteps && t <= maxT; i++)
        {
            float d = model.Distance(origin + (direction * t));
            if (d < threshold)
            {
                return true;
            }

            t += d;
        }

        return false;
    }
}
