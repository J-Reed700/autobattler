namespace PixelForge.Studio.Server.Reviews;

/// <summary>Human reviewer's decision, note, and vector annotations for one unit in a batch.</summary>
public sealed class UnitReviewState
{
    /// <summary>Review decision (<c>pending</c>, <c>approved</c>, <c>needs_fix</c>, <c>redesign</c>).</summary>
    public string Decision { get; init; } = "pending";

    /// <summary>Overall reviewer note for this unit.</summary>
    public string OverallNote { get; init; } = string.Empty;

    /// <summary>Optional repo-relative <c>.pfo.json</c> override file created or edited during review.</summary>
    public string? OverrideFile { get; init; }

    /// <summary>ISO-8601 UTC timestamp of the last edit.</summary>
    public string UpdatedAt { get; init; } = string.Empty;

    /// <summary>Vector markup annotations drawn on this unit.</summary>
    public List<ReviewAnnotation> Annotations { get; init; } = [];
}
