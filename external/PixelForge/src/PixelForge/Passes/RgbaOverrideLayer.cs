using System.Collections.Immutable;

namespace PixelForge.Passes;

/// <summary>An ordered sparse RGBA paint layer composited after <see cref="ToneResolver"/>.</summary>
public sealed record RgbaOverrideLayer(
    string Id,
    string Name,
    bool Visible,
    bool Locked,
    float Opacity,
    RgbaBlendMode BlendMode,
    ImmutableArray<RgbaOverridePixel> Pixels);
