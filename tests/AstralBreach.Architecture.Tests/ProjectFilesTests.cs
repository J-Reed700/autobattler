namespace AstralBreach.Architecture.Tests;

/// <summary>The project-file listing, run on a temporary folder so every kind of project file can be laid out.</summary>
public sealed class ProjectFilesTests : IDisposable
{
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("astral-project-files-tests-");

    public void Dispose() => _folder.Delete(recursive: true);

    /// <summary>
    /// A project in any language shows, in a nested or hidden folder too and whatever the case of its extension; a
    /// file that only mentions one does not.
    /// </summary>
    [Fact]
    public void EveryProjectFileShows()
    {
        string[] files =
        [
            "A.csproj", "B.vbproj", "C.fsproj", "D.proj", "Nested/E.vbproj", ".hidden/F.fsproj", "I.VBPROJ",
            "G.cs", "H.projitems", "A.csproj.user",
        ];
        foreach (string file in files)
        {
            Write(file, "");
        }

        Assert.Equal(
            ["A.csproj", "B.vbproj", "C.fsproj", "D.proj", "E.vbproj", "F.fsproj", "I.VBPROJ"],
            ProjectFiles.Under(_folder.FullName).Select(Path.GetFileName).OfType<string>().Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("bin")]
    [InlineData("obj")]
    [InlineData(".godot")]
    [InlineData("node_modules")]
    [InlineData("dist")]
    public void SkippedDirectoriesAreNotEntered(string folder)
    {
        Write("Real.csproj", "");
        Write($"{folder}/Ignored.csproj", "");

        Assert.Equal(["Real.csproj"], ProjectFiles.Under(_folder.FullName).Select(Path.GetFileName));
    }

    private void Write(string relativePath, string content)
    {
        string path = Path.Combine(_folder.FullName, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    [Theory]
    [InlineData("tools/A/A.csproj", true)]
    [InlineData("tools/A/A.CSPROJ", true)]
    [InlineData("tools/A/A.vbproj", false)]
    [InlineData("tools/A/A.fsproj", false)]
    [InlineData("tools/A/A.proj", false)]
    public void OnlyACsprojIsCSharp(string path, bool isCSharp) => Assert.Equal(isCSharp, ProjectFiles.IsCSharp(path));
}
