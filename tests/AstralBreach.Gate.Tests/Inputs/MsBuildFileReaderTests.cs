using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Tests.Support;

namespace AstralBreach.Gate.Tests.Inputs;

public sealed class MsBuildFileReaderTests
{
    private const string App = "src/App/App.csproj";
    private const string Domain = "src/Domain/Domain.csproj";

    [Fact]
    public void AProjectReferenceResolvesAgainstTheProjectsFolder()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(
            (App, """<Project><ItemGroup><ProjectReference Include="..\Domain\Domain.csproj" /></ItemGroup></Project>"""),
            (Domain, "<Project />"));

        Assert.Equal<string>([Domain], new MsBuildFileReader(snapshot).ReadProject(App).References);
    }

    [Fact]
    public void AReferenceToAProjectThatIsNotThereThrows()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of((App, """<Project><ItemGroup><ProjectReference Include="../Gone/Gone.csproj" /></ItemGroup></Project>"""));

        Assert.Throws<GateException>(() => new MsBuildFileReader(snapshot).ReadProject(App));
    }

    [Fact]
    public void AnItemOutsideTheProjectsFolderIsAReachAndOneInsideIsNot()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(
            (App, """
                <Project>
                  <ItemGroup>
                    <None Include="..\..\data\units.json" />
                    <Compile Include="..\Shared\**\*.cs" />
                    <None Include="Assets\icon.png" />
                    <Content Include="$(MSBuildProjectDirectory)/../../art/sheet.png" />
                  </ItemGroup>
                </Project>
                """),
            ("data/units.json", "[]"),
            ("src/Shared/Util/A.cs", "class A {}"));

        ProjectFile project = new MsBuildFileReader(snapshot).ReadProject(App);

        Assert.Equal<InputSpec>([new FileInput("data/units.json"), new DirectoryInput("src/Shared"), new FileInput("art/sheet.png")], project.Reaches);
    }

    [Fact]
    public void AnExistingFolderNamedByAnItemIsReadWhole()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(
            (App, """<Project><ItemGroup><None Include="../../data" /></ItemGroup></Project>"""),
            ("data/units.json", "[]"));

        Assert.Equal<InputSpec>([new DirectoryInput("data")], new MsBuildFileReader(snapshot).ReadProject(App).Reaches);
    }

    [Fact]
    public void ASharedBuildFileReachesWhatItsOwnFolderAnchors()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(
            ("Directory.Build.props", """<Project><ItemGroup><AdditionalFiles Include="$(MSBuildThisFileDirectory)CodeMetricsConfig.txt" /></ItemGroup></Project>"""));

        Assert.Equal<InputSpec>([new FileInput("CodeMetricsConfig.txt")], new MsBuildFileReader(snapshot).ReadSharedFile("Directory.Build.props"));
    }

    [Fact]
    public void ASharedBuildFilesPathThatStaysInEachProjectReachesNothing()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(("Directory.Build.props", """<Project><ItemGroup><None Include="Assets/**" /></ItemGroup></Project>"""));

        Assert.Empty(new MsBuildFileReader(snapshot).ReadSharedFile("Directory.Build.props"));
    }

    [Theory]
    [InlineData("""<Project><ItemGroup><None Include="../shared.txt" /></ItemGroup></Project>""")]
    [InlineData("""<Project><ItemGroup><None Include="$(SolutionDir)shared/x.txt" /></ItemGroup></Project>""")]
    public void ASharedBuildFilesPathTheMapCannotFollowThrows(string text)
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(("src/Directory.Build.props", text));

        Assert.Throws<GateException>(() => new MsBuildFileReader(snapshot).ReadSharedFile("src/Directory.Build.props"));
    }

    [Theory]
    [InlineData("""<Project><ItemGroup><None Include="$(RepoRoot)/data/units.json" /></ItemGroup></Project>""")]
    [InlineData("""<Project><ItemGroup><None Include="@(Things->'%(FullPath)')/x" /></ItemGroup></Project>""")]
    [InlineData("""<Project><ItemGroup><None Include="../../../outside.txt" /></ItemGroup></Project>""")]
    [InlineData("""<Project><ItemGroup><None Include="/etc/hosts" /></ItemGroup></Project>""")]
    public void APathTheMapCannotFollowThrows(string text)
    {
        MemorySnapshot snapshot = MemorySnapshot.Of((App, text));

        Assert.Throws<GateException>(() => new MsBuildFileReader(snapshot).ReadProject(App));
    }

    [Fact]
    public void NamesAndTheSdkAreNoPaths()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(
            (App, """
                <Project Sdk="Godot.NET.Sdk/4.7.2">
                  <PropertyGroup Condition="'$(Configuration)' == 'Debug'"><NoWarn>CA1515;IDE0005</NoWarn></PropertyGroup>
                  <ItemGroup><PackageReference Include="xunit" Version="2.9.3" /><Using Include="Xunit" /></ItemGroup>
                  <PropertyGroup><RepositoryUrl>https://example.invalid/repo</RepositoryUrl></PropertyGroup>
                  <PropertyGroup><DefineConstants>$(DefineConstants);GODOT</DefineConstants><NoWarn>$(NoWarn);CA1515</NoWarn></PropertyGroup>
                </Project>
                """));

        Assert.Empty(new MsBuildFileReader(snapshot).ReadProject(App).Reaches);
    }
}
