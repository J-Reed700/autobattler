using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>A crystal: an octahedron stretched by <paramref name="Radii"/> (a conservative distance bound).</summary>
public sealed record OctahedronShape(Vector3 Radii) : ISdfShape
{
    private const float InverseSqrtThree = 0.57735027f;

    public float BoundingRadius => MathF.Max(Radii.X, MathF.Max(Radii.Y, Radii.Z));

    public float Distance(Vector3 p)
    {
        Vector3 q = Vector3.Abs(p) / Radii;
        float minRadius = MathF.Min(Radii.X, MathF.Min(Radii.Y, Radii.Z));
        return (q.X + q.Y + q.Z - 1f) * InverseSqrtThree * minRadius;
    }
}
