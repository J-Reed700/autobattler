using System.Globalization;
using AstralBreach.Gate.Caching;
using AstralBreach.Gate.Running;
using AstralBreach.Gate.Selection;

namespace AstralBreach.Gate.Reporting;

/// <summary>
/// Writes a run for a person: one line per step (cached, unaffected, passed with its time, or FAILED with its log),
/// what forced extra work, and the verdict. Steps finish on many threads; each line is one write.
/// </summary>
internal sealed class RunReporter(TextWriter output)
{
    private const int StatusWidth = 11;

    public void Plan(GatePlan plan, string scope, string logFolder)
    {
        ArgumentNullException.ThrowIfNull(plan);
        output.WriteLine($"gate: {scope}; logs in {logFolder}");
        foreach (string path in plan.Unmapped)
        {
            output.WriteLine($"gate: no step claims {path} and it is not listed inert, so every step reads it: add what reads it to DeclaredInputs, or list it in InertPaths");
        }

        foreach (DamagedEntry entry in plan.Damaged)
        {
            output.WriteLine($"gate: damaged cache entry {entry.Path} ({entry.Problem}), so its step runs");
        }

        foreach (PlannedStep step in plan.Steps.Where(step => step is not StepToRun))
        {
            output.WriteLine(Line(step));
        }

        foreach (string why in plan.ToRun.Select(step => step.Why).Distinct(StringComparer.Ordinal))
        {
            output.WriteLine($"gate: {plan.ToRun.Count(step => step.Why == why)} to run: {why}");
        }

        output.WriteLine($"gate: running {plan.ToRun.Length} of {plan.Steps.Length} steps");
    }

    public void Finished(StepResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        output.WriteLine(Line(result));
    }

    public void NotRecorded(IEnumerable<StepResult> moved)
    {
        ArgumentNullException.ThrowIfNull(moved);
        string[] ids = [.. moved.Select(result => result.Planned.Step.Id.Value)];
        if (ids.Length > 0)
        {
            output.WriteLine($"gate: not recorded, since their inputs changed during the run: {string.Join(", ", ids)}");
        }
    }

    /// <summary>The last line: PASS when every step this run executed passed, with how the steps were accounted for.</summary>
    public void Verdict(GatePlan plan, IReadOnlyCollection<StepResult> results, TimeSpan took)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(results);
        int failed = results.Count(result => result.Outcome is not StepPassed);
        string counts = $"{results.Count - failed} passed, {failed} failed or cancelled, {plan.Steps.OfType<CachedStep>().Count()} cached, "
            + $"{plan.Steps.OfType<UnaffectedStep>().Count()} unaffected, in {Duration(took)}";
        output.WriteLine(failed == 0 ? $"gate: PASS ({counts})" : $"gate: FAIL ({counts})");
    }

    private static string Line(PlannedStep step) => step switch
    {
        CachedStep cached => Status("cached", $"{cached.Step.Id} (passed {cached.Pass.Passed.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} in {cached.Pass.Worktree})"),
        UnaffectedStep unaffected => Status("unaffected", unaffected.Step.Id.Value),
        StepToRun toRun => Status("to run", $"{toRun.Step.Id} ({toRun.Why})"),
        _ => throw new InvalidOperationException($"Unknown plan for {step.Step.Id}."),
    };

    private static string Line(StepResult result) => result.Outcome switch
    {
        StepPassed passed => Status("passed", $"{result.Planned.Step.Id} ({Duration(passed.Took)})"),
        StepFailed failed => Status("FAILED", $"{result.Planned.Step.Id} ({failed.Reason}): {failed.Log}"),
        StepCancelled => Status("cancelled", result.Planned.Step.Id.Value),
        _ => throw new InvalidOperationException($"Unknown outcome for {result.Planned.Step.Id}."),
    };

    private static string Status(string status, string detail) => $"  {status.PadRight(StatusWidth)} {detail}";

    private static string Duration(TimeSpan took) =>
        took.TotalMinutes >= 1
            ? string.Create(CultureInfo.InvariantCulture, $"{(int)took.TotalMinutes}:{took.Seconds:00}")
            : string.Create(CultureInfo.InvariantCulture, $"{took.TotalSeconds:F1} s");
}
