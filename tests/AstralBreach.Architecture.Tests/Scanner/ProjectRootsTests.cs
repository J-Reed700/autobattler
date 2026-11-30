using System.Collections.Immutable;
using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>Finding the projects of a repository, run on a temporary folder laid out as one.</summary>
public sealed class ProjectRootsTests : IDisposable
{
    private const string Plain = "<Project Sdk=\"Microsoft.NET.Sdk\"></Project>";
    private static readonly ImmutableArray<string> Roots = ["src", "tests"];

    private readonly DirectoryInfo _repository = Directory.CreateTempSubdirectory("astral-project-roots-tests-");

    public void Dispose() => _repository.Delete(recursive: true);

    private void Write(string relativePath, string text)
    {
        string path = Path.Combine(_repository.FullName, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    private IReadOnlyList<ProjectRoot> Load()
    {
        foreach (string root in Roots)
        {
            Directory.CreateDirectory(Path.Combine(_repository.FullName, root));
        }

        return ProjectRoots.Load(_repository.FullName, ScannedFiles.Under(_repository.FullName, Roots));
    }

    [Fact]
    public void FindsEachProjectUnderTheScannedFolders()
    {
        Write("src/Game/Game.csproj", Plain);
        Write("tests/Game.Tests/Game.Tests.csproj", "<Project><PropertyGroup><RootNamespace>Game.Specs</RootNamespace></PropertyGroup></Project>");
        Assert.Equal(
            [new ProjectRoot("src/Game/", "Game"), new ProjectRoot("tests/Game.Tests/", "Game.Specs")],
            Load().OrderBy(p => p.Directory, StringComparer.Ordinal));
    }

    [Fact]
    public void SkipsProjectFilesInGeneratedFolders()
    {
        Write("src/Game/Game.csproj", Plain);
        Write("src/Game/obj/Bad.csproj", "<Project><PropertyGroup><RootNamespace>$(Bad)</RootNamespace></PropertyGroup></Project>");
        Write("src/Game/bin/Bad.csproj", "<Project><PropertyGroup><RootNamespace>$(Bad)</RootNamespace></PropertyGroup></Project>");
        Write("src/Game/.godot/Bad.csproj", "<Project><PropertyGroup><RootNamespace>$(Bad)</RootNamespace></PropertyGroup></Project>");
        Write("src/Game/obj/Directory.Build.props", "<Project><PropertyGroup><RootNamespace>Generated</RootNamespace></PropertyGroup></Project>");
        Assert.Equal([new ProjectRoot("src/Game/", "Game")], Load());
    }

    /// <summary>Only a <c>.csproj</c> is a C# project; a project file of another kind beside it neither counts nor clashes.</summary>
    [Fact]
    public void OnlyACsprojIsAProject()
    {
        Write("src/Game/Game.csproj", Plain);
        Write("src/Game/Tools.proj", Plain);
        Write("src/Game/Legacy.vbproj", Plain);
        Assert.Equal([new ProjectRoot("src/Game/", "Game")], Load());
    }

    [Fact]
    public void RejectsTwoProjectFilesInOneFolderNamingBoth()
    {
        Write("src/Game/A.csproj", Plain);
        Write("src/Game/B.csproj", Plain);
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(Load);
        Assert.Contains("src/Game/A.csproj", error.Message, StringComparison.Ordinal);
        Assert.Contains("src/Game/B.csproj", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Directory.Build.props")]
    [InlineData("Directory.Build.targets")]
    [InlineData("src/Directory.Build.props")]
    [InlineData("tests/Deep/Directory.Build.targets")]
    [InlineData("src/Game/Game.csproj.user")]
    public void RejectsASharedBuildFileThatSetsTheRootNamespace(string file)
    {
        Write("src/Game/Game.csproj", Plain);
        Write(file, "<Project><PropertyGroup><RootNamespace>Shared</RootNamespace></PropertyGroup></Project>");
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(Load);
        Assert.Contains(file, error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("directory.build.props")]
    [InlineData("src/directory.build.props")]
    [InlineData("tests/Deep/DIRECTORY.BUILD.TARGETS")]
    [InlineData("Directory.Packages.props")]
    [InlineData("src/Directory.Packages.props")]
    [InlineData("directory.packages.props")]
    public void RejectsAnyCaseOfASharedBuildFileAndCentralPackagesFile(string file)
    {
        Write("src/Game/Game.csproj", Plain);
        Write(file, "<Project><PropertyGroup><RootNamespace>Shared</RootNamespace></PropertyGroup></Project>");
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(Load);
        Assert.Contains(file, error.Message, StringComparison.Ordinal);
        Assert.Contains("sets RootNamespace outside the project file", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Directory.Build.props")]
    [InlineData("src/Directory.Build.targets")]
    [InlineData("src/Game/Game.csproj.user")]
    [InlineData("Directory.Packages.props")]
    public void RejectsASharedBuildFileOrUserFileThatImportsAnotherFile(string file)
    {
        Write("src/Game/Game.csproj", Plain);
        Write(file, "<Project><Import Project=\"$(MSBuildThisFileDirectory)build/ns.props\" /></Project>");
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(Load);
        Assert.Contains(file, error.Message, StringComparison.Ordinal);
        Assert.Contains("has an Import", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Directory.Build.rsp")]
    [InlineData("src/Directory.Build.rsp")]
    [InlineData("tests/Deep/Directory.Build.rsp")]
    [InlineData("directory.build.rsp")]
    public void RejectsAResponseFileWhateverItHolds(string file)
    {
        Write("src/Game/Game.csproj", Plain);
        Write(file, "-p:RootNamespace=FromRsp");
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(Load);
        Assert.Contains(file, error.Message, StringComparison.Ordinal);
        Assert.Contains("does not read response files", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void IgnoresAProjectFileAtTheRepositoryRoot()
    {
        Write("src/Game/Game.csproj", Plain);
        Write("Stray.csproj", Plain);
        Assert.Equal([new ProjectRoot("src/Game/", "Game")], Load());
    }

    [Fact]
    public void RejectsASharedBuildFileThatSpellsThePropertyNameInAnotherCase()
    {
        Write("src/Game/Game.csproj", Plain);
        Write("Directory.Build.props", "<Project><PropertyGroup><rootnamespace>Shared</rootnamespace></PropertyGroup></Project>");
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(Load);
        Assert.Contains("Directory.Build.props: sets RootNamespace outside the project file", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("<!-- sets no RootNamespace here -->")]
    [InlineData("<Nullable>enable</Nullable>")]
    [InlineData("<Product>$(RootNamespace)</Product>")]
    [InlineData("<RootNamespaceAnalyzerOff>true</RootNamespaceAnalyzerOff>")]
    public void AcceptsASharedBuildFileThatLeavesTheRootNamespaceAlone(string content)
    {
        Write("src/Game/Game.csproj", Plain);
        Write("Directory.Build.props", $"<Project><PropertyGroup>{content}</PropertyGroup></Project>");
        Assert.Equal([new ProjectRoot("src/Game/", "Game")], Load());
    }

    [Fact]
    public void RejectsAMalformedProjectFileNamingIt()
    {
        Write("src/Game/Game.csproj", "<Project>");
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(Load);
        Assert.Contains("src/Game/Game.csproj", error.Message, StringComparison.Ordinal);
    }
}
