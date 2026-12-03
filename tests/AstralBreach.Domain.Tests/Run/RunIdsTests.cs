using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// A run's ID: its seed and commander, then the stamp it was started with, so two runs of one seed and commander are
/// told apart and a saved ID is accepted only in exactly the form a run is started under.
/// </summary>
public sealed class RunIdsTests
{
    private const ulong Seed = 0x5EED;
    private static readonly CommanderDefId Commander = new("cmd_vanguard");
    private static readonly Guid Stamp = new("5eed0000-0000-4000-8000-0000000000f1");
    private static readonly Guid OtherStamp = new("5eed0000-0000-4000-8000-0000000000f2");

    [Fact]
    public void TwoRunsOfOneSeedAndCommanderStartedWithDifferentStampsHaveDifferentIds()
    {
        Assert.NotEqual(RunIds.For(Seed, Commander, Stamp), RunIds.For(Seed, Commander, OtherStamp));
    }

    [Fact]
    public void ARunsIdNamesItsOwnSeedAndCommander()
    {
        Assert.True(RunIds.Names(RunIds.For(Seed, Commander, Stamp), Seed, Commander));
    }

    [Fact]
    public void ARunsIdNamesNoOtherSeedOrCommander()
    {
        RunId runId = RunIds.For(Seed, Commander, Stamp);

        Assert.False(RunIds.Names(runId, Seed + 1, Commander));
        Assert.False(RunIds.Names(runId, Seed, new CommanderDefId("cmd_other")));
    }

    public static TheoryData<string> IdsNotInTheFormARunStartsUnder()
    {
        string runId = RunIds.For(Seed, Commander, Stamp).Value;
        string unstamped = runId[..^32].TrimEnd('-');
        return new TheoryData<string>
        {
            unstamped,
            $"{unstamped}-",
            $"{unstamped}-{Stamp:D}",
            $"{unstamped}-{Stamp.ToString("N").ToUpperInvariant()}",
            $"{runId}0",
            runId[..^1],
            $" {runId}",
            "run-renamed",
        };
    }

    [Theory]
    [MemberData(nameof(IdsNotInTheFormARunStartsUnder))]
    public void AnIdNotInTheFormARunStartsUnderNamesNoRun(string runId)
    {
        Assert.False(RunIds.Names(new RunId(runId), Seed, Commander));
    }
}
