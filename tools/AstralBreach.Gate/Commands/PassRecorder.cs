using System.Collections.Immutable;
using AstralBreach.Gate.Caching;
using AstralBreach.Gate.Fingerprints;
using AstralBreach.Gate.Reporting;
using AstralBreach.Gate.Running;

namespace AstralBreach.Gate.Commands;

/// <summary>
/// Keeps the passes a run may keep. A pass is recorded only if its step's inputs, read again once the run is over,
/// are still the ones it ran on: an edit made while the gate ran must not ride on its pass. The rest are reported.
/// </summary>
internal sealed class PassRecorder(PassCache cache, RunReporter reporter, string worktree)
{
    /// <summary>
    /// Records each of <paramref name="passed"/> whose fingerprint <paramref name="after"/> still gives, reading the
    /// same <paramref name="unaccounted"/> paths it was planned with, as a pass at <paramref name="commit"/>.
    /// </summary>
    public void Record(ImmutableArray<StepResult> passed, FingerprintCalculator after, ImmutableArray<string> unaccounted, string commit)
    {
        ArgumentNullException.ThrowIfNull(after);
        ImmutableArray<StepResult> unmoved = [.. passed.Where(result => after.Of(result.Planned.Step, unaccounted) == result.Planned.Fingerprint)];
        foreach (StepResult result in unmoved)
        {
            TimeSpan took = result.Outcome is StepPassed pass
                ? pass.Took
                : throw new InvalidOperationException($"{result.Planned.Step.Id} did not pass, so it has no pass to record.");
            cache.Record(new PassRecord(result.Planned.Step.Id, result.Planned.Fingerprint, DateTimeOffset.Now, took, worktree, commit));
        }

        reporter.NotRecorded(passed.Except(unmoved));
    }
}
