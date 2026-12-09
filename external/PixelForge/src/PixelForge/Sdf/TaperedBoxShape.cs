using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>
/// A rounded box whose X/Z extents scale linearly from the bottom (<c>-HalfExtents.Y</c>) to
/// <paramref name="TopScale"/> times that at the top: torsos, pauldrons, hulls. The warp is not an exact
/// distance, so the result is scaled down to stay a safe under-estimate for the raymarcher.
/// </summary>
public sealed record TaperedBoxShape(Vector3 HalfExtents, float TopScale, float Rounding) : ISdfShape
{
    public float BoundingRadius => (HalfExtents * new Vector3(MathF.Max(1f, TopScale), 1f, MathF.Max(1f, TopScale))).Length() + Rounding;

    public float Distance(Vector3 p)
    {
        float t = HalfExtents.Y > 1e-6f ? Math.Clamp((p.Y + HalfExtents.Y) / (2f * HalfExtents.Y), 0f, 1f) : 0.5f;
        float scale = 1f + ((TopScale - 1f) * t);
        var half = new Vector3(HalfExtents.X * scale, HalfExtents.Y, HalfExtents.Z * scale);
        Vector3 q = Vector3.Abs(p) - half + new Vector3(Rounding);
        float outside = Vector3.Max(q, Vector3.Zero).Length();
        float inside = MathF.Min(MathF.Max(q.X, MathF.Max(q.Y, q.Z)), 0f);
        float maxExtent = MathF.Max(HalfExtents.X, HalfExtents.Z);
        float slope = HalfExtents.Y > 1e-6f ? MathF.Abs(TopScale - 1f) * maxExtent / (2f * HalfExtents.Y) : 0f;
        float safety = MathF.Min(0.8f, 1f / MathF.Sqrt(1f + (slope * slope)));
        return (outside + inside - Rounding) * safety;
    }
}
