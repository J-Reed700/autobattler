namespace PixelForge.Studio.Server.Reviews;

/// <summary>Persisted review state file stored alongside <c>review_manifest.json</c> in a batch inbox folder.</summary>
public sealed class ReviewStateFile
{
    /// <summary>Review state keyed by <c>unitId</c>.</summary>
    public Dictionary<string, UnitReviewState> Units { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}
