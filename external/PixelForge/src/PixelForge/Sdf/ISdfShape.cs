using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>A signed distance field in the shape's local space, centred on its origin.</summary>
public interface ISdfShape
{
    /// <summary>The radius of a sphere around the local origin that encloses the whole surface; used to skip far shapes cheaply.</summary>
    float BoundingRadius { get; }

    /// <summary>Signed distance (or a conservative under-estimate of it) from <paramref name="p"/> to the surface.</summary>
    float Distance(Vector3 p);

    /// <summary>Returns this shape reflected across the local YZ plane (override when asymmetric in local X).</summary>
    ISdfShape MirroredX() => this;
}
