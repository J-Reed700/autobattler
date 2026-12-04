namespace PixelForge.Studio.Server.Reviews;

/// <summary>Manifest describing a submitted review batch (<c>review_manifest.json</c>).</summary>
public sealed class ReviewManifest
{
    /// <summary>Manifest schema version (currently <c>1</c>).</summary>
    public int SchemaVersion { get; init; } = 1;

    /// <summary>Unique batch identifier.</summary>
    public string BatchId { get; init; } = string.Empty;

    /// <summary>Human-readable title for the review batch.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>ISO-8601 UTC creation timestamp.</summary>
    public string CreatedAt { get; init; } = string.Empty;

    /// <summary>Optional worktree path where the unit changes live.</summary>
    public string? SourceWorktree { get; init; }

    /// <summary>Optional commit SHA associated with the batch.</summary>
    public string? CommitSha { get; init; }

    /// <summary>Submitting agent or author name.</summary>
    public string SubmittedBy { get; init; } = string.Empty;

    /// <summary>Units included in this review batch.</summary>
    public List<ReviewManifestItem> Items { get; init; } = [];
}
