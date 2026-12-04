namespace PixelForge.Studio.Server.Reviews;

/// <summary>Exported <c>feedback_bundle.json</c> version 1 document for AI agents.</summary>
public sealed class FeedbackBundle
{
    /// <summary>Bundle schema version (currently <c>1</c>).</summary>
    public int SchemaVersion { get; init; } = 1;

    /// <summary>Batch identifier.</summary>
    public string BatchId { get; init; } = string.Empty;

    /// <summary>ISO-8601 UTC export timestamp.</summary>
    public string ReviewedAt { get; init; } = string.Empty;

    /// <summary>Optional source worktree path from the batch manifest.</summary>
    public string? SourceWorktree { get; init; }

    /// <summary>Aggregate decision counts.</summary>
    public FeedbackBundleSummary Summary { get; init; } = new();

    /// <summary>Per-unit feedback entries.</summary>
    public List<FeedbackBundleUnit> Units { get; init; } = [];
}
