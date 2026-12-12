using System.Collections.Immutable;
using System.Diagnostics;
using AstralBreach.Gate.Caching;
using AstralBreach.Gate.Fingerprints;
using AstralBreach.Gate.Repository;
using AstralBreach.Gate.Reporting;
using AstralBreach.Gate.Running;
using AstralBreach.Gate.Selection;

namespace AstralBreach.Gate.Commands;

/// <summary>Plans a run, executes it and keeps the passes it may keep (<see cref="PassRecorder"/>).</summary>
internal sealed class RunCommand(Workspace workspace, GateTools tools, TextWriter output)
{
    private readonly Toolchain _toolchain = Toolchain.Probe(tools, workspace.Layout.Root);
    private readonly PassCache _cache = new(workspace.Store.Passes);
    private readonly RunReporter _reporter = new(output);

    public Task<int> ForChangeAsync(CancellationToken cancellation)
    {
        ChangeSet changes = ChangeSet.Of(workspace.Git);
        string scope = $"{changes.Changes.Length} changed paths since {changes.BaseCommit[..12]} on {ChangeSet.Trunk}";
        return ExecuteAsync(Planner().ForChange(changes), scope, cancellation);
    }

    public Task<int> FullAsync(CancellationToken cancellation) =>
        ExecuteAsync(Planner().Full(ChangeSet.Of(workspace.Git)), "every step (--full)", cancellation);

    private Planner Planner() =>
        new(workspace.Steps, workspace.Classifier(), Calculator(workspace.Snapshot), _cache);

    private FingerprintCalculator Calculator(RepositorySnapshot snapshot) => new(snapshot, _toolchain, GateSource.Hash(snapshot));

    private async Task<int> ExecuteAsync(GatePlan plan, string scope, CancellationToken cancellation)
    {
        LogFolder logs = LogFolder.Create();
        _reporter.Plan(plan, scope, logs.Path);
        var clock = Stopwatch.StartNew();
        string root = workspace.Layout.Root;
        var scheduler = new Scheduler(new CommandExecutor(new CommandLines(root, tools)), logs, new RunSlots(workspace.Store, GateLimits.FromEnvironment(), root));
        ImmutableArray<StepResult> results = await scheduler.RunAsync(plan.ToRun, _reporter.Finished, cancellation).ConfigureAwait(false);
        Record([.. results.Where(result => result.Outcome is StepPassed)], plan.Unmapped);
        _reporter.Verdict(plan, results, clock.Elapsed);
        return results.All(result => result.Outcome is StepPassed) ? ExitCodes.Passed : ExitCodes.Failed;
    }

    private void Record(ImmutableArray<StepResult> passed, ImmutableArray<string> unaccounted)
    {
        if (passed.IsEmpty)
        {
            return;
        }

        new PassRecorder(_cache, _reporter, workspace.Layout.Root)
            .Record(passed, Calculator(WorkingTreeSnapshot.Load(workspace.Git)), unaccounted, workspace.Git.Run("rev-parse", "HEAD").Trim());
    }
}
