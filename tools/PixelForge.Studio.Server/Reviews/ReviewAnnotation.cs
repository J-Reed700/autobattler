using PixelForge.Studio.Server.Imaging;

namespace PixelForge.Studio.Server.Reviews;

/// <summary>One vector annotation drawn in native art pixel coordinates during review.</summary>
public sealed class ReviewAnnotation
{
    /// <summary>1-based annotation number within the unit.</summary>
    public int Id { get; init; }

    /// <summary>Target tier (<c>standard</c>, <c>elite</c>, <c>champion</c>, <c>board</c>).</summary>
    public string Tier { get; init; } = "standard";

    /// <summary>Whether the note applies across all tiers.</summary>
    public bool AllTiers { get; init; }

    /// <summary>The size of the annotated tier image.</summary>
    public required CanvasSize CanvasSize { get; init; }

    /// <summary>Vector markup tool (<c>lasso</c>, <c>box</c>, <c>arrow</c>, <c>pin</c>).</summary>
    public string Tool { get; init; } = "box";

    /// <summary>Issue category tag.</summary>
    public string Category { get; init; } = "other";

    /// <summary>Severity (<c>blocker</c>, <c>fix</c>, <c>polish</c>, <c>critical</c>, <c>major</c>).</summary>
    public string Severity { get; init; } = "fix";

    /// <summary>Tight integer bounding box <c>[x, y, w, h]</c> in native pixels.</summary>
    public int[] BboxPx { get; init; } = [0, 0, 16, 16];

    /// <summary>Optional simplified polygon vertices <c>[[x, y], ...]</c> for lasso annotations.</summary>
    public List<int[]>? PolygonPx { get; init; }

    /// <summary>Optional arrow tail <c>[x, y]</c> in native pixels.</summary>
    public int[]? ArrowTailPx { get; init; }

    /// <summary>Optional arrow tip <c>[x, y]</c> in native pixels.</summary>
    public int[]? ArrowTipPx { get; init; }

    /// <summary>Optional pin point <c>[x, y]</c> in native pixels.</summary>
    public int[]? PinPx { get; init; }

    /// <summary>Reviewer's text note explaining the requested change.</summary>
    public string Note { get; init; } = string.Empty;
}
