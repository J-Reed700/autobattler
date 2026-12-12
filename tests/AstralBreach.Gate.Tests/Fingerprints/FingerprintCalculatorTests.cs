using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Fingerprints;
using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Repository;
using AstralBreach.Gate.Tests.Support;

namespace AstralBreach.Gate.Tests.Fingerprints;

public sealed class FingerprintCalculatorTests
{
    private static readonly Fingerprint GateSourceHash = new("gate");

    private static Step SourceTests() => TestSteps.Test("test-app", "src/App/App.csproj", new DirectoryInput("src"));

    private static Fingerprint Of(RepositorySnapshot snapshot, Step step) => Of(snapshot, step, new Toolchain("11.0.100", () => "4.7.2"));

    private static Fingerprint Of(RepositorySnapshot snapshot, Step step, Toolchain toolchain) =>
        new FingerprintCalculator(snapshot, toolchain, GateSourceHash).Of(step, []);

    [Fact]
    public void AnUncommittedEditChangesTheFingerprint()
    {
        using var repository = ScratchRepository.Create();
        repository.Write("src/a.cs", "class A {}");
        repository.Commit("start");
        Fingerprint before = Of(repository.Snapshot(), SourceTests());

        repository.Write("src/a.cs", "class A { int x; }");

        Assert.NotEqual(before, Of(repository.Snapshot(), SourceTests()));
    }

    [Fact]
    public void AnUntrackedFileChangesTheFingerprint()
    {
        using var repository = ScratchRepository.Create();
        repository.Write("src/a.cs", "class A {}");
        repository.Commit("start");
        Fingerprint before = Of(repository.Snapshot(), SourceTests());

        repository.Write("src/b.cs", "class B {}");

        Assert.NotEqual(before, Of(repository.Snapshot(), SourceTests()));
    }

    [Fact]
    public void AnIgnoredFileDoesNotChangeTheFingerprint()
    {
        using var repository = ScratchRepository.Create();
        repository.Write(".gitignore", "obj/\n");
        repository.Write("src/a.cs", "class A {}");
        repository.Commit("start");
        Fingerprint before = Of(repository.Snapshot(), SourceTests());

        repository.Write("src/obj/a.g.cs", "generated");

        Assert.Equal(before, Of(repository.Snapshot(), SourceTests()));
    }

    [Fact]
    public void AFileOutsideTheInputsDoesNotChangeTheFingerprint()
    {
        MemorySnapshot before = MemorySnapshot.Of(("src/a.cs", "a"), ("docs/x.md", "x"));
        MemorySnapshot after = MemorySnapshot.Of(("src/a.cs", "a"), ("docs/x.md", "edited"));

        Assert.Equal(Of(before, SourceTests()), Of(after, SourceTests()));
    }

    [Fact]
    public void ADifferentSdkChangesTheFingerprint()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(("src/a.cs", "a"));

        Assert.NotEqual(Of(snapshot, SourceTests(), new Toolchain("11.0.100", () => "4.7.2")), Of(snapshot, SourceTests(), new Toolchain("11.0.200", () => "4.7.2")));
    }

    [Fact]
    public void GodotsVersionCountsForGodotStepsAndIsNotAskedForOthers()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(("src/a.cs", "a"));
        Step godot = TestSteps.Godot("golden-Board", new DirectoryInput("src"));

        Assert.NotEqual(Of(snapshot, godot, new Toolchain("11", () => "4.7.2")), Of(snapshot, godot, new Toolchain("11", () => "4.8.0")));
        Assert.Equal(
            Of(snapshot, SourceTests(), new Toolchain("11", () => throw new InvalidOperationException("Godot was asked for"))),
            Of(snapshot, SourceTests(), new Toolchain("11", () => "4.7.2")));
    }

    [Fact]
    public void TheGatesOwnSourceAndTheConfigurationCount()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(("src/a.cs", "a"));
        var toolchain = new Toolchain("11.0.100", () => "4.7.2");
        Step release = new(new StepId("test-app"), new TestRun(new BuildTarget("src/App/App.csproj", "Release")), SourceTests().Inputs);

        Assert.Equal(Of(snapshot, SourceTests()), new FingerprintCalculator(snapshot, toolchain, GateSourceHash).Of(SourceTests(), []));
        Assert.NotEqual(Of(snapshot, SourceTests()), new FingerprintCalculator(snapshot, toolchain, new Fingerprint("edited gate")).Of(SourceTests(), []));
        Assert.NotEqual(Of(snapshot, SourceTests()), Of(snapshot, release));
    }

    [Fact]
    public void TheOrderAndRepetitionOfInputsDoNotCount()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(("src/a.cs", "a"), ("data/u.json", "[]"));
        Step forwards = TestSteps.Test("test-app", "src/App/App.csproj", new DirectoryInput("src"), new DirectoryInput("data"));
        Step backwards = TestSteps.Test("test-app", "src/App/App.csproj", new DirectoryInput("data"), new FileInput("src/a.cs"), new DirectoryInput("src"));

        Assert.Equal(Of(snapshot, forwards), Of(snapshot, backwards));
    }

    [Fact]
    public void AnUnaccountedPathCountsPresentOrAbsent()
    {
        var toolchain = new Toolchain("11.0.100", () => "4.7.2");
        FingerprintCalculator Calculator(RepositorySnapshot snapshot) => new(snapshot, toolchain, GateSourceHash);
        MemorySnapshot without = MemorySnapshot.Of(("src/a.cs", "a"));
        MemorySnapshot with = MemorySnapshot.Of(("src/a.cs", "a"), ("Makefile", "all:"));
        MemorySnapshot edited = MemorySnapshot.Of(("src/a.cs", "a"), ("Makefile", "all: build"));

        Fingerprint[] fingerprints =
        [
            Calculator(without).Of(SourceTests(), []),
            Calculator(without).Of(SourceTests(), ["Makefile"]),
            Calculator(with).Of(SourceTests(), ["Makefile"]),
            Calculator(edited).Of(SourceTests(), ["Makefile"]),
        ];

        Assert.Equal(fingerprints.Length, fingerprints.Distinct().Count());
        Assert.Equal(Calculator(with).Of(SourceTests(), []), Calculator(without).Of(SourceTests(), []));
    }
}
