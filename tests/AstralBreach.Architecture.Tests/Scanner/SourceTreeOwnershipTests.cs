using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>Which project a file belongs to, and what happens to a file that belongs to none.</summary>
public sealed class SourceTreeOwnershipTests
{
    private const string Source = "namespace N;\npublic class X { }";

    [Fact]
    public void AFileBelongsToTheProjectInItsNearestEnclosingFolder()
    {
        ProjectRoot outer = new("src/Game/", "Game");
        ProjectRoot inner = new("src/Game/Plugins/Extra/", "Extra");
        SourceTree tree = SourceTree.FromSources(
            [("src/Game/Plugins/Extra/Tool.cs", Source), ("src/Game/Plugins/Other.cs", Source)],
            [outer, inner]);
        Assert.Equal([inner, outer], tree.Files.Select(tree.ProjectOf));
    }

    /// <summary>A folder whose name only starts like a project's folder is not inside it.</summary>
    [Fact]
    public void AProjectDoesNotClaimASiblingFolderWithTheSamePrefix()
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => SourceTree.FromSources([("tests/A.Tests/X.cs", Source)], [new ProjectRoot("tests/A/", "A")]));
        Assert.Contains("tests/A.Tests/X.cs", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AFileOutsideEveryProjectStopsTheScanAndNamesTheFile()
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => SourceTree.FromSources([("src/Lost/Lost.cs", Source)], [new ProjectRoot("src/Game/", "Game")]));
        Assert.Contains("src/Lost/Lost.cs", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AProjectFolderMustEndInASlash()
    {
        Assert.Throws<ArgumentException>(() => new ProjectRoot("src/Game", "Game"));
        Assert.False(new ProjectRoot("src/Game/", "Game").Contains("src/GameExtra/X.cs"));
        Assert.True(new ProjectRoot("src/Game/", "Game").Contains("src/Game/Deep/X.cs"));
    }
}
