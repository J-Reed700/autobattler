using Xunit.Sdk;

namespace AstralBreach.TestSupport.Tests;

/// <summary>
/// The tests that set <see cref="GoldenFolder.UpdateVariable"/> work in a temporary folder and put the variable back
/// afterwards. Nothing else in this project reads it, and the tests of one class never run at the same time.
/// </summary>
public sealed class GoldenFileTests : IDisposable
{
    private const string Name = "trace";

    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("astral-golden-file-tests-");
    private readonly string? _updateValue = Environment.GetEnvironmentVariable(GoldenFolder.UpdateVariable);

    private string GoldenPath => Path.Combine(_folder.FullName, $"{Name}.golden.txt");

    public void Dispose()
    {
        Environment.SetEnvironmentVariable(GoldenFolder.UpdateVariable, _updateValue);
        _folder.Delete(recursive: true);
    }

    [Fact]
    public void WithTheVariableUnsetAMismatchFailsAndLeavesTheGoldenAsItWas()
    {
        File.WriteAllText(GoldenPath, "expected\n");
        Environment.SetEnvironmentVariable(GoldenFolder.UpdateVariable, null);

        Assert.Throws<FailException>(() => GoldenFile.AssertMatchesIn(_folder.FullName, Name, ["actual"]));
        Assert.Equal("expected\n", File.ReadAllText(GoldenPath));
    }

    [Fact]
    public void WithTheVariableSetToOneTheGoldenIsRewritten()
    {
        File.WriteAllText(GoldenPath, "expected\n");
        Environment.SetEnvironmentVariable(GoldenFolder.UpdateVariable, "1");

        GoldenFile.AssertMatchesIn(_folder.FullName, Name, ["actual"]);

        Assert.Equal("actual\n", File.ReadAllText(GoldenPath));
    }

    [Fact]
    public void ATestProjectThatDoesNotExistFailsRatherThanCreatingAStrayGolden()
    {
        const string missingProject = "AstralBreach.NoSuchProject.Tests";

        Assert.Throws<DirectoryNotFoundException>(() => GoldenFile.AssertMatches(missingProject, "trace", ["one"]));
        Assert.False(Directory.Exists(Path.Combine(RepositoryRoot.Find(), "tests", missingProject)));
    }

    [Fact]
    public void TheRepositoryRootHoldsTheSolutionFile()
    {
        Assert.True(File.Exists(Path.Combine(RepositoryRoot.Find(), "AstralBreach.slnx")));
    }
}
