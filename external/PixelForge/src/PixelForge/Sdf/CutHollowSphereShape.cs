using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>
/// A spherical bowl or dome of radius <see cref="Radius"/> and wall thickness <see cref="Thickness"/>,
/// cut open along <c>y = CutHeight</c> (exact analytic IQ <c>sdCutHollowSphere</c>).
/// </summary>
public sealed record CutHollowSphereShape : ISdfShape
{
    private readonly float _w;

    public CutHollowSphereShape(float radius, float cutHeight, float thickness)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);
        ArgumentOutOfRangeException.ThrowIfNegative(thickness);
        Radius = radius;
        CutHeight = Math.Clamp(cutHeight, -radius * 0.98f, radius * 0.98f);
        Thickness = thickness;
        _w = MathF.Sqrt(MathF.Max(0f, (radius * radius) - (CutHeight * CutHeight)));
        BoundingRadius = radius + thickness + 0.01f;
    }

    public float Radius { get; }

    public float CutHeight { get; }

    public float Thickness { get; }

    public float BoundingRadius { get; }

    public float Distance(Vector3 p)
    {
        float qx = MathF.Sqrt((p.X * p.X) + (p.Z * p.Z));
        float qy = p.Y;
        if (CutHeight * qx < _w * qy)
        {
            float dx = qx - _w;
            float dy = qy - CutHeight;
            return MathF.Sqrt((dx * dx) + (dy * dy)) - Thickness;
        }

        return MathF.Abs(MathF.Sqrt((qx * qx) + (qy * qy)) - Radius) - Thickness;
    }
}
