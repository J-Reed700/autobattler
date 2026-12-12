using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Tests.Support;

namespace AstralBreach.Gate.Tests.Inputs;

public sealed class InputSpecTests
{
    private static MemorySnapshot Files() => MemorySnapshot.Of(
        ("data/units.json", "[]"),
        ("data/sub/cards.json", "[]"),
        ("database.txt", "not data"),
        ("tools/goldens/A.golden.txt", "a"),
        ("tools/goldens/A.actual.txt", "scratch"),
        ("tools/goldens/deeper/B.golden.txt", "b"),
        ("src/directory.build.props", "<Project />"),
        ("src/App/App.csproj", "<Project />"));

    [Fact]
    public void AFolderClaimsAndReadsEveryFileUnderItAndNothingBeside()
    {
        var folder = new DirectoryInput("data");

        Assert.True(folder.Claims("data/sub/cards.json"));
        Assert.False(folder.Claims("database.txt"));
        Assert.Equal(2, folder.FingerprintLines(Files()).Count());
    }

    [Fact]
    public void AFileClaimsOnlyItselfAndReadsNothingWhileAbsent()
    {
        Assert.True(new FileInput("database.txt").Claims("database.txt"));
        Assert.False(new FileInput("database.txt").Claims("database.txt.bak"));
        Assert.Empty(new FileInput("missing.txt").FingerprintLines(Files()));
    }

    [Fact]
    public void AListingReadsNamesNotContentsOfMatchingFilesDirectlyInItsFolder()
    {
        var listing = new ListingInput("tools/goldens", ".golden.txt");

        Assert.Equal(["name tools/goldens/A.golden.txt"], listing.FingerprintLines(Files()));
        Assert.False(listing.Claims("tools/goldens/A.actual.txt"));
        Assert.False(listing.Claims("tools/goldens/deeper/B.golden.txt"));
    }

    [Fact]
    public void BuildFilesMatchWhateverTheirCaseAndOnlyInTheirOwnFolder()
    {
        var buildFiles = new BuildFilesInput("src");

        Assert.True(buildFiles.Claims("src/directory.build.props"));
        Assert.True(buildFiles.Claims("src/.editorconfig"));
        Assert.True(buildFiles.Claims("src/Directory.Build.rsp"));
        Assert.False(buildFiles.Claims("src/App/Directory.Build.props"));
        Assert.False(buildFiles.Claims("src/App/App.csproj"));
        Assert.Single(buildFiles.FingerprintLines(Files()));
    }

    [Fact]
    public void ContentLinesChangeWithTheContentAndNameLinesDoNot()
    {
        MemorySnapshot edited = MemorySnapshot.Of(("tools/goldens/A.golden.txt", "changed"));
        MemorySnapshot original = MemorySnapshot.Of(("tools/goldens/A.golden.txt", "a"));

        Assert.NotEqual(new FileInput("tools/goldens/A.golden.txt").FingerprintLines(original), new FileInput("tools/goldens/A.golden.txt").FingerprintLines(edited));
        Assert.Equal(new ListingInput("tools/goldens", ".golden.txt").FingerprintLines(original), new ListingInput("tools/goldens", ".golden.txt").FingerprintLines(edited));
    }
}
