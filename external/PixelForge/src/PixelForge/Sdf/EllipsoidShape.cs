using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>Inigo Quilez's bound-corrected ellipsoid estimate.</summary>
public sealed record EllipsoidShape(Vector3 Radii) : ISdfShape
{
    public float BoundingRadius => MathF.Max(Radii.X, MathF.Max(Radii.Y, Radii.Z));

    public float Distance(Vector3 p)
    {
        float k0 = (p / Radii).Length();
        float k1 = (p / (Radii * Radii)).Length();
        return k1 < 1e-6f ? -MathF.Min(Radii.X, MathF.Min(Radii.Y, Radii.Z)) : k0 * (k0 - 1f) / k1;
    }
}
