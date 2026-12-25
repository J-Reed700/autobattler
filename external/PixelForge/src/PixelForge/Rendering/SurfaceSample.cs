using System.Numerics;
using PixelForge.Sdf;

namespace PixelForge.Rendering;

/// <summary>Geometric and material data captured at a raymarch surface hit.</summary>
public readonly record struct SurfaceSample(
    Vector3 Position,
    Vector3 Normal,
    MaterialSlot Material,
    int GroupId = 0,
    int ToneBias = 0);
