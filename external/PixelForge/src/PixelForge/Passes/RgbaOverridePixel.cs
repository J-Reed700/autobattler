using PixelForge.Imaging;

namespace PixelForge.Passes;

/// <summary>One straight-alpha RGBA pixel override at canvas coordinates (<see cref="X"/>, <see cref="Y"/>).</summary>
public readonly record struct RgbaOverridePixel(int X, int Y, Rgba32 Color);
