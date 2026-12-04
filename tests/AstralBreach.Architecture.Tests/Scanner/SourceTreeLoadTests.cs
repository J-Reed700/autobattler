using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>Which files <see cref="SourceTree.Load"/> reads, run on a temporary folder laid out as a repository.</summary>
public sealed class SourceTreeLoadTests : IDisposable
{
    private const string Source = "namespace Game;\npublic class X { }";
    private const string Plain = "<Project Sdk=\"Microsoft.NET.Sdk\"></Project>";

    private readonly DirectoryInfo _repository = Directory.CreateTempSubdirectory("astral-source-tree-tests-");

    public SourceTreeLoadTests()
    {
        foreach (string root in ScannedFiles.Roots)
        {
            Directory.CreateDirectory(Path.Combine(_repository.FullName, root));
        }
    }

    public void Dispose() => _repository.Delete(recursive: true);

    private void Write(string relativePath, string text)
    {
        string path = Path.Combine(_repository.FullName, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    private string[] LoadedPaths() => [.. SourceTree.Load(_repository.FullName).Files.Select(f => f.RelativePath)];

    /// <summary>MSBuild compiles <c>X.CS</c> as it does <c>X.cs</c>, so the scan must read it too.</summary>
    [Fact]
    public void ReadsASourceFileWhateverTheCaseOfItsExtension()
    {
        Write("src/Game/Game.csproj", Plain);
        Write("src/Game/Lower.cs", Source);
        Write("src/Game/Upper.CS", Source);
        Write("src/Game/Notes.csv", "not source");
        Assert.Equal(["src/Game/Lower.cs", "src/Game/Upper.CS"], LoadedPaths());
    }

    [Theory]
    [InlineData("bin")]
    [InlineData("obj")]
    [InlineData(".godot")]
    [InlineData("node_modules")]
    [InlineData("dist")]
    public void SkipsGeneratedFolders(string folder)
    {
        Write("src/Game/Game.csproj", Plain);
        Write("src/Game/Real.cs", Source);
        Write($"src/Game/{folder}/Generated.cs", Source);
        Assert.Equal(["src/Game/Real.cs"], LoadedPaths());
    }

    [Fact]
    public void ListsTheFilesInOrdinalOrder()
    {
        Write("src/Game/Game.csproj", Plain);
        Write("src/Game/b.cs", Source);
        Write("src/Game/A.cs", Source);
        Write("src/Game/Sub/C.cs", Source);
        Assert.Equal(["src/Game/A.cs", "src/Game/Sub/C.cs", "src/Game/b.cs"], LoadedPaths());
    }

    [Fact]
    public void AMissingScannedFolderStopsTheScan()
    {
        Directory.Delete(Path.Combine(_repository.FullName, "tools"));
        Assert.Throws<DirectoryNotFoundException>(() => SourceTree.Load(_repository.FullName));
    }
}
