using PixelForge.Imaging;

namespace PixelForge.Passes;

/// <summary>Blending mode used when compositing an <see cref="RgbaOverrideLayer"/> onto a <see cref="PixelCanvas"/>.</summary>
public enum RgbaBlendMode
{
    Normal = 0,
    Multiply = 1,
    Add = 2,
}
