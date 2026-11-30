using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

public sealed class ViolationTests
{
    /// <summary>A sibling folder that only starts like the root is not inside it.</summary>
    [Theory]
    [InlineData("tests/AstralBreach.Architecture.Tests/Scanner/X.cs", true)]
    [InlineData("tests/AstralBreach.Architecture.Tests/", true)]
    [InlineData("tests/AstralBreach.Architecture.Tests.Extra/X.cs", false)]
    [InlineData("src/AstralBreach.Domain/X.cs", false)]
    public void IsInTakesTheFolderBoundary(string path, bool inside) =>
        Assert.Equal(inside, new Violation(RuleNames.FileLength, path, "(file)", "x").IsIn(SourceTree.ArchitectureTestsRoot));
}
