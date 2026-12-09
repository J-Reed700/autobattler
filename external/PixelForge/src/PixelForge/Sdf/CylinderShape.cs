using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>A cylinder along local Y with rounded rims.</summary>
public sealed record CylinderShape(float Radius, float HalfHeight, float Rounding) : ISdfShape
{
    public float BoundingRadius => MathF.Sqrt((Radius * Radius) + (HalfHeight * HalfHeight)) + Rounding;

    public float Distance(Vector3 p)
    {
        float radial = MathF.Sqrt((p.X * p.X) + (p.Z * p.Z)) - Radius + Rounding;
        float axial = MathF.Abs(p.Y) - HalfHeight + Rounding;
        float outside = new Vector2(MathF.Max(radial, 0f), MathF.Max(axial, 0f)).Length();
        return MathF.Min(MathF.Max(radial, axial), 0f) + outside - Rounding;
    }
}
