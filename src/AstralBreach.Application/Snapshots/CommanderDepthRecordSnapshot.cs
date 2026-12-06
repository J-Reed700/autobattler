namespace AstralBreach.Application.Snapshots;

/// <summary>A commander's highest cleared Breach Depth and full ascending list of cleared depths.</summary>
public sealed record CommanderDepthRecordSnapshot(
    int? HighestCleared,
    IReadOnlyList<int> ClearedDepths);
