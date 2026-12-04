namespace PixelForge.Studio.Server.Rendering;

/// <summary>Face mark audit summary for a rendered frame.</summary>
public sealed class FaceCheckDto
{
    /// <summary>Human-readable summary line.</summary>
    public string Raw { get; init; } = string.Empty;

    /// <summary>Total landed ink pixels across all face marks.</summary>
    public int Landed { get; init; }

    /// <summary>Total expected ink pixels across all face marks.</summary>
    public int Inks { get; init; }

    /// <summary>Number of dropped ink pixels.</summary>
    public int DroppedCount { get; init; }

    /// <summary>Whether face landing differs across tiers.</summary>
    public bool TierMismatch { get; init; }

    /// <summary>Bounding boxes of each face stamp placed in this frame.</summary>
    public IReadOnlyList<FaceBoxDto> Boxes { get; init; } = [];
}
