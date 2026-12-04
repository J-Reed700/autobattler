namespace PixelForge.Studio.Server.Rendering;

/// <summary>One face stamp bounding box and dropped ink pixel coordinates.</summary>
public sealed class FaceBoxDto
{
    /// <summary>Top-left X coordinate in native pixels.</summary>
    public int X { get; init; }

    /// <summary>Top-left Y coordinate in native pixels.</summary>
    public int Y { get; init; }

    /// <summary>Stamp width in native pixels.</summary>
    public int W { get; init; }

    /// <summary>Stamp height in native pixels.</summary>
    public int H { get; init; }

    /// <summary>Count of ink pixels that landed on valid head/skin texels.</summary>
    public int Landed { get; init; }

    /// <summary>Total ink pixels defined by the stamp.</summary>
    public int Inks { get; init; }

    /// <summary>Native pixel coordinates <c>[x, y]</c> of dropped ink pixels.</summary>
    public IReadOnlyList<int[]> Dropped { get; init; } = [];
}
