using System.Collections.Immutable;
using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>Collects parts for an <see cref="SdfModel"/>, with helpers for the symmetric pairs bodies are full of.</summary>
public sealed class ModelBuilder
{
    private readonly ImmutableArray<SdfPart>.Builder _parts = ImmutableArray.CreateBuilder<SdfPart>();
    private int _nextGroupId = 1;

    public int Count => _parts.Count;

    /// <summary>Allocates a distinct part-group identifier for crisp interior edge separation.</summary>
    public int AllocateGroupId() => _nextGroupId++;

    public ModelBuilder Add(SdfPart part)
    {
        ArgumentNullException.ThrowIfNull(part);
        _parts.Add(part);
        return this;
    }

    public ModelBuilder Add(ISdfShape shape, Vector3 position, MaterialSlot material, float blend = 0f) =>
        Add(new SdfPart(shape, position, Quaternion.Identity, material, blend));

    public ModelBuilder Add(ISdfShape shape, Vector3 position, Quaternion rotation, MaterialSlot material, float blend = 0f) =>
        Add(new SdfPart(shape, position, rotation, material, blend));

    /// <summary>Adds the part and its mirror image across X.</summary>
    public ModelBuilder AddPair(SdfPart part)
    {
        ArgumentNullException.ThrowIfNull(part);
        _parts.Add(part);
        _parts.Add(part.MirroredX());
        return this;
    }

    public ModelBuilder Carve(ISdfShape shape, Vector3 position, Quaternion rotation, float blend = 0f) =>
        Add(new SdfPart(shape, position, rotation, MaterialSlot.None, blend, PartOperation.Subtract));

    public ModelBuilder Intersect(ISdfShape shape, Vector3 position, Quaternion rotation, float blend = 0f) =>
        Add(new SdfPart(shape, position, rotation, MaterialSlot.None, blend, PartOperation.Intersect));

    public SdfModel Build() => new(_parts.ToImmutable());
}
