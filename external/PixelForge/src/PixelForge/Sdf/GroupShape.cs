using System.Collections.Immutable;
using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>
/// Wraps an isolated <see cref="SdfModel"/> as an <see cref="ISdfShape"/> so boolean subtractions and intersections
/// inside a helmet, hood or shield stay scoped to that sub-assembly without carving into the wearer.
/// </summary>
public sealed record GroupShape : ISdfShape
{
    public GroupShape(SdfModel inner)
    {
        Inner = inner ?? throw new ArgumentNullException(nameof(inner));
        Vector3 min = inner.BoundsMin;
        Vector3 max = inner.BoundsMax;
        float maxRadius = MathF.Max(
            Vector3.Max(Vector3.Abs(min), Vector3.Abs(max)).Length(),
            0.01f);
        BoundingRadius = maxRadius;
    }

    public SdfModel Inner { get; }

    public float BoundingRadius { get; }

    public float Distance(Vector3 p) => Inner.Distance(p);

    public SdfSample SampleLocal(Vector3 p) => Inner.Sample(p);

    public ISdfShape MirroredX()
    {
        var mirrored = ImmutableArray.CreateBuilder<SdfPart>(Inner.Parts.Length);
        for (int i = 0; i < Inner.Parts.Length; i++)
        {
            mirrored.Add(Inner.Parts[i].MirroredX());
        }

        return new GroupShape(new SdfModel(mirrored.MoveToImmutable()));
    }
}
