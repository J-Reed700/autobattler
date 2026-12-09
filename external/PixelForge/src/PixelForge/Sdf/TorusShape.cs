using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>A ring lying in the local XZ plane.</summary>
public sealed record TorusShape(float MajorRadius, float MinorRadius) : ISdfShape
{
    public float BoundingRadius => MajorRadius + MinorRadius;

    public float Distance(Vector3 p)
    {
        float ring = MathF.Sqrt((p.X * p.X) + (p.Z * p.Z)) - MajorRadius;
        return MathF.Sqrt((ring * ring) + (p.Y * p.Y)) - MinorRadius;
    }
}
