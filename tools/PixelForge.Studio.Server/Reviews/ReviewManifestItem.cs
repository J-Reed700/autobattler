namespace PixelForge.Studio.Server.Reviews;

/// <summary>One unit entry inside a <see cref="ReviewManifest"/>.</summary>
public sealed class ReviewManifestItem
{
    /// <summary>Unit identifier.</summary>
    public string UnitId { get; init; } = string.Empty;

    /// <summary>UnitForge spec string.</summary>
    public string Spec { get; init; } = string.Empty;

    /// <summary>Repo-relative C# design file path.</summary>
    public string? DesignFile { get; init; }

    /// <summary>Notes provided by the submitting agent.</summary>
    public string? AgentNotes { get; init; }

    /// <summary>Batch-relative paths to rendered PNGs keyed by tier (<c>standard</c>, <c>elite</c>, <c>champion</c>, <c>board</c>, <c>cutout</c>).</summary>
    public Dictionary<string, string> Renders { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Optional batch-relative paths to previous-round PNGs keyed by tier.</summary>
    public Dictionary<string, string>? Before { get; init; }

    /// <summary>Optional face check summary from the submitting pipeline.</summary>
    public ReviewFaceCheck? FaceCheck { get; init; }

    /// <summary>Optional lint summary from the submitting pipeline.</summary>
    public ReviewLintInfo? Lint { get; init; }

    /// <summary>Current persisted review state merged when serving batch details.</summary>
    public UnitReviewState? ReviewState { get; set; }
}
