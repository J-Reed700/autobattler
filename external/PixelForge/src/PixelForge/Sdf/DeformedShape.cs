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
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported deform kind.");
        }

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
        DeformKind.BendX => new DeformedShape(Inner.MirroredX(), Kind, Amount),
        _ => throw new InvalidOperationException($"Unsupported deform kind '{Kind}'."),
    };

    private Vector3 Warp(Vector3 p) => Kind switch
    {
        DeformKind.BendX => BendX(p, Amount),
        DeformKind.BendZ => BendZ(p, Amount),
        DeformKind.TwistY => Twist(p, Amount),
        _ => throw new InvalidOperationException($"Unsupported deform kind '{Kind}'."),
    };

    private static Vector3 BendX(Vector3 p, float k)
    {
        (float x, float y) = Bend(p.X, p.Y, k);
        return new Vector3(x, y, p.Z);
    }

    private static Vector3 BendZ(Vector3 p, float k)
    {
        (float z, float y) = Bend(p.Z, p.Y, k);
        return new Vector3(p.X, y, z);
    }

    private static (float Axis, float Y) Bend(float axis, float y, float k)
    {
        (float s, float c) = MathF.SinCos(k * axis);
        return ((c * axis) - (s * y), (s * axis) + (c * y));
    }

    private static Vector3 Twist(Vector3 p, float k)
    {
        (float s, float c) = MathF.SinCos(k * p.Y);
        return new Vector3((c * p.X) - (s * p.Z), p.Y, (s * p.X) + (c * p.Z));
    }
}
