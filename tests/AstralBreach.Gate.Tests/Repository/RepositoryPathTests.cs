using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Tests.Repository;

public sealed class RepositoryPathTests
{
    [Theory]
    [InlineData("src/App", "../Domain/Domain.csproj", "src/Domain/Domain.csproj")]
    [InlineData("src/App", "..\\Domain\\Domain.csproj", "src/Domain/Domain.csproj")]
    [InlineData("src/App", "./x/../y.txt", "src/App/y.txt")]
    [InlineData("", "data", "data")]
    [InlineData("src", "..", "")]
    public void ResolvesRelativePaths(string directory, string relative, string expected)
    {
        Assert.True(RepositoryPath.TryResolve(directory, relative, out string resolved));
        Assert.Equal(expected, resolved);
    }

    [Fact]
    public void APathClimbingAboveTheRootDoesNotResolve() =>
        Assert.False(RepositoryPath.TryResolve("src", "../../outside.txt", out _));

    [Theory]
    [InlineData("src/App/a.cs", "src/App", true)]
    [InlineData("src/AppTwo/a.cs", "src/App", false)]
    [InlineData("src/App", "src/App", false)]
    [InlineData("anything", "", true)]
    public void KnowsWhatLiesUnderAFolder(string path, string directory, bool under) =>
        Assert.Equal(under, RepositoryPath.IsUnder(path, directory));

    [Fact]
    public void ListsAFolderAndEveryFolderAboveIt() =>
        Assert.Equal(["a/b", "a", ""], RepositoryPath.SelfAndAncestors("a/b"));
}
