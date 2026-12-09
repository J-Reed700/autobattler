using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>
/// Applies a bend or twist warp in local space to an <see cref="ISdfShape"/>, scaling the resulting distance
/// by a conservative Lipschitz factor so sphere-tracing never oversteps.
/// </summary>
public sealed record DeformedShape : ISdfShape
{
    private readonly float _stepScale;

    public DeformedShape(ISdfShape inner, DeformKind kind, float amount)
    {
        Inner = inner ?? throw new ArgumentNullException(nameof(inner));
        Kind = kind;
        Amount = amount;
        float r = inner.BoundingRadius;
        _stepScale = 1f / (1f + (MathF.Abs(amount) * r * 1.2f));
        _stepScale = Math.Clamp(_stepScale, 0.35f, 1f);
        BoundingRadius = r * (1f + MathF.Min(0.65f, MathF.Abs(amount) * r * 0.45f));
    }

    public ISdfShape Inner { get; }

    public DeformKind Kind { get; }

    public float Amount { get; }

    public float BoundingRadius { get; }

    public float Distance(Vector3 p) => Inner.Distance(Warp(p)) * _stepScale;

    public ISdfShape MirroredX() => Kind switch
    {
        DeformKind.BendZ or DeformKind.TwistY => new DeformedShape(Inner.MirroredX(), Kind, -Amount),
        _ => new DeformedShape(Inner.MirroredX(), Kind, Amount),
    };

    private Vector3 Warp(Vector3 p) => Kind switch
    {
        DeformKind.BendX => Bend(p.X, p.Y, p.Z, Amount, out float x1, out float y1) ? new Vector3(x1, y1, p.Z) : p,
        DeformKind.BendZ => Bend(p.Z, p.Y, p.X, Amount, out float z1, out float y2) ? new Vector3(p.X, y2, z1) : p,
        DeformKind.TwistY => Twist(p, Amount),
        _ => p,
    };

    private static bool Bend(float axis, float y, float _, float k, out float outAxis, out float outY)
    {
        (float s, float c) = MathF.SinCos(k * axis);
        outAxis = (c * axis) - (s * y);
        outY = (s * axis) + (c * y);
        return true;
    }

    private static Vector3 Twist(Vector3 p, float k)
    {
        (float s, float c) = MathF.SinCos(k * p.Y);
        return new Vector3((c * p.X) - (s * p.Z), p.Y, (s * p.X) + (c * p.Z));
    }
}
