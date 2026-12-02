using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Meta;

/// <summary>
/// Recording finished runs on a profile: what a defeat and a victory change, the idempotence of recording a run twice,
/// the highest depth cleared overall and by commander, and the cap on the recent runs.
/// </summary>
public sealed class MetaProfileRecordRunTests
{
    private static readonly DateTimeOffset T0 = new(2026, 11, 29, 6, 0, 0, TimeSpan.Zero);
    private static readonly CommanderDefId Vaelis = new("vaelis");
    private static readonly CommanderDefId Kaelen = new("kaelen");

    private static readonly RunHistoryEntry VaelisDefeat = new(
        new RunIdentity("run-1", 1UL, Vaelis, BattleModeKind.TacticalClash, 2),
        "Vaelis",
        new RunOutcome(false, 2, 3, 1),
        T0);

    private static readonly RunHistoryEntry VaelisWin = new(
        new RunIdentity("run-2", 2UL, Vaelis, BattleModeKind.TacticalClash, 2),
        "Vaelis",
        new RunOutcome(true, 3, 9, 2),
        T0.AddMinutes(10));

    private static readonly RunHistoryEntry KaelenDeepWin = new(
        new RunIdentity("run-3", 3UL, Kaelen, BattleModeKind.RealtimeBlitz, 4),
        "Kaelen",
        new RunOutcome(true, 3, 10, 3),
        T0.AddMinutes(20));

    private static readonly RunHistoryEntry KaelenShallowWin = new(
        new RunIdentity("run-4", 4UL, Kaelen, BattleModeKind.TacticalClash, 1),
        "Kaelen",
        new RunOutcome(true, 3, 8, 1),
        T0.AddMinutes(30));

    [Fact]
    public void AnEmptyProfileHasRecordedNothing()
    {
        MetaProfile profile = MetaProfile.Empty;

        Assert.Null(profile.HighestBreachDepthCleared);
        Assert.Equal(0, profile.TotalRuns);
        Assert.Equal(0, profile.TotalVictories);
        Assert.Empty(profile.RecentRuns);
    }

    [Fact]
    public void ADefeatCountsTheRunButAdvancesNeitherVictoriesNorDepth()
    {
        // Defeat does not advance highest cleared depth or victories.
        MetaProfile profile = MetaProfile.Empty.RecordRun(VaelisDefeat);

        Assert.Equal(1, profile.TotalRuns);
        Assert.Equal(0, profile.TotalVictories);
        Assert.Null(profile.HighestBreachDepthCleared);
        Assert.Empty(profile.HighestDepthByCommander);
    }

    [Fact]
    public void AVictoryUpdatesTheGlobalAndTheCommandersHighestDepth()
    {
        // Victory updates global and per-commander highest depth.
        MetaProfile profile = AfterTheDefeatAndTheWin();

        Assert.Equal(2, profile.TotalRuns);
        Assert.Equal(1, profile.TotalVictories);
        Assert.Equal(2, profile.HighestBreachDepthCleared);
        Assert.Equal(2, profile.HighestDepthByCommander[Vaelis]);
    }

    [Fact]
    public void RecordingTheSameRunAgainIsIdempotent()
    {
        // Re-recording same RunId is idempotent.
        MetaProfile profile = AfterTheDefeatAndTheWin();

        MetaProfile duplicate = profile.RecordRun(VaelisWin);

        Assert.Same(profile, duplicate);
    }

    [Fact]
    public void ASecondCommandersDeeperVictoryRaisesTheGlobalDepthAndKeepsTheFirstCommandersDepth()
    {
        // Second commander victory at higher depth updates global max and keeps first commander's depth.
        MetaProfile profile = AfterTheDefeatAndTheWin().RecordRun(KaelenDeepWin);

        Assert.Equal(4, profile.HighestBreachDepthCleared);
        Assert.Equal(4, profile.HighestDepthByCommander[Kaelen]);
        Assert.Equal(2, profile.HighestDepthByCommander[Vaelis]);
    }

    [Fact]
    public void ALowerDepthVictoryDoesNotDowngradeACommandersHighestDepth()
    {
        // Lower-depth victory for kaelen does not downgrade highest depth.
        MetaProfile profile = AfterTheDefeatAndTheWin().RecordRun(KaelenDeepWin).RecordRun(KaelenShallowWin);

        Assert.Equal(4, profile.HighestDepthByCommander[Kaelen]);
    }

    [Fact]
    public void RecentRunsAreCappedWhileTotalRunsKeepsCounting()
    {
        // Cap RecentRuns at MaxRecentRuns (20) while TotalRuns keeps incrementing.
        MetaProfile profile = AfterTheDefeatAndTheWin().RecordRun(KaelenDeepWin).RecordRun(KaelenShallowWin);
        for (int i = 5; i <= 25; i++)
        {
            profile = profile.RecordRun(new RunHistoryEntry(
                new RunIdentity($"run-{i}", (ulong)i, Vaelis, BattleModeKind.TacticalClash, 0),
                "Vaelis",
                new RunOutcome(false, 1, 1, 0),
                T0.AddMinutes(i)));
        }

        Assert.Equal(25, profile.TotalRuns);
        Assert.Equal(MetaProfile.MaxRecentRuns, profile.RecentRuns.Count);
        Assert.Equal("run-25", profile.RecentRuns[0].Identity.RunId);
        Assert.Equal("run-6", profile.RecentRuns[^1].Identity.RunId);
    }

    private static MetaProfile AfterTheDefeatAndTheWin() => MetaProfile.Empty.RecordRun(VaelisDefeat).RecordRun(VaelisWin);
}
