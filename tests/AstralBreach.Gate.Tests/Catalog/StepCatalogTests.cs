using System.Collections.Immutable;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Tests.Support;

namespace AstralBreach.Gate.Tests.Catalog;

public sealed class StepCatalogTests
{
    private const string GoldenFolder = "tests/AstralBreach.Client.Tests/Golden";
    private static readonly GoldenScene Board = new("BoardGolden", $"{GoldenFolder}/BoardGolden.golden.txt");

    private static readonly ImmutableArray<string> Projects =
    [
        GateProjects.Client, GateProjects.BalanceRunner, GateProjects.Gate, GateProjects.TestSupport, GateProjects.DomainTests,
        GateProjects.ApplicationTests, GateProjects.ArchitectureTests, GateProjects.AudioTests, GateProjects.ArtTests, GateProjects.ClientTests,
        GateProjects.TestSupportTests, GateProjects.BalanceRunnerTests, GateProjects.GateTests,
    ];

    /// <summary>Every project the catalog names, each standing alone, and whatever else a test adds.</summary>
    private static MemorySnapshot Repository(params (string Path, string Text)[] extra) =>
        MemorySnapshot.Of([.. Projects.Select(project => (project, Text(project))), .. extra]);

    private static string Text(string project) => project == GateProjects.BalanceRunnerTests
        ? """<Project><ItemGroup><ProjectReference Include="../../tools/AstralBreach.BalanceRunner/AstralBreach.BalanceRunner.csproj" /></ItemGroup></Project>"""
        : "<Project />";

    private static Step Single(ImmutableArray<Step> steps, string id) => steps.Single(step => step.Id.Value == id);

    [Fact]
    public void ASceneIsAStepReadingItsGoldenAndTheNamesOfTheGoldensBesideIt()
    {
        Step board = Single(StepCatalog.Build(Repository(), [Board]), "golden-BoardGolden");

        Assert.Contains(new FileInput(Board.GoldenPath), board.Inputs.Select(input => input.Spec));
        Assert.Contains(new ListingInput(GoldenFolder, ".golden.txt"), board.Inputs.Select(input => input.Spec));
        Assert.Contains(new FileInput(GodotScripts.ClientGoldens), board.Inputs.Select(input => input.Spec));
        Assert.Equal<string>(["BoardGolden"], Assert.IsType<GodotScript>(board.Action).Arguments);
    }

    [Theory]
    [InlineData("tests/Golden/Board.golden.txt")]
    [InlineData("tests/Golden/BoardGolden")]
    public void AGoldenNotNamedAfterItsSceneThrows(string goldenPath) =>
        Assert.Throws<GateException>(() => StepCatalog.Build(Repository(), [new GoldenScene("BoardGolden", goldenPath)]));

    [Fact]
    public void TheArchitectureTestsRunInEveryConfigurationAndScanEveryCodeFolder()
    {
        ImmutableArray<Step> steps = StepCatalog.Build(Repository(), [Board]);

        Assert.Equal(BuildConfigurations.All, steps.Where(step => step.Id.Value.StartsWith("arch-", StringComparison.Ordinal)).Select(step => step.Action.Build.Configuration));
        Assert.All(DeclaredInputs.ArchitectureScan, scan => Assert.Contains(scan, Single(steps, "arch-Release").Inputs));
    }

    [Fact]
    public void ContentIsReadByTheStepsThatLoadIt()
    {
        ImmutableArray<Step> steps = StepCatalog.Build(Repository(("data/units.json", "[]")), [Board]);

        Assert.True(Single(steps, "smoke").Inputs.Any(input => input.Spec.Claims("data/units.json")));
        Assert.True(Single(steps, "test-balance-runner").Inputs.Any(input => input.Spec.Claims("data/units.json")));
        Assert.False(Single(steps, "test-domain").Inputs.Any(input => input.Spec.Claims("data/units.json")));
    }

    [Fact]
    public void ATestProjectNoStepRunsThrows() =>
        Assert.Throws<GateException>(() => StepCatalog.Build(Repository(("tests/AstralBreach.Fresh.Tests/AstralBreach.Fresh.Tests.csproj", "<Project />")), [Board]));

    [Fact]
    public void AProjectInsideATestProjectsFolderIsNoTestProjectOfItsOwn() =>
        Assert.NotEmpty(StepCatalog.Build(Repository(("tests/AstralBreach.Domain.Tests/Fixtures/Sample.Tests.csproj", "<Project />")), [Board]));

    [Fact]
    public void AnUngatedTestProjectIsAllowed() =>
        Assert.NotEmpty(StepCatalog.Build(Repository([.. UngatedTestProjects.All.Keys.Select(project => (project, "<Project />"))]), [Board]));
}
