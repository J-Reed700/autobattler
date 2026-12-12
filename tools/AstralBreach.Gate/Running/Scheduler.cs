using System.Collections.Frozen;
using System.Collections.Immutable;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Selection;

namespace AstralBreach.Gate.Running;

/// <summary>
/// Runs a plan's steps as early as their builds allow. It restores once, then builds each project and configuration
/// a step needs once: builds in one configuration one after another in catalog order, since they share referenced
/// projects' output, and the configurations side by side. Each step starts the moment its build is done, holding a
/// job slot, and a Godot slot first if it plays Godot. Slots are always taken in one order (build output, Godot,
/// job), so two runs never wait on each other in a circle.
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
        FrozenDictionary<BuildTarget, Task<CommandRun>> builds = StartBuilds(restore, steps.Select(step => step.Step.Action.Build).Distinct(), cancellation);
        StepResult[] results = await Task.WhenAll(steps.Select(step => RunStepAsync(step, restore, builds[step.Step.Action.Build], finished, cancellation)))
            .ConfigureAwait(false);
        return [.. results];
    }

    /// <summary>The restore writes every project's restore output, so it holds every build-output lock of this checkout.</summary>
    private async Task<CommandRun> RestoreAsync(CancellationToken cancellation)
    {
        string log = logs.For("restore");
        IEnumerable<SlotPool> pools = [.. BuildConfigurations.All.Select(slots.BuildOutput), slots.Jobs];
        using HeldSlots held = await HeldSlots.AcquireAsync(pools, cancellation).ConfigureAwait(false);
        return new CommandRun(await executor.RestoreAsync(log, cancellation).ConfigureAwait(false), log);
    }

    private FrozenDictionary<BuildTarget, Task<CommandRun>> StartBuilds(Task<CommandRun> restore, IEnumerable<BuildTarget> targets, CancellationToken cancellation)
    {
        var builds = new Dictionary<BuildTarget, Task<CommandRun>>();
        foreach (IGrouping<string, BuildTarget> configuration in targets.GroupBy(target => target.Configuration, StringComparer.Ordinal))
        {
            Task previous = restore;
            foreach (BuildTarget target in configuration)
            {
                Task<CommandRun> build = BuildAfterAsync(previous, restore, target, cancellation);
                builds.Add(target, build);
                previous = build;
            }
        }

        return builds.ToFrozenDictionary();
    }

    /// <summary>Builds once the build before it in its configuration has ended, however it ended, and the restore succeeded.</summary>
    private async Task<CommandRun> BuildAfterAsync(Task previous, Task<CommandRun> restore, BuildTarget target, CancellationToken cancellation)
    {
        await previous.ContinueWith(_ => { }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).ConfigureAwait(false);
        CommandRun restored = await restore.ConfigureAwait(false);
        if (!restored.Result.Succeeded)
        {
            return restored;
        }

        string log = logs.For($"build-{Path.GetFileNameWithoutExtension(target.Project)}-{target.Configuration}");
        using HeldSlots held = await HeldSlots.AcquireAsync([slots.BuildOutput(target.Configuration), slots.Jobs], cancellation).ConfigureAwait(false);
        return new CommandRun(await executor.BuildAsync(target, log, cancellation).ConfigureAwait(false), log);
    }

    private async Task<StepResult> RunStepAsync(
        StepToRun step, Task<CommandRun> restore, Task<CommandRun> build, Action<StepResult> finished, CancellationToken cancellation)
    {
        StepOutcome outcome;
        try
        {
            outcome = await OutcomeAsync(step.Step, restore, build, cancellation).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            outcome = new StepCancelled();
        }

        var result = new StepResult(step, outcome);
        finished(result);
        return result;
    }

    private async Task<StepOutcome> OutcomeAsync(Step step, Task<CommandRun> restore, Task<CommandRun> buildTask, CancellationToken cancellation)
    {
        CommandRun restored = await restore.ConfigureAwait(false);
        if (!restored.Result.Succeeded)
        {
            return new StepFailed("the restore failed", restored.Log);
        }

        CommandRun build = await buildTask.ConfigureAwait(false);
        if (!build.Result.Succeeded)
        {
            return new StepFailed($"the build of {step.Action.Build} failed", build.Log);
        }

        string log = logs.For(step.Id.Value);
        CommandRun run = step.Action switch
        {
            BuildCheck => build,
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
