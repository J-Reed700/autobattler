using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Meta;

/// <summary>
/// Recording finished runs on a profile: totals, streaks, commander records, idempotence, recent cap, and top-50 leaderboard retention.
/// </summary>
public sealed class MetaProfileRecordRunTests
{
    private static readonly DateTimeOffset T0 = new(2026, 11, 29, 6, 0, 0, TimeSpan.Zero);
    private static readonly CommanderDefId Vaelis = new("vaelis");
    private static readonly CommanderDefId Kaelen = new("kaelen");
    private static readonly CardDefId Strike = new("card_strike");
    private static readonly RelicDefId Relic = new("relic_starter");

    private static readonly RunHistoryEntry VaelisDefeat = DefeatEntry("run-1", 1UL, Vaelis, 2, 0);
    private static readonly RunHistoryEntry VaelisWin = WinEntry("run-2", 2UL, Vaelis, BattleModeKind.TacticalClash, 2, 10);
    private static readonly RunHistoryEntry KaelenDeepWin = WinEntry("run-3", 3UL, Kaelen, BattleModeKind.RealtimeBlitz, 4, 20);
    private static readonly RunHistoryEntry KaelenShallowWin = WinEntry("run-4", 4UL, Kaelen, BattleModeKind.TacticalClash, 1, 30);

    [Fact]
    public void AnEmptyProfileHasRecordedNothing()
    {
        MetaProfile profile = MetaProfile.Empty;

        Assert.Null(profile.HighestBreachDepthCleared);
        Assert.Equal(0, profile.TotalRuns);
        Assert.Equal(0, profile.TotalVictories);
        Assert.Equal(0, profile.BestScore);
        Assert.Null(profile.BestGrade);
        Assert.Equal(WinStreaks.Empty, profile.Streaks);
        Assert.Empty(profile.RecentRuns);
        Assert.Empty(profile.LeaderboardRuns);
    }

    [Fact]
    public void ADefeatCountsTheRunResetsCurrentStreakAndAdvancesNeitherVictoriesNorDepth()
    {
        MetaProfile profile = MetaProfile.Empty.RecordRun(VaelisWin).RecordRun(VaelisDefeat);

        Assert.Equal(2, profile.TotalRuns);
        Assert.Equal(1, profile.TotalVictories);
        Assert.Equal(new WinStreaks(Current: 0, Best: 1), profile.Streaks);
        Assert.Equal(2, profile.CommanderRecords[Vaelis].Runs);
        Assert.Equal(1, profile.CommanderRecords[Vaelis].Victories);
        Assert.Equal(12, profile.CommanderRecords[Vaelis].TotalBattlesWon);
        Assert.Equal(3, profile.CommanderRecords[Vaelis].TotalElitesDefeated);
    }

    [Fact]
    public void ConsecutiveVictoriesBuildWinStreak()
    {
        MetaProfile profile = MetaProfile.Empty
            .RecordRun(VaelisWin)
            .RecordRun(KaelenDeepWin)
            .RecordRun(VaelisDefeat)
            .RecordRun(KaelenShallowWin);

        Assert.Equal(new WinStreaks(Current: 1, Best: 2), profile.Streaks);
    }

    [Fact]
    public void AVictoryUpdatesTheGlobalAndTheCommandersHighestDepth()
    {
        MetaProfile profile = AfterTheDefeatAndTheWin();

        Assert.Equal(2, profile.TotalRuns);
        Assert.Equal(1, profile.TotalVictories);
        Assert.Equal(2, profile.HighestBreachDepthCleared);
        Assert.Equal(2, profile.HighestDepthByCommander[Vaelis]);
        Assert.Equal(1, profile.RankOf(VaelisWin.Identity.RunId));
        Assert.Equal(2, profile.RankOf(VaelisDefeat.Identity.RunId));
    }

    [Fact]
    public void RecordingTheSameRunAgainIsIdempotent()
    {
        MetaProfile profile = AfterTheDefeatAndTheWin();

        MetaProfile duplicate = profile.RecordRun(VaelisWin);

        Assert.Same(profile, duplicate);
    }

    [Fact]
    public void ASecondCommandersDeeperVictoryRaisesTheGlobalDepthAndKeepsTheFirstCommandersDepth()
    {
        MetaProfile profile = AfterTheDefeatAndTheWin().RecordRun(KaelenDeepWin);

        Assert.Equal(4, profile.HighestBreachDepthCleared);
        Assert.Equal(4, profile.HighestDepthByCommander[Kaelen]);
        Assert.Equal(2, profile.HighestDepthByCommander[Vaelis]);
        Assert.Equal(KaelenDeepWin.Identity.RunId, profile.LeaderboardRuns[0].Identity.RunId);
    }

    [Fact]
    public void ALowerDepthVictoryDoesNotDowngradeACommandersHighestDepth()
    {
        MetaProfile profile = AfterTheDefeatAndTheWin().RecordRun(KaelenDeepWin).RecordRun(KaelenShallowWin);

        Assert.Equal(4, profile.HighestDepthByCommander[Kaelen]);
    }

    [Fact]
    public void RecentRunsAreCappedAt20WhileTop50LeaderboardRunsSurvive75LowScoringRuns()
    {
        MetaProfile profile = AfterTheDefeatAndTheWin().RecordRun(KaelenDeepWin).RecordRun(KaelenShallowWin);
        for (int i = 5; i <= 80; i++)
        {
            RunHistoryEntry entry = DefeatEntry($"run-{i}", (ulong)i, Vaelis, 0, i);
            profile = profile.RecordRun(entry with { Outcome = new RunOutcome(false, 1, BattlesWon: 1, ElitesDefeated: 0, FloorsCleared: 1) });
        }

        Assert.Equal(80, profile.TotalRuns);
        Assert.Equal(MetaProfile.MaxRecentRuns, profile.RecentRuns.Count);
        Assert.Equal(MetaProfile.MaxLeaderboardRuns, profile.LeaderboardRuns.Count);
        Assert.Equal(new RunId("run-80"), profile.RecentRuns[0].Identity.RunId);
        Assert.Equal(1, profile.RankOf(KaelenDeepWin.Identity.RunId));
        Assert.Equal(2, profile.RankOf(VaelisWin.Identity.RunId));
        Assert.Null(profile.RankOf(new RunId("run-5")));
    }

    private static MetaProfile AfterTheDefeatAndTheWin() => MetaProfile.Empty.RecordRun(VaelisDefeat).RecordRun(VaelisWin);

    private static RunHistoryEntry WinEntry(string id, ulong seed, CommanderDefId commander, BattleModeKind mode, int depth, int minutes) => new(
        new RunIdentity(new RunId(id), seed, commander, mode, depth),
        new RunOutcome(true, 3, depth == 4 ? 10 : 9, depth == 4 ? 3 : 2, depth == 4 ? 20 : 18),
        new RunPerformance(70, 80, FinalSalvage: 50, DeckSize: 2, UpgradedCards: 0, EnchantedCards: 0, EquippedGearCount: 0),
        new RunBuildSummary([Relic], [Strike, Strike]),
        T0.AddMinutes(minutes));

    private static RunHistoryEntry DefeatEntry(
        string id, ulong seed, CommanderDefId commander, int depth, int minutes) => new(
        new RunIdentity(new RunId(id), seed, commander, BattleModeKind.TacticalClash, depth),
        new RunOutcome(false, ActReached: 2, BattlesWon: 3, ElitesDefeated: 1, FloorsCleared: 6),
        new RunPerformance(0, 80, FinalSalvage: 50, DeckSize: 2, UpgradedCards: 0, EnchantedCards: 0, EquippedGearCount: 0),
        new RunBuildSummary([Relic], [Strike, Strike]),
        T0.AddMinutes(minutes));
}
