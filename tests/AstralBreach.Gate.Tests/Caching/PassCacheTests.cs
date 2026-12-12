using AstralBreach.Gate.Caching;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Fingerprints;

namespace AstralBreach.Gate.Tests.Caching;

public sealed class PassCacheTests : IDisposable
{
    private static readonly StepId Step = new("test-domain");
    private static readonly Fingerprint Inputs = new("0123abcd");
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("astral-gate-cache.");

    public void Dispose() => _directory.Delete(recursive: true);

    private PassCache Cache() => new(_directory.FullName);

    private static PassRecord Pass() => new(Step, Inputs, new DateTimeOffset(2026, 12, 11, 9, 30, 0, TimeSpan.Zero), TimeSpan.FromSeconds(4.5), "/work/tree", "abc123");

    [Fact]
    public void NothingRecordedIsAMiss() => Assert.IsType<CacheMiss>(Cache().Lookup(Step, Inputs));

    [Fact]
    public void ARecordedPassIsAHitOnTheSameStepAndInputsOnly()
    {
        Cache().Record(Pass());

        CacheHit hit = Assert.IsType<CacheHit>(Cache().Lookup(Step, Inputs));
        Assert.Equal(Pass(), hit.Pass);
        Assert.IsType<CacheMiss>(Cache().Lookup(Step, new Fingerprint("ffff")));
        Assert.IsType<CacheMiss>(Cache().Lookup(new StepId("test-art"), Inputs));
    }

    [Theory]
    [InlineData("garbage")]
    [InlineData("step=test-domain\nfingerprint=0123abcd")]
    [InlineData("step=test-art\nfingerprint=0123abcd\npassed=2026-12-11T09:30:00.0000000+00:00\nseconds=4.5\nworktree=w\ncommit=c")]
    [InlineData("step=test-domain\nfingerprint=0123abcd\npassed=yesterday\nseconds=4.5\nworktree=w\ncommit=c")]
    [InlineData("step=test-domain\nstep=test-domain\nfingerprint=0123abcd\npassed=2026-12-11T09:30:00.0000000+00:00\nseconds=4.5\nworktree=w\ncommit=c")]
    public void AnEntryThatDoesNotReadBackAsThePassIsDamaged(string text)
    {
        string path = Path.Combine(_directory.FullName, Step.Value, Inputs.Value);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);

        DamagedEntry damaged = Assert.IsType<DamagedEntry>(Cache().Lookup(Step, Inputs));
        Assert.Equal(path, damaged.Path);
    }

    [Fact]
    public void RecordingAgainReplacesTheEntryAndLeavesNoTemporaryFile()
    {
        Cache().Record(Pass());
        Cache().Record(Pass() with { Commit = "def456" });

        Assert.Equal("def456", Assert.IsType<CacheHit>(Cache().Lookup(Step, Inputs)).Pass.Commit);
        Assert.Single(Directory.GetFiles(Path.Combine(_directory.FullName, Step.Value)));
    }
}
