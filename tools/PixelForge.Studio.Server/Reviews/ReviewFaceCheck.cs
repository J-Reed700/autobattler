namespace PixelForge.Studio.Server.Reviews;

/// <summary>Face check metadata attached to a <see cref="ReviewManifestItem"/>.</summary>
public sealed class ReviewFaceCheck
{
    /// <summary>Raw <c>facecheck</c> line output.</summary>
    public string Raw { get; init; } = string.Empty;

    /// <summary>Number of dropped ink pixels.</summary>
    public int DroppedCount { get; init; }

    /// <summary>Whether tiers disagree on landed pixel counts.</summary>
    public bool TierMismatch { get; init; }
}
