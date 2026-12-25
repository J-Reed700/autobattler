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
        Image image = BuildImage(canvas, upscale);
        return ImageTexture.CreateFromImage(image);
    }

    /// <summary>Creates a mipmapped GPU texture so downscaled banners, emblems and portraits stay smooth without aliasing.</summary>
    public static ImageTexture Mipmapped(PixelCanvas canvas, int upscale)
    {
        Image image = BuildImage(canvas, upscale);
        image.GenerateMipmaps();
        return ImageTexture.CreateFromImage(image);
    }

    private static Image BuildImage(PixelCanvas canvas, int upscale)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentOutOfRangeException.ThrowIfLessThan(upscale, 1);
        PixelCanvas scaled = upscale > 1 ? canvas.Upscale(upscale) : canvas;
        return Image.CreateFromData(scaled.Width, scaled.Height, false, Image.Format.Rgba8, scaled.ToRgbaBytes());
    }
}
