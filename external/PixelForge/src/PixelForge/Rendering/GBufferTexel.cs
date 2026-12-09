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
    Vector3 Position,
    Vector3 Normal,
    MaterialSlot Material,
    float Occlusion,
    float Shadow,
    int GroupId = 0,
    int ToneBias = 0)
{
    public static GBufferTexel Miss => default;
}
