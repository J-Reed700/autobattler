using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>Turns any solid <see cref="ISdfShape"/> into a hollow shell of <see cref="Thickness"/> (<c>opOnion</c>).</summary>
public sealed record ShellShape(ISdfShape Inner, float Thickness) : ISdfShape
{
    public float BoundingRadius { get; } = (Inner ?? throw new ArgumentNullException(nameof(Inner))).BoundingRadius + MathF.Max(0f, Thickness);

    public float Distance(Vector3 p) => MathF.Abs(Inner.Distance(p)) - MathF.Max(0f, Thickness);

    public ISdfShape MirroredX() => new ShellShape(Inner.MirroredX(), Thickness);
}
