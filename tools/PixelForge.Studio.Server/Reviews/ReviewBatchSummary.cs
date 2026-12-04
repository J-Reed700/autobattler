namespace PixelForge.Studio.Server.Reviews;

/// <summary>Summary of one review batch in <c>art/unitforge/reviews/inbox/</c>.</summary>
public sealed class ReviewBatchSummary
{
    /// <summary>Batch identifier.</summary>
    public string BatchId { get; init; } = string.Empty;

    /// <summary>Human-readable batch title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>ISO-8601 UTC timestamp when the batch was created.</summary>
    public string CreatedAt { get; init; } = string.Empty;

    /// <summary>Agent or user who submitted the batch.</summary>
    public string SubmittedBy { get; init; } = string.Empty;

    /// <summary>Total number of units in the batch.</summary>
    public int Total { get; init; }

    /// <summary>Units still awaiting review.</summary>
    public int Pending { get; init; }

    /// <summary>Units marked approved.</summary>
    public int Approved { get; init; }

    /// <summary>Units marked as needing fixes.</summary>
    public int NeedsFix { get; init; }

    /// <summary>Units marked for redesign.</summary>
    public int Redesign { get; init; }
}
