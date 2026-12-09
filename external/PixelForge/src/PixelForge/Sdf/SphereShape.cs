using System.Numerics;

namespace PixelForge.Sdf;

public sealed record SphereShape(float Radius) : ISdfShape
{
    public float BoundingRadius => Radius;

    public float Distance(Vector3 p) => p.Length() - Radius;
}
