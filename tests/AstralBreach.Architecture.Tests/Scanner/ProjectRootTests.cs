using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>Reading a project's root namespace from its project file, as MSBuild would evaluate it.</summary>
public sealed class ProjectRootTests
{
    private const string MSBuildNamespace = "http://schemas.microsoft.com/developer/msbuild/2003";

    private static string RootNamespaceOf(string projectXml, string path = "src/Game/Game.csproj") =>
        ProjectRoot.FromProjectFile(path, projectXml).RootNamespace;

    private static string Project(string body) => $"<Project Sdk=\"Microsoft.NET.Sdk\">{body}</Project>";

    private static string Group(string properties) => Project($"<PropertyGroup>{properties}</PropertyGroup>");

    private static void AssertRejected(string projectXml, string expectedPart)
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => RootNamespaceOf(projectXml));
        Assert.Contains("src/Game/Game.csproj", error.Message, StringComparison.Ordinal);
        Assert.Contains(expectedPart, error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ReadsTheDeclaredRootNamespace() => Assert.Equal("Game.Shell", RootNamespaceOf(Group("<RootNamespace>Game.Shell</RootNamespace>")));

    /// <summary>MSBuild keeps the padding in the property, so the namespace it yields is not one.</summary>
    [Fact]
    public void RejectsAPaddedValue() =>
        AssertRejected(Group("<RootNamespace>\n    Game.Shell\n  </RootNamespace>"), "not a valid C# namespace");

    [Theory]
    [InlineData("Game..Shell")]
    [InlineData("Game-Shell")]
    [InlineData("1Game")]
    [InlineData("Game.")]
    public void RejectsAValueThatIsNoNamespace(string value) =>
        AssertRejected(Group($"<RootNamespace>{value}</RootNamespace>"), "not a valid C# namespace");

    [Fact]
    public void RejectsAProjectNameThatIsNoNamespace()
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => ProjectRoot.FromProjectFile("tools/My Tool/My Tool.csproj", Group("")));
        Assert.Contains("tools/My Tool/My Tool.csproj", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void RejectsARootNamespaceThatIsNotDirectlyInAPropertyGroupOfTheProject() =>
        AssertRejected(
            Project("<Choose><When Condition=\"true\"><PropertyGroup><RootNamespace>A</RootNamespace></PropertyGroup></When></Choose>"),
            "not directly in a PropertyGroup");

    [Theory]
    [InlineData("<Import Project=\"shared.props\" />")]
    [InlineData("<Import Project=\"shared.props\" Condition=\"Exists('shared.props')\" />")]
    public void RejectsAnImport(string import) => AssertRejected(Project(import), "Import");

    [Fact]
    public void RejectsMalformedXmlNamingTheProject()
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => RootNamespaceOf("<Project><PropertyGroup>"));
        Assert.Contains("src/Game/Game.csproj", error.Message, StringComparison.Ordinal);
        Assert.IsAssignableFrom<System.Xml.XmlException>(error.InnerException);
    }

    [Fact]
    public void ASharedFileThatSetsTheRootNamespaceIsRejectedNamingIt()
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => ProjectRoot.RejectOverrides("Directory.Build.props", Group("<RootNamespace>Shared</RootNamespace>")));
        Assert.Equal("Directory.Build.props: sets RootNamespace outside the project file; set it in the project file.", error.Message);
    }

    [Theory]
    [InlineData("<!-- the RootNamespace of every project -->")]
    [InlineData("<Product>$(RootNamespace)</Product>")]
    [InlineData("<RootNamespaceAnalyzerOff>true</RootNamespaceAnalyzerOff>")]
    public void ASharedFileThatOnlyMentionsTheRootNamespaceIsAccepted(string content) =>
        ProjectRoot.RejectOverrides("Directory.Build.props", Group(content));

    [Theory]
    [InlineData("<Import Project=\"build/ns.props\" />")]
    [InlineData("<ImportGroup><Import Project=\"$(MSBuildThisFileDirectory)build/ns.props\" /></ImportGroup>")]
    public void ASharedFileThatImportsAnythingIsRejectedNamingIt(string import)
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => ProjectRoot.RejectOverrides("src/Directory.Build.targets", Project(import)));
        Assert.Equal("src/Directory.Build.targets: has an Import, which could set RootNamespace; this scan does not follow imports.", error.Message);
    }

    [Fact]
    public void FallsBackToTheProjectFileNameNotTheFolder() =>
        Assert.Equal("Game.Core", RootNamespaceOf(Group("<AssemblyName>Other</AssemblyName>"), "src/Core/Game.Core.csproj"));

    [Fact]
    public void ReadsTheValueOfAProjectInTheMSBuildXmlNamespace() =>
        Assert.Equal(
            "Game.Shell",
            RootNamespaceOf($"<Project xmlns=\"{MSBuildNamespace}\"><PropertyGroup><RootNamespace>Game.Shell</RootNamespace></PropertyGroup></Project>"));

    [Fact]
    public void IgnoresARootNamespaceThatIsNotAProjectProperty() =>
        Assert.Equal(
            "Game",
            RootNamespaceOf(Project("<ItemGroup><EmbeddedResource Include=\"a.resx\"><RootNamespace>Meta</RootNamespace></EmbeddedResource></ItemGroup>")));

    /// <summary>MSBuild property names ignore case, so <c>ROOTNAMESPACE</c> is the property.</summary>
    [Fact]
    public void ReadsThePropertyWhateverTheCaseOfItsName() =>
        Assert.Equal("Upper.Prop", RootNamespaceOf(Group("<ROOTNAMESPACE>Upper.Prop</ROOTNAMESPACE>")));

    [Fact]
    public void CountsTwoSpellingsOfTheNameAsTwoValues() =>
        AssertRejected(Group("<RootNamespace>First.One</RootNamespace><rootNamespace>Second.One</rootNamespace>"), "2 RootNamespace values");

    [Fact]
    public void RejectsMoreThanOneValue() =>
        AssertRejected(
            Project("<PropertyGroup><RootNamespace>A</RootNamespace></PropertyGroup><PropertyGroup><RootNamespace>B</RootNamespace></PropertyGroup>"),
            "2 RootNamespace values");

    [Fact]
    public void RejectsAConditionOnTheValueOrItsGroup()
    {
        AssertRejected(Group("<RootNamespace Condition=\"'$(X)' == ''\">A</RootNamespace>"), "Condition");
        AssertRejected(Project("<PropertyGroup Condition=\"false\"><RootNamespace>A</RootNamespace></PropertyGroup>"), "Condition");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  \n ")]
    public void RejectsAnEmptyValue(string value) => AssertRejected(Group($"<RootNamespace>{value}</RootNamespace>"), "empty");

    [Theory]
    [InlineData("$(Company).Game")]
    [InlineData("Game.$(Suffix)")]
    [InlineData("Game$(Suffix)")]
    public void RejectsAPropertyReferenceAnywhereInTheValue(string value) =>
        AssertRejected(Group($"<RootNamespace>{value}</RootNamespace>"), "MSBuild property");

    [Fact]
    public void RejectsAFileThatIsNotAProject()
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => RootNamespaceOf("<Props />"));
        Assert.Contains("src/Game/Game.csproj", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void BuildsTheNamespaceFromTheRootAndEachFolderBelowTheProject()
    {
        var project = new ProjectRoot("src/Game/", "Game.Shell");
        Assert.Equal("Game.Shell", project.ExpectedNamespace("src/Game/Root.cs"));
        Assert.Equal("Game.Shell.A.B", project.ExpectedNamespace("src/Game/A/B/X.cs"));
    }
}
