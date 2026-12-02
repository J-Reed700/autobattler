namespace PixelForge.Studio.Server.Reviews;

/// <summary>Aggregate counts in an exported <see cref="FeedbackBundle"/>.</summary>
public sealed class FeedbackBundleSummary
{
    /// <summary>Total units in the batch.</summary>
    public int Total { get; init; }

    /// <summary>Count of approved units.</summary>
    public int Approved { get; init; }

    /// <summary>Count of units marked <c>needs_fix</c>.</summary>
    public int NeedsFix { get; init; }

    /// <summary>Count of units marked <c>redesign</c>.</summary>
    public int Redesign { get; init; }

    /// <summary>Count of units with saved <c>.pfo.json</c> overrides.</summary>
    public int ManualOverrideCount { get; init; }
}
