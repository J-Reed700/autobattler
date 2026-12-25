using System.Collections.Frozen;
using System.Collections.Immutable;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Selection;

namespace AstralBreach.Gate.Running;

/// <summary>
/// Runs a plan's steps as early as their builds allow without letting a build overwrite output another step reads.
/// It restores once, then per configuration holds that configuration's build-output lock while building its targets
/// one after another in catalog order, waits for all builds in the configuration to end before starting any test or
/// Godot step in that configuration, and releases the lock once all steps in that configuration have finished.
/// Slots are always taken in one order (build output, Godot, job), so two runs never wait on each other in a circle.
/// </summary>
internal sealed class Scheduler(IStepExecutor executor, LogFolder logs, RunSlots slots)
{
    public async Task<ImmutableArray<StepResult>> RunAsync(ImmutableArray<StepToRun> steps, Action<StepResult> finished, CancellationToken cancellation)
    {
        ArgumentNullException.ThrowIfNull(finished);
        if (steps.IsEmpty)
        {
            return [];
        }

        Task<CommandRun> restore = RestoreAsync(cancellation);
        IEnumerable<Task<ImmutableArray<StepResult>>> configurations = steps
            .GroupBy(step => step.Step.Action.Build.Configuration, StringComparer.Ordinal)
            .Select(group => RunConfigurationAsync(group.Key, [.. group], restore, finished, cancellation));
        Dictionary<StepId, StepResult> byId = (await Task.WhenAll(configurations).ConfigureAwait(false))
            .SelectMany(static group => group)
            .ToDictionary(static result => result.Planned.Step.Id);
        return [.. steps.Select(step => byId[step.Step.Id])];
    }

    /// <summary>The restore writes every project's restore output, so it holds every build-output lock of this checkout.</summary>
    private async Task<CommandRun> RestoreAsync(CancellationToken cancellation)
    {
        string log = logs.For("restore");
        IEnumerable<SlotPool> pools = [.. BuildConfigurations.All.Select(slots.BuildOutput), slots.Jobs];
        using HeldSlots held = await HeldSlots.AcquireAsync(pools, cancellation).ConfigureAwait(false);
        return new CommandRun(await executor.RestoreAsync(log, cancellation).ConfigureAwait(false), log);
    }

    private async Task<ImmutableArray<StepResult>> RunConfigurationAsync(
        string configuration, ImmutableArray<StepToRun> steps, Task<CommandRun> restore, Action<StepResult> finished, CancellationToken cancellation)
    {
        CommandRun restored;
        Slot output;
        try
        {
            restored = await restore.ConfigureAwait(false);
            if (!restored.Result.Succeeded)
            {
                return FinishAll(steps, new StepFailed("the restore failed", restored.Log), finished);
            }

            output = await slots.BuildOutput(configuration).AcquireAsync(cancellation).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            return FinishAll(steps, new StepCancelled(), finished);
        }

        using Slot heldOutput = output;
        (FrozenDictionary<BuildTarget, Task<CommandRun>> builds, Task allBuildsDone) = StartBuilds(
            steps.Select(step => step.Step.Action.Build).Distinct(), cancellation);
        StepResult[] results = await Task.WhenAll(steps.Select(step => RunStepAsync(step, builds[step.Step.Action.Build], allBuildsDone, finished, cancellation)))
            .ConfigureAwait(false);
        return [.. results];
    }

    private static ImmutableArray<StepResult> FinishAll(ImmutableArray<StepToRun> steps, StepOutcome outcome, Action<StepResult> finished)
    {
        var results = new StepResult[steps.Length];
        for (int i = 0; i < steps.Length; i++)
        {
            var result = new StepResult(steps[i], outcome);
            finished(result);
            results[i] = result;
        }

        return [.. results];
    }

    private (FrozenDictionary<BuildTarget, Task<CommandRun>> Builds, Task AllDone) StartBuilds(
        IEnumerable<BuildTarget> targets, CancellationToken cancellation)
    {
        var builds = new Dictionary<BuildTarget, Task<CommandRun>>();
        Task previous = Task.CompletedTask;
        foreach (BuildTarget target in targets)
        {
            Task<CommandRun> build = BuildAfterAsync(previous, target, cancellation);
            builds.Add(target, build);
            previous = build;
        }

        return (builds.ToFrozenDictionary(), WaitQuietlyAsync(previous));
    }

    /// <summary>Builds once the build before it in its configuration has ended, however it ended. Caller holds the build-output lock.</summary>
    private async Task<CommandRun> BuildAfterAsync(Task previous, BuildTarget target, CancellationToken cancellation)
    {
        await WaitQuietlyAsync(previous).ConfigureAwait(false);
        string log = logs.For($"build-{Path.GetFileNameWithoutExtension(target.Project)}-{target.Configuration}");
        using HeldSlots held = await HeldSlots.AcquireAsync([slots.Jobs], cancellation).ConfigureAwait(false);
        return new CommandRun(await executor.BuildAsync(target, log, cancellation).ConfigureAwait(false), log);
    }

    private static Task WaitQuietlyAsync(Task task) =>
        task.ContinueWith(static _ => { }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);

    private async Task<StepResult> RunStepAsync(
        StepToRun step, Task<CommandRun> build, Task allBuildsDone, Action<StepResult> finished, CancellationToken cancellation)
    {
        StepOutcome outcome;
        try
        {
            outcome = await OutcomeAsync(step.Step, build, allBuildsDone, cancellation).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            outcome = new StepCancelled();
        }

        var result = new StepResult(step, outcome);
        finished(result);
        return result;
    }

    private async Task<StepOutcome> OutcomeAsync(Step step, Task<CommandRun> buildTask, Task allBuildsDone, CancellationToken cancellation)
    {
        CommandRun build = await buildTask.ConfigureAwait(false);
        if (!build.Result.Succeeded)
        {
            return new StepFailed($"the build of {step.Action.Build} failed", build.Log);
        }

        if (step.Action is BuildCheck)
        {
            return new StepPassed(build.Result.Took, build.Log);
        }

        await allBuildsDone.ConfigureAwait(false);
        string log = logs.For(step.Id.Value);
        CommandRun run = step.Action switch
        {
            TestRun test => await HoldingAsync([slots.Jobs], () => executor.TestAsync(test.Build, log, cancellation), log, cancellation).ConfigureAwait(false),
            GodotScript script => await HoldingAsync([slots.Godot, slots.Jobs], () => executor.PlayAsync(script, log, cancellation), log, cancellation)
                .ConfigureAwait(false),
            StepAction other => throw new InvalidOperationException($"No way to run {other.Describe()}."),
        };
        return run.Result.Succeeded
            ? new StepPassed(run.Result.Took, run.Log)
            : new StepFailed($"exit code {run.Result.ExitCode}", run.Log);
    }

    private static async Task<CommandRun> HoldingAsync(IEnumerable<SlotPool> pools, Func<Task<ProcessResult>> start, string log, CancellationToken cancellation)
    {
        using HeldSlots held = await HeldSlots.AcquireAsync(pools, cancellation).ConfigureAwait(false);
        return new CommandRun(await start().ConfigureAwait(false), log);
    }
}
