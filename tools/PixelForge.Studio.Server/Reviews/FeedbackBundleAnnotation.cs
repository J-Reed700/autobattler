using PixelForge.Studio.Server.Imaging;

namespace PixelForge.Studio.Server.Reviews;

/// <summary>Exported annotation entry inside a <see cref="FeedbackBundleUnit"/>.</summary>
public sealed class FeedbackBundleAnnotation
{
    /// <summary>1-based annotation number.</summary>
    public int Id { get; init; }

    /// <summary>Target tier name.</summary>
    public string Tier { get; init; } = "standard";

    /// <summary>Whether the note applies across all tiers.</summary>
    public bool AllTiers { get; init; }

    /// <summary>The size of the annotated tier image.</summary>
    public required CanvasSize CanvasSize { get; init; }

    /// <summary>Vector tool used (<c>lasso</c>, <c>box</c>, <c>arrow</c>, <c>pin</c>).</summary>
    public string Tool { get; init; } = "box";

    /// <summary>Issue category.</summary>
    public string Category { get; init; } = "other";

    /// <summary>Severity level.</summary>
    public string Severity { get; init; } = "fix";

    /// <summary>Native pixel bounding box <c>[x, y, w, h]</c>.</summary>
    public int[] BboxPx { get; init; } = [];

    /// <summary>Normalized <c>[x, y, w, h]</c> coordinates in <c>[0, 1]</c>.</summary>
    public float[] NormalizedBbox { get; init; } = [];

    /// <summary>Optional polygon points in native pixels.</summary>
    public List<int[]>? PolygonPx { get; init; }

    /// <summary>Optional arrow tail in native pixels.</summary>
    public int[]? ArrowTailPx { get; init; }

    /// <summary>Optional arrow tip in native pixels.</summary>
    public int[]? ArrowTipPx { get; init; }

    /// <summary>Optional pin coordinate in native pixels.</summary>
    public int[]? PinPx { get; init; }

    /// <summary>Reviewer note.</summary>
    public string Note { get; init; } = string.Empty;

    /// <summary>Repo-relative path to the 4x annotated PNG containing this callout.</summary>
    public string? AnnotatedImage { get; init; }

    /// <summary>Repo-relative path to the 8x padded crop PNG centered on this annotation.</summary>
    public string? CropImage { get; init; }
}
