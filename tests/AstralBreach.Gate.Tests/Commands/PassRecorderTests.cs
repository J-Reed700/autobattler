using System.Collections.Immutable;
using AstralBreach.Gate.Caching;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Commands;
using AstralBreach.Gate.Fingerprints;
using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Reporting;
using AstralBreach.Gate.Repository;
using AstralBreach.Gate.Running;
using AstralBreach.Gate.Selection;
using AstralBreach.Gate.Tests.Support;

namespace AstralBreach.Gate.Tests.Commands;

public sealed class PassRecorderTests : IDisposable
{
    private static readonly Toolchain Tools = new("11.0.100", () => "4.7.2");
    private static readonly Fingerprint GateSourceHash = new("gate");
    private static readonly Step Edited = TestSteps.Test("test-edited", "a/A.csproj", new FileInput("a/a.cs"));
    private static readonly Step Untouched = TestSteps.Test("test-untouched", "b/B.csproj", new FileInput("b/b.cs"));
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("astral-gate-recorder.");
    private readonly StringWriter _output = new();

    public void Dispose()
    {
        _output.Dispose();
        _directory.Delete(recursive: true);
    }

    [Fact]
    public void APassWhoseInputsChangedDuringTheRunIsReportedAndNotRecorded()
    {
        RepositorySnapshot before = MemorySnapshot.Of(("a/a.cs", "class A {}"), ("b/b.cs", "class B {}"));
        RepositorySnapshot after = MemorySnapshot.Of(("a/a.cs", "class A { int x; }"), ("b/b.cs", "class B {}"));
        StepResult edited = Passed(Edited, before, []);
        StepResult untouched = Passed(Untouched, before, []);

        Recorder().Record([edited, untouched], Calculator(after), [], "abc123");

        Assert.IsType<CacheMiss>(Cache().Lookup(Edited.Id, edited.Planned.Fingerprint));
        Assert.IsType<CacheHit>(Cache().Lookup(Untouched.Id, untouched.Planned.Fingerprint));
        Assert.Contains(Edited.Id.Value, _output.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain(Untouched.Id.Value, _output.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void APassOnAnUnaccountedPathIsRecordedOnlyIfThatPathHeldStill()
    {
        ImmutableArray<string> unaccounted = ["Makefile"];
        RepositorySnapshot before = MemorySnapshot.Of(("b/b.cs", "class B {}"), ("Makefile", "all:"));
        RepositorySnapshot moved = MemorySnapshot.Of(("b/b.cs", "class B {}"), ("Makefile", "all: test"));
        StepResult pass = Passed(Untouched, before, unaccounted);

        Recorder().Record([pass], Calculator(moved), unaccounted, "abc123");
        Assert.IsType<CacheMiss>(Cache().Lookup(Untouched.Id, pass.Planned.Fingerprint));

        Recorder().Record([pass], Calculator(before), unaccounted, "abc123");
        CacheHit hit = Assert.IsType<CacheHit>(Cache().Lookup(Untouched.Id, pass.Planned.Fingerprint));
        Assert.Equal("abc123", hit.Pass.Commit);
    }

    private PassCache Cache() => new(_directory.FullName);

    private PassRecorder Recorder() => new(Cache(), new RunReporter(_output), "/work/tree");

    private static FingerprintCalculator Calculator(RepositorySnapshot snapshot) => new(snapshot, Tools, GateSourceHash);

    private static StepResult Passed(Step step, RepositorySnapshot plannedOn, ImmutableArray<string> unaccounted) =>
        new(new StepToRun(step, Calculator(plannedOn).Of(step, unaccounted), "an input changed"), new StepPassed(TimeSpan.FromSeconds(2), "step.log"));
}
