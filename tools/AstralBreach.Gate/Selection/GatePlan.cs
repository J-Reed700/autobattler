using System.Collections.Immutable;
using AstralBreach.Gate.Caching;

namespace AstralBreach.Gate.Selection;

/// <summary>
/// A run's decision for every step, with what forced it: changed paths nothing accounts for, which every step reads
/// in this run, and cache entries that could not be read.
/// </summary>
internal sealed record GatePlan(ImmutableArray<PlannedStep> Steps, ImmutableArray<string> Unmapped, ImmutableArray<DamagedEntry> Damaged)
{
    public ImmutableArray<StepToRun> ToRun => [.. Steps.OfType<StepToRun>()];
}
