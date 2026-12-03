namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>One RGBA pixel entry inside a <see cref="PfoRgbaLayer"/>.</summary>
public sealed class PfoRgbaPixel
{
    /// <summary>Native pixel X coordinate.</summary>
    public int X { get; init; }

    /// <summary>Native pixel Y coordinate.</summary>
    public int Y { get; init; }

    /// <summary>Color formatted as <c>#RRGGBBAA</c> or <c>#RRGGBB</c>.</summary>
    public string Rgba { get; init; } = "#ffffffff";
}
