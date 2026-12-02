namespace PixelForge.Studio.Server.Reviews;

/// <summary>Lint summary attached to a <see cref="ReviewManifestItem"/>.</summary>
public sealed class ReviewLintInfo
{
    /// <summary>Total lint flag count.</summary>
    public int FlagCount { get; init; }

    /// <summary>Textual lint flag descriptions.</summary>
    public List<string> Flags { get; init; } = [];

    /// <summary>Silhouette pixel counts per tier.</summary>
    public Dictionary<string, int> AreaPx { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Outline growth percentages between tiers.</summary>
    public Dictionary<string, float> OutlineGrowthPct { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}
