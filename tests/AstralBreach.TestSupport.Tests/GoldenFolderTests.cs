using Xunit.Sdk;

namespace AstralBreach.TestSupport.Tests;

/// <summary>Each test works in its own temporary folder, so no checked-in golden is ever touched.</summary>
public sealed class GoldenFolderTests : IDisposable
{
    private const string Name = "trace";

    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("astral-golden-folder-tests-");

    private string GoldenPath => Path.Combine(_folder.FullName, $"{Name}.golden.txt");

    private string ActualPath => Path.Combine(_folder.FullName, $"{Name}.actual.txt");

    private GoldenFolder Folder(GoldenMode mode) => new(_folder.FullName, mode);

    public void Dispose() => _folder.Delete(recursive: true);

    [Fact]
    public void OnlyExactlyOneUpdates() => Assert.Equal(GoldenMode.Update, GoldenFolder.ModeFrom("1"));

    /// <summary>Every golden test would pass by rewriting its expectation if any of these updated.</summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("01")]
    [InlineData(" 1")]
    [InlineData("1 ")]
    [InlineData("true")]
    [InlineData("yes")]
    public void AnyOtherValueComparesUnsetIncluded(string? value) => Assert.Equal(GoldenMode.Compare, GoldenFolder.ModeFrom(value));

    [Fact]
    public void AMatchPasses()
    {
        File.WriteAllText(GoldenPath, "one\ntwo\n");

        Folder(GoldenMode.Compare).AssertMatches(Name, ["one", "two"]);

        Assert.False(File.Exists(ActualPath));
    }

    [Fact]
    public void AGoldenWithWindowsLineEndingsMatchesTheSameLines()
    {
        File.WriteAllText(GoldenPath, "one\r\ntwo\r\n");

        Folder(GoldenMode.Compare).AssertMatches(Name, ["one", "two"]);
    }

    [Fact]
    public void AMismatchFailsAndWritesTheActualTextNextToTheGolden()
    {
        File.WriteAllText(GoldenPath, "one\ntwo\n");

        FailException failure = Assert.Throws<FailException>(
            () => Folder(GoldenMode.Compare).AssertMatches(Name, ["one", "three"]));

        Assert.Equal("one\nthree\n", File.ReadAllText(ActualPath));
        Assert.Equal("one\ntwo\n", File.ReadAllText(GoldenPath));
        Assert.Contains("line 2:\n  expected: two\n  actual:   three", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AMissingLineIsAMismatch()
    {
        File.WriteAllText(GoldenPath, "one\ntwo\n");

        Assert.Throws<FailException>(() => Folder(GoldenMode.Compare).AssertMatches(Name, ["one"]));
    }

    [Fact]
    public void AMissingGoldenFailsAndWritesTheActualText()
    {
        Assert.Throws<FailException>(() => Folder(GoldenMode.Compare).AssertMatches(Name, ["one"]));

        Assert.Equal("one\n", File.ReadAllText(ActualPath));
        Assert.False(File.Exists(GoldenPath));
    }

    [Fact]
    public void ALaterMatchRemovesAStaleActualFile()
    {
        File.WriteAllText(GoldenPath, "one\n");
        File.WriteAllText(ActualPath, "an earlier mismatch\n");

        Folder(GoldenMode.Compare).AssertMatches(Name, ["one"]);

        Assert.False(File.Exists(ActualPath));
    }

    [Fact]
    public void UpdatingRewritesOnlyThatGoldenAndRemovesItsStaleActualFile()
    {
        string otherGolden = Path.Combine(_folder.FullName, "other.golden.txt");
        File.WriteAllText(GoldenPath, "old\n");
        File.WriteAllText(ActualPath, "an earlier mismatch\n");
        File.WriteAllText(otherGolden, "untouched\n");

        Folder(GoldenMode.Update).AssertMatches(Name, ["new", "lines"]);

        Assert.Equal("new\nlines\n", File.ReadAllText(GoldenPath));
        Assert.Equal("untouched\n", File.ReadAllText(otherGolden));
        Assert.Equal(["other.golden.txt", $"{Name}.golden.txt"], Directory.GetFiles(_folder.FullName).Select(Path.GetFileName).Order(StringComparer.Ordinal));
    }
}
