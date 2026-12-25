using System.Collections.Immutable;
using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Tests.Support;

namespace AstralBreach.Gate.Tests.Inputs;

public sealed class BuildInputsTests
{
    private const string Tests = "tests/App.Tests/App.Tests.csproj";
    private const string App = "src/App/App.csproj";
    private const string Domain = "src/Domain/Domain.csproj";

    private static MemorySnapshot Repository() => MemorySnapshot.Of(
        (Tests, """<Project><ItemGroup><ProjectReference Include="..\..\src\App\App.csproj" /></ItemGroup></Project>"""),
        (App, """<Project><ItemGroup><ProjectReference Include="..\Domain\Domain.csproj" /><None Include="..\..\art\icon.png" /></ItemGroup></Project>"""),
        ("art/icon.png", "png"),
        (Domain, "<Project />"),
        ("Directory.Build.props", """<Project><ItemGroup><AdditionalFiles Include="$(MSBuildThisFileDirectory)metrics.txt" /></ItemGroup></Project>"""),
        ("metrics.txt", "CA1502: 15"),
        ("data/units.json", "[]"));

    private static ImmutableArray<RunTimeRead> DomainReadsData() =>
        [new RunTimeRead(Domain, new StepInput(new DirectoryInput("data"), "the domain loads content"))];

    [Fact]
    public void TheClosureFollowsReferencesTransitively() =>
        Assert.Equal([App, Domain, Tests], new BuildInputs(Repository(), []).Closure(Tests).Select(project => project.Path));

    [Fact]
    public void BuildingReadsEveryProjectFolderTheBuildFilesAboveThemAndWhatTheyReach()
    {
        ImmutableArray<InputSpec> specs = [.. new BuildInputs(Repository(), DomainReadsData()).ToBuild(Tests).Select(input => input.Spec)];

        Assert.Contains(new DirectoryInput("src/Domain"), specs);
        Assert.Contains(new DirectoryInput("tests/App.Tests"), specs);
        Assert.Contains(new BuildFilesInput("src"), specs);
        Assert.Contains(new BuildFilesInput(""), specs);
        Assert.Contains(new FileInput("metrics.txt"), specs);
        Assert.Contains(new FileInput("art/icon.png"), specs);
        Assert.DoesNotContain(new DirectoryInput("data"), specs);
    }

    [Fact]
    public void RunningAlsoReadsWhatAnyProjectInTheClosureOpensAtRunTime()
    {
        Assert.Contains(new DirectoryInput("data"), new BuildInputs(Repository(), DomainReadsData()).ToRun(Tests).Select(input => input.Spec));
    }

    [Fact]
    public void AProjectOutsideTheClosureDoesNotLendItsRunTimeReads()
    {
        ImmutableArray<RunTimeRead> testsReadData = [new RunTimeRead(Tests, new StepInput(new DirectoryInput("data"), "the tests load content"))];

        Assert.DoesNotContain(new DirectoryInput("data"), new BuildInputs(Repository(), testsReadData).ToRun(Domain).Select(input => input.Spec));
    }

    [Fact]
    public void EachInputIsListedOnce()
    {
        ImmutableArray<StepInput> inputs = new BuildInputs(Repository(), DomainReadsData()).ToRun(Tests);

        Assert.Equal(inputs.Length, inputs.Select(input => input.Spec).Distinct().Count());
    }

    [Fact]
    public void SharedBuildFilesInTheProjectFolderItselfAreRead()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(
            (Domain, "<Project />"),
            ("src/Domain/Directory.Build.props", """<Project><ItemGroup><AdditionalFiles Include="$(MSBuildThisFileDirectory)..\..\shared\rules.txt" /></ItemGroup></Project>"""),
            ("shared/rules.txt", "rule"));

        ImmutableArray<InputSpec> specs = [.. new BuildInputs(snapshot, []).ToBuild(Domain).Select(input => input.Spec)];

        Assert.Contains(new BuildFilesInput("src/Domain"), specs);
        Assert.Contains(new FileInput("shared/rules.txt"), specs);
    }
}
