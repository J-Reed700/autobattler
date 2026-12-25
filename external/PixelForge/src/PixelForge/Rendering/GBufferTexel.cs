using System.Numerics;
using PixelForge.Sdf;

namespace PixelForge.Rendering;

/// <summary>
/// What the raymarcher learned about one pixel: whether it hit, how far, the surface normal, material,
/// logical part group id, pattern tone bias, and the two lighting terms that need the SDF itself.
/// </summary>
public readonly record struct GBufferTexel(
    bool Hit,
    float Depth,
    SurfaceSample Surface,
    TexelLighting Lighting)
{
    public Vector3 Position => Surface.Position;

    public Vector3 Normal => Surface.Normal;

    public MaterialSlot Material => Surface.Material;

    public float Occlusion => Lighting.Occlusion;

    public float Shadow => Lighting.Shadow;

    public int GroupId => Surface.GroupId;

    public int ToneBias => Surface.ToneBias;

    public static GBufferTexel Miss => default;
}
