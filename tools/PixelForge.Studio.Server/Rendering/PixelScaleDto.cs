namespace PixelForge.Studio.Server.Rendering;

/// <summary>Pixel density metrics for a rendered frame.</summary>
public sealed class PixelScaleDto
{
    /// <summary>World-space meters per output pixel.</summary>
    public float PixelWorldSize { get; init; }

    /// <summary>Output pixels per world meter.</summary>
    public float PixelsPerMeter { get; init; }
}
