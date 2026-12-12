using System.Collections.Immutable;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Coverage;
using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Repository;
using AstralBreach.Gate.Tests.Support;

namespace AstralBreach.Gate.Tests.Coverage;

public sealed class PathClassifierTests
{
    private static readonly ImmutableArray<Step> Steps =
    [
        TestSteps.Test("test-domain", "src/Domain/Domain.csproj", new DirectoryInput("src/Domain")),
        TestSteps.Test("test-app", "src/App/App.csproj", new DirectoryInput("src")),
        TestSteps.Godot("golden-Board", new FileInput("goldens/Board.golden.txt"), new ListingInput("goldens", ".golden.txt")),
        TestSteps.Godot("golden-Shop", new FileInput("goldens/Shop.golden.txt"), new ListingInput("goldens", ".golden.txt")),
    ];

    private static readonly ImmutableArray<InertPath> Inert = [new(new DirectoryInput("docs"), "prose")];

    private static readonly ImmutableArray<InputSpec> Gate = [new DirectoryInput("tools/Gate"), new FileInput("tools/gate.sh")];

    private static PathCoverage Classify(string path) => Classify(new PathChange(path, ChangeKind.Edited));

    private static PathCoverage Classify(PathChange change) => new PathClassifier(Steps, Inert, Gate).Classify(change);

    private static string[] Reached(PathCoverage coverage) => [.. Assert.IsType<ClaimedPath>(coverage).Claims.Select(claim => claim.Step.Value)];

    [Fact]
    public void APathStepsReadNamesEachOfThemOnce() => Assert.Equal(["test-domain", "test-app"], Reached(Classify("src/Domain/Unit.cs")));

    [Fact]
    public void AnEditToAFileReadByNameReachesOnlyTheStepsReadingItsBytes() =>
        Assert.Equal(["golden-Board"], Reached(Classify("goldens/Board.golden.txt")));

    [Theory]
    [InlineData(nameof(ChangeKind.Added))]
    [InlineData(nameof(ChangeKind.Deleted))]
    public void AFileAppearingOrGoingReachesEveryStepListingItsFolder(string kind) =>
        Assert.Equal(["golden-Board", "golden-Shop"], Reached(Classify(new PathChange("goldens/Board.golden.txt", Enum.Parse<ChangeKind>(kind)))));

    [Fact]
    public void AnEditToAFileReadOnlyByNameIsAccountedForAndReachesNothing() =>
        Assert.Empty(Reached(Classify("goldens/Orphan.golden.txt")));

    [Fact]
    public void TheGatesOwnSourceIsItsOwnKind() => Assert.IsType<GatePath>(Classify("tools/Gate/Program.cs"));

    [Fact]
    public void AnInertPathSaysWhy() => Assert.Equal("prose", Assert.IsType<InertMatch>(Classify("docs/ARCHITECTURE.md")).Reason);

    [Fact]
    public void APathNothingAccountsForIsUnmapped() => Assert.IsType<UnmappedPath>(Classify("Makefile"));

    [Fact]
    public void APathBothReadAndInertThrows()
    {
        ImmutableArray<InertPath> contradicting = [new(new DirectoryInput("goldens"), "wrongly inert")];

        Assert.Throws<GateException>(() => new PathClassifier(Steps, contradicting, Gate).Classify(new PathChange("goldens/Orphan.golden.txt", ChangeKind.Edited)));
    }
}
