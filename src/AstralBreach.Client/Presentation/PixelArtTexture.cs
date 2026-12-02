using PixelForge.Imaging;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Turns a PixelForge canvas into a Godot texture. The canvas is enlarged by a whole-number factor first, so the
/// pixel grid stays crisp even where a control samples the texture with linear filtering.
/// </summary>
internal static class PixelArtTexture
{
    public static ImageTexture From(PixelCanvas canvas, int upscale)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        PixelCanvas scaled = upscale > 1 ? canvas.Upscale(upscale) : canvas;
        Image image = Image.CreateFromData(scaled.Width, scaled.Height, false, Image.Format.Rgba8, scaled.ToRgbaBytes());
        return ImageTexture.CreateFromImage(image);
    }
}
