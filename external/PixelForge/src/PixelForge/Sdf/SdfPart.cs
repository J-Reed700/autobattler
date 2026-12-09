using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>
/// One placed shape in a model. <see cref="Blend"/> is the smooth-min radius used to merge it into the parts
/// before it (0 = hard seam, which reads as a separate armour piece; larger = organic fusion).
/// </summary>
public sealed record SdfPart
{
    private readonly Quaternion _rotation;
    private readonly Quaternion _inverse;

    public SdfPart(ISdfShape shape, Vector3 position, Quaternion rotation, MaterialSlot material, float blend = 0f, PartOperation operation = PartOperation.Union)
    {
        Shape = shape ?? throw new ArgumentNullException(nameof(shape));
        Position = position;
        Rotation = rotation;
        Material = material;
        Blend = blend;
        Operation = operation;
    }

    public ISdfShape Shape { get; init; }

    public Vector3 Position { get; init; }

    /// <summary>The part's orientation; setting it (including through <c>with</c>) refreshes the cached inverse.</summary>
    public Quaternion Rotation
    {
        get => _rotation;
        init
        {
            _rotation = Quaternion.Normalize(value);
            _inverse = Quaternion.Conjugate(_rotation);
        }
    }

    public MaterialSlot Material { get; init; }

    public float Blend { get; init; }

    public PartOperation Operation { get; init; }

    /// <summary>Optional logical sub-assembly id; non-zero distinct groups receive crisp interior seam lines.</summary>
    public int GroupId { get; init; }

    /// <summary>Optional procedural surface pattern evaluated in the shape's local space.</summary>
    public SurfacePattern? Pattern { get; init; }

    public float Reach => Shape.BoundingRadius + Blend;

    internal Quaternion InverseRotation => _inverse;

    public Vector3 ToLocal(Vector3 world) => Vector3.Transform(world - Position, _inverse);

    /// <summary>This part reflected through the YZ plane: the other arm, the other pauldron.</summary>
    public SdfPart MirroredX() => this with
    {
        Shape = Shape.MirroredX(),
        Position = Position with { X = -Position.X },
        Rotation = new Quaternion(Rotation.X, -Rotation.Y, -Rotation.Z, Rotation.W),
    };
}
