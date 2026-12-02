using PixelForge.Rendering;

namespace AstralBreach.Art.Props.Banners;

/// <summary>
/// A card-art canvas shape and how much breathing room the subject gets inside it. The strip exists for wide,
/// short banners: cropping the 2:1 banner to them would leave only a slice through the middle of the diorama.
/// </summary>
public sealed record CardArtFormat(int Width, int Height, FrameMargins Margins)
{
    public static CardArtFormat Banner { get; } = new(160, 80, new FrameMargins(Left: 34, Top: 6, Right: 34, Bottom: 10));

    public static CardArtFormat Strip { get; } = new(320, 50, new FrameMargins(Left: 118, Top: 4, Right: 118, Bottom: 6));
}
