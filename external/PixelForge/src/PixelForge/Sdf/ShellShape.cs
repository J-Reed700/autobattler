using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>Turns any solid <see cref="ISdfShape"/> into a hollow shell of <see cref="Thickness"/> (<c>opOnion</c>).</summary>
public sealed record ShellShape : ISdfShape
{
    public ShellShape(ISdfShape inner, float thickness)
    {
        Inner = inner ?? throw new ArgumentNullException(nameof(inner));
        if (!float.IsFinite(thickness) || thickness < 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(thickness), thickness, "Shell thickness must be finite and non-negative.");
        }

        Thickness = thickness;
        BoundingRadius = inner.BoundingRadius + thickness;
    }

    public ISdfShape Inner { get; }

    public float Thickness { get; }

    public float BoundingRadius { get; }

    public float Distance(Vector3 p) => MathF.Abs(Inner.Distance(p)) - Thickness;

    public ISdfShape MirroredX() => new ShellShape(Inner.MirroredX(), Thickness);
}
