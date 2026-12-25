using System.Collections.Immutable;
using AstralBreach.Gate.Caching;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Fingerprints;
using AstralBreach.Gate.Running;
using AstralBreach.Gate.Selection;
using AstralBreach.Gate.Tests.Support;

namespace AstralBreach.Gate.Tests.Running;

public sealed class SchedulerTests : IDisposable
{
    private const string Domain = "src/Domain/Domain.csproj";
    private const string App = "src/App/App.csproj";
    private readonly DirectoryInfo _store = Directory.CreateTempSubdirectory("astral-gate-scheduler.");

    public void Dispose() => _store.Delete(recursive: true);

    private static StepToRun Planned(Step step) => new(step, new Fingerprint(step.Id.Value), "a test");

    private static Step Release(string id, string project) =>
        new(new StepId(id), new TestRun(new BuildTarget(project, "Release")), []);

    private RunSlots Slots(int godotJobs) => new(new GateStore(_store.FullName), new GateLimits(8, godotJobs), "/checkout");

    private async Task<ImmutableArray<StepResult>> RunAsync(FakeExecutor executor, ImmutableArray<Step> steps, int godotJobs, CancellationToken cancellation)
    {
        RunSlots slots = Slots(godotJobs);
        var scheduler = new Scheduler(executor, new LogFolder(_store.FullName), slots);
        return await scheduler.RunAsync([.. steps.Select(Planned)], _ => { }, cancellation);
    }

    private Task<ImmutableArray<StepResult>> RunAsync(FakeExecutor executor, params Step[] steps) =>
        RunAsync(executor, [.. steps], 2, CancellationToken.None);

    [Fact]
    public async Task RestoresOnceThenBuildsEachTargetOnceBeforeItsSteps()
    {
        var executor = new FakeExecutor();

        ImmutableArray<StepResult> results = await RunAsync(
            executor,
            TestSteps.Build("build-app", App),
            TestSteps.Test("test-app", App),
            TestSteps.Test("test-domain", Domain));

        Assert.All(results, result => Assert.IsType<StepPassed>(result.Outcome));
        Assert.Equal("restore", executor.Commands[0]);
        Assert.Equal(1, executor.Commands.Count(command => command == $"build {App} (Debug)"));
        Assert.True(executor.Commands.IndexOf($"build {App} (Debug)") < executor.Commands.IndexOf($"test {App} (Debug)"));
    }

    [Fact]
    public async Task BuildsOfOneConfigurationRunOneAtATimeInCatalogOrder()
    {
        var executor = new FakeExecutor();

        await RunAsync(executor, TestSteps.Test("test-app", App), TestSteps.Test("test-domain", Domain), Release("arch-Release", App));

        Assert.Equal(1, executor.PeakOf("build Debug"));
        ImmutableArray<string> debugBuilds = [.. executor.Commands.Where(command => command.EndsWith("(Debug)", StringComparison.Ordinal) && command.StartsWith("build", StringComparison.Ordinal))];
        Assert.Equal<string>([$"build {App} (Debug)", $"build {Domain} (Debug)"], debugBuilds);
    }

    [Fact]
    public async Task ABuildHoldsItsConfigurationsBuildOutputLock()
    {
        var unlocked = new List<BuildTarget>();
        int heldCount = 0;
        var executor = new FakeExecutor
        {
            OnBuild = async target =>
            {
                using var brief = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));
                try
                {
                    using Slot taken = await Slots(2).BuildOutput(target.Configuration).AcquireAsync(brief.Token);
                    unlocked.Add(target);
                }
                catch (OperationCanceledException)
                {
                    Interlocked.Increment(ref heldCount);
                }
            },
        };

        await RunAsync(executor, TestSteps.Test("test-app", App), Release("arch-Release", App));

        Assert.Empty(unlocked);
        Assert.Equal(2, heldCount);
    }

    [Fact]
    public async Task AllBuildsInAConfigurationFinishBeforeItsTestsStartAndLockStaysHeld()
    {
        var unlocked = new List<BuildTarget>();
        int heldDuringTests = 0;
        var executor = new FakeExecutor
        {
            OnTest = async target =>
            {
                using var brief = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));
                try
                {
                    using Slot taken = await Slots(2).BuildOutput(target.Configuration).AcquireAsync(brief.Token);
                    unlocked.Add(target);
                }
                catch (OperationCanceledException)
                {
                    Interlocked.Increment(ref heldDuringTests);
                }
            },
        };

        await RunAsync(executor, TestSteps.Test("test-app", App), TestSteps.Test("test-domain", Domain));

        Assert.Empty(unlocked);
        Assert.Equal(2, heldDuringTests);
        int lastBuild = Math.Max(
            executor.Commands.IndexOf($"build {App} (Debug)"),
            executor.Commands.IndexOf($"build {Domain} (Debug)"));
        int firstTest = Math.Min(
            executor.Commands.IndexOf($"test {App} (Debug)"),
            executor.Commands.IndexOf($"test {Domain} (Debug)"));
        Assert.True(lastBuild < firstTest, $"Expected all builds before first test: {string.Join(", ", executor.Commands)}");
    }

    [Fact]
    public async Task AFailedBuildFailsTheStepsOnItAndNoOthers()
    {
        var executor = new FakeExecutor($"build {App} (Debug)");

        ImmutableArray<StepResult> results = await RunAsync(executor, TestSteps.Test("test-app", App), TestSteps.Test("test-domain", Domain));

        StepFailed failed = Assert.IsType<StepFailed>(results[0].Outcome);
        Assert.Contains("build", failed.Reason, StringComparison.Ordinal);
        Assert.IsType<StepPassed>(results[1].Outcome);
        Assert.DoesNotContain($"test {App} (Debug)", executor.Commands);
    }

    [Fact]
    public async Task AFailedRestoreFailsEveryStepAndBuildsNothing()
    {
        var executor = new FakeExecutor("restore");

        ImmutableArray<StepResult> results = await RunAsync(executor, TestSteps.Test("test-app", App), TestSteps.Godot("golden-Board"));

        Assert.All(results, result => Assert.Equal("the restore failed", Assert.IsType<StepFailed>(result.Outcome).Reason));
        Assert.Equal<string>(["restore"], executor.Commands);
    }

    [Fact]
    public async Task AFailingTestFailsItsStepAlone()
    {
        var executor = new FakeExecutor($"test {Domain} (Debug)");

        ImmutableArray<StepResult> results = await RunAsync(executor, TestSteps.Test("test-domain", Domain), TestSteps.Build("build-app", App));

        Assert.IsType<StepFailed>(results[0].Outcome);
        Assert.IsType<StepPassed>(results[1].Outcome);
    }

    [Fact]
    public async Task GodotRunsNeverExceedTheirSlots()
    {
        var executor = new FakeExecutor();

        ImmutableArray<StepResult> results = await RunAsync(executor, [.. Enumerable.Range(0, 6).Select(index => TestSteps.Godot($"golden-Scene{index}"))], 2, CancellationToken.None);

        Assert.All(results, result => Assert.IsType<StepPassed>(result.Outcome));
        Assert.InRange(executor.PeakOf("godot"), 1, 2);
    }

    [Fact]
    public async Task ACancelledRunCancelsItsSteps()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        ImmutableArray<StepResult> results = await RunAsync(new FakeExecutor(), [TestSteps.Test("test-app", App)], 2, cancellation.Token);

        Assert.IsType<StepCancelled>(Assert.Single(results).Outcome);
    }
}
