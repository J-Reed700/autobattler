using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>
/// A hard-surface box with crisp 45° planar chamfers instead of rounded edges, producing flat specular bevels
/// and razor-straight edges for armour plates, shields, crates and gun breeches.
/// </summary>
public sealed record BevelBoxShape(Vector3 HalfExtents, float Chamfer) : ISdfShape
{
    private const float InvSqrtTwo = 0.70710678f;

    public float BoundingRadius => HalfExtents.Length();

    public float Distance(Vector3 p)
    {
        Vector3 q = Vector3.Abs(p) - HalfExtents;
        float box = Vector3.Max(q, Vector3.Zero).Length() + MathF.Min(MathF.Max(q.X, MathF.Max(q.Y, q.Z)), 0f);
        float maxChamfer = MathF.Min(HalfExtents.X, MathF.Min(HalfExtents.Y, HalfExtents.Z)) * 0.9f;
        float c = Math.Clamp(Chamfer, 0f, maxChamfer);
        if (c <= 0f)
        {
            return box;
        }

        float bevel = (MathF.Max(q.X + q.Y, MathF.Max(q.X + q.Z, q.Y + q.Z)) + c) * InvSqrtTwo;
        return MathF.Max(box, bevel);
    }
}
