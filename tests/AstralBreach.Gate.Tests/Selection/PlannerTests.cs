using System.Collections.Immutable;
using AstralBreach.Gate.Caching;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Coverage;
using AstralBreach.Gate.Fingerprints;
using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Repository;
using AstralBreach.Gate.Selection;
using AstralBreach.Gate.Tests.Support;

namespace AstralBreach.Gate.Tests.Selection;

public sealed class PlannerTests : IDisposable
{
    private static readonly ImmutableArray<Step> Steps =
    [
        TestSteps.Test("test-domain", "src/Domain/Domain.csproj", new DirectoryInput("src/Domain")),
        TestSteps.Test("test-content", "src/Content/Content.csproj", new DirectoryInput("src/Content"), new DirectoryInput("data")),
        TestSteps.Godot("golden-Board", new DirectoryInput("src"), new DirectoryInput("data")),
    ];

    private readonly DirectoryInfo _cacheDirectory = Directory.CreateTempSubdirectory("astral-gate-planner.");
    private readonly MemorySnapshot _snapshot = MemorySnapshot.Of(("src/Domain/Unit.cs", "unit"), ("src/Content/Loader.cs", "loader"), ("data/units.json", "[]"));

    public void Dispose() => _cacheDirectory.Delete(recursive: true);

    private PassCache Cache() => new(_cacheDirectory.FullName);

    private FingerprintCalculator Fingerprints() => new(_snapshot, new Toolchain("11", () => "4.7.2"), new Fingerprint("gate"));

    private Planner Planner() =>
        new(Steps, new PathClassifier(Steps, [new InertPath(new DirectoryInput("docs"), "prose")], [new DirectoryInput("tools/Gate")]), Fingerprints(), Cache());

    private static ChangeSet Changed(params string[] paths) => new("base", [.. paths.Select(path => new PathChange(path, ChangeKind.Edited))]);

    private static string[] Ids<T>(GatePlan plan)
        where T : PlannedStep => [.. plan.Steps.OfType<T>().Select(step => step.Step.Id.Value)];

    [Fact]
    public void AChangeRunsOnlyTheStepsThatReadIt()
    {
        GatePlan plan = Planner().ForChange(Changed("data/units.json"));

        Assert.Equal(["test-content", "golden-Board"], Ids<StepToRun>(plan));
        Assert.Equal(["test-domain"], Ids<UnaffectedStep>(plan));
    }

    [Fact]
    public void AnInertChangeRunsNothing()
    {
        GatePlan plan = Planner().ForChange(Changed("docs/ARCHITECTURE.md"));

        Assert.Empty(plan.ToRun);
        Assert.Empty(plan.Unmapped);
    }

    [Fact]
    public void AStepThatPassedOnTheSameInputsIsCached()
    {
        Step content = Steps[1];
        Cache().Record(new PassRecord(content.Id, Fingerprints().Of(content, []), DateTimeOffset.Now, TimeSpan.FromSeconds(1), "w", "c"));

        GatePlan plan = Planner().ForChange(Changed("data/units.json"));

        Assert.Equal(["test-content"], Ids<CachedStep>(plan));
        Assert.Equal(["golden-Board"], Ids<StepToRun>(plan));
    }

    [Fact]
    public void AnUnmappedChangeReachesEveryStepAsOneOfItsInputs()
    {
        RecordEveryStep([]);

        GatePlan plan = Planner().ForChange(Changed("src/Domain/Unit.cs", "Makefile"));

        Assert.Equal<string>(["Makefile"], plan.Unmapped);
        Assert.Equal(Steps.Length, plan.ToRun.Length);
        Assert.Equal(["an input changed", "a changed path no step accounts for", "an input changed"], plan.ToRun.Select(step => step.Why));
    }

    [Fact]
    public void APassRecordedWhileAPathWasUnaccountedForCountsOnlyWhileItStillIs()
    {
        RecordEveryStep(["Makefile"]);

        Assert.Equal(Steps.Length, Planner().ForChange(Changed("src/Domain/Unit.cs", "Makefile")).Steps.OfType<CachedStep>().Count());
        Assert.Equal(["test-domain", "golden-Board"], Ids<StepToRun>(Planner().ForChange(Changed("src/Domain/Unit.cs"))));
    }

    [Fact]
    public void AChangeToTheGateReachesEveryStepAndStillNamesUnmappedPaths()
    {
        GatePlan plan = Planner().ForChange(Changed("tools/Gate/Planner.cs", "Makefile"));

        Assert.Equal(Steps.Length, plan.ToRun.Length);
        Assert.All(plan.ToRun, step => Assert.Equal("the gate itself changed", step.Why));
        Assert.Equal<string>(["Makefile"], plan.Unmapped);
    }

    [Fact]
    public void AStepAChangedPathReachesSaysSoWhenTheGateChangedToo() =>
        Assert.Equal(
            ["an input changed", "the gate itself changed", "an input changed"],
            Planner().ForChange(Changed("tools/Gate/Planner.cs", "src/Domain/Unit.cs")).ToRun.Select(step => step.Why));

    [Fact]
    public void AStepThatPassedUnderTheChangedGateIsCached()
    {
        RecordEveryStep([]);

        GatePlan plan = Planner().ForChange(Changed("tools/Gate/Planner.cs"));

        Assert.Empty(plan.ToRun);
        Assert.Equal(Steps.Length, plan.Steps.OfType<CachedStep>().Count());
    }

    [Fact]
    public void ADamagedEntryIsReportedAndItsStepRuns()
    {
        Step domain = Steps[0];
        string entry = Path.Combine(_cacheDirectory.FullName, domain.Id.Value, Fingerprints().Of(domain, []).Value);
        Directory.CreateDirectory(Path.GetDirectoryName(entry)!);
        File.WriteAllText(entry, "torn");

        GatePlan plan = Planner().ForChange(Changed("src/Domain/Unit.cs"));

        Assert.Equal(entry, Assert.Single(plan.Damaged).Path);
        Assert.Contains("test-domain", Ids<StepToRun>(plan));
    }

    [Fact]
    public void AFullRunRunsEveryStepEvenWhenAllPassedBefore()
    {
        RecordEveryStep([]);

        Assert.Equal(Steps.Length, Planner().Full(Changed("src/Domain/Unit.cs")).ToRun.Length);
        Assert.Empty(Planner().ForChange(Changed("src/Domain/Unit.cs", "data/units.json")).ToRun);
    }

    [Fact]
    public void AFullRunNamesUnmappedPathsAndRecordsWithThem()
    {
        GatePlan plan = Planner().Full(Changed("Makefile"));

        Assert.Equal<string>(["Makefile"], plan.Unmapped);
        Assert.All(plan.ToRun, step => Assert.Equal(Fingerprints().Of(step.Step, ["Makefile"]), step.Fingerprint));
    }

    private void RecordEveryStep(ImmutableArray<string> unaccounted)
    {
        foreach (Step step in Steps)
        {
            Cache().Record(new PassRecord(step.Id, Fingerprints().Of(step, unaccounted), DateTimeOffset.Now, TimeSpan.FromSeconds(1), "w", "c"));
        }
    }
}
