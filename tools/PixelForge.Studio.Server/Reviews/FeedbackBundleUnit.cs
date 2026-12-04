namespace PixelForge.Studio.Server.Reviews;

/// <summary>Per-unit feedback record inside an exported <see cref="FeedbackBundle"/>.</summary>
public sealed class FeedbackBundleUnit
{
    /// <summary>Unit identifier.</summary>
    public string UnitId { get; init; } = string.Empty;

    /// <summary>Review decision (<c>pending</c>, <c>approved</c>, <c>needs_fix</c>, <c>redesign</c>).</summary>
    public string Decision { get; init; } = "pending";

    /// <summary>Repo-relative C# design file path.</summary>
    public string? DesignFile { get; init; }

    /// <summary>Overall reviewer note.</summary>
    public string OverallNote { get; init; } = string.Empty;

    /// <summary>Repo-relative path to a saved <c>.pfo.json</c> override file, if any.</summary>
    public string? OverrideFile { get; init; }

    /// <summary>Exported annotations with paths to burned annotated PNGs and 8x crops.</summary>
    public List<FeedbackBundleAnnotation> Annotations { get; init; } = [];
}
