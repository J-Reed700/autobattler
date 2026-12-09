using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>A box of half extents <paramref name="HalfExtents"/> whose edges are rounded by <paramref name="Rounding"/>.</summary>
public sealed record RoundBoxShape(Vector3 HalfExtents, float Rounding) : ISdfShape
{
    public float BoundingRadius => HalfExtents.Length() + Rounding;

    public float Distance(Vector3 p)
    {
        Vector3 q = Vector3.Abs(p) - HalfExtents + new Vector3(Rounding);
        float outside = Vector3.Max(q, Vector3.Zero).Length();
        float inside = MathF.Min(MathF.Max(q.X, MathF.Max(q.Y, q.Z)), 0f);
        return outside + inside - Rounding;
    }
}
