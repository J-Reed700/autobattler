namespace PixelForge.Rendering;

/// <summary>Empty pixels to leave around a framed subject.</summary>
public sealed record FrameMargins(int Left, int Top, int Right, int Bottom)
{
    public static FrameMargins Uniform(int pixels) => new(pixels, pixels, pixels, pixels);
}
