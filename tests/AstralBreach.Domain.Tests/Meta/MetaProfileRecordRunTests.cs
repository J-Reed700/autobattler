using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run;

namespace AstralBreach.Domain.Tests.Meta;

/// <summary>
/// Recording finished runs on a profile: totals, streaks, lifetime commander/mode/milestone records,
/// idempotence, exact 20 recent cap, and top-50 leaderboard retention.
/// </summary>
public sealed class MetaProfileRecordRunTests
{
    private static readonly TestContent Catalog = MetaProfileParts.Content;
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
        Assert.Null(profile.BestScore);
        Assert.Null(profile.BestGrade);
        Assert.Equal(WinStreaks.Empty, profile.Streaks);
        Assert.Equal(CareerRecords.Empty, profile.CareerRecords);
        Assert.Empty(profile.ModeRecords);
        Assert.Empty(profile.RecentRuns);
        Assert.Empty(profile.LeaderboardRuns);
    }

    [Fact]
    public void ADefeatCountsTheRunResetsCurrentStreakAndAdvancesNeitherVictoriesNorDepth()
    {
        MetaProfile profile = MetaProfile.Empty.RecordRun(VaelisWin, Catalog).RecordRun(VaelisDefeat, Catalog);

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
            .RecordRun(VaelisWin, Catalog)
            .RecordRun(KaelenDeepWin, Catalog)
            .RecordRun(VaelisDefeat, Catalog)
            .RecordRun(KaelenShallowWin, Catalog);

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
        Assert.True(profile.HasClearedDepth(Vaelis, 2));
        Assert.False(profile.HasClearedDepth(Vaelis, 0));
        Assert.Equal(1, profile.RankOf(VaelisWin.Identity.RunId));
        Assert.Equal(2, profile.RankOf(VaelisDefeat.Identity.RunId));
    }

    [Fact]
    public void RecordingTheSameRunAgainIsIdempotent()
    {
        MetaProfile profile = AfterTheDefeatAndTheWin();

        MetaProfile duplicate = profile.RecordRun(VaelisWin, Catalog);

        Assert.Same(profile, duplicate);
    }

    [Fact]
    public void ASecondCommandersDeeperVictoryRaisesTheGlobalDepthAndKeepsTheFirstCommandersDepth()
    {
        MetaProfile profile = AfterTheDefeatAndTheWin().RecordRun(KaelenDeepWin, Catalog);

        Assert.Equal(4, profile.HighestBreachDepthCleared);
        Assert.Equal(4, profile.HighestDepthByCommander[Kaelen]);
        Assert.Equal(2, profile.HighestDepthByCommander[Vaelis]);
        Assert.Equal(KaelenDeepWin.Identity.RunId, profile.LeaderboardRuns[0].Identity.RunId);
    }

    [Fact]
    public void ALowerDepthVictoryDoesNotDowngradeACommandersHighestDepthAndKeepsAllClearedDepths()
    {
        MetaProfile profile = AfterTheDefeatAndTheWin().RecordRun(KaelenDeepWin, Catalog).RecordRun(KaelenShallowWin, Catalog);

        Assert.Equal(4, profile.HighestDepthByCommander[Kaelen]);
        Assert.Equal<int>([1, 4], profile.CommanderRecords[Kaelen].ClearedDepths);
    }

    [Fact]
    public void KeepsExactRecentWindowAndTopLeaderboardWhilePreservingLifetimeRecordsBeyondWindow()
    {
        RunHistoryEntry recordSetter = AgedOutRecordSetter();
        MetaProfile profile = BuildAgedOutProfile(recordSetter);

        Assert.Equal(MetaProfile.MaxRecentRuns, profile.RecentRuns.Count);
        Assert.Equal(MetaProfile.MaxLeaderboardRuns, profile.LeaderboardRuns.Count);
        Assert.Equal(MetaProfile.MaxRecentRuns + MetaProfile.MaxLeaderboardRuns, profile.RecordedRuns.Count);
        Assert.Equal(new RunId($"recent-loss-{MetaProfile.MaxRecentRuns + 1:D2}"), profile.RecentRuns[0].Identity.RunId);
        Assert.Equal(new RunId("recent-loss-02"), profile.RecentRuns[^1].Identity.RunId);
        Assert.False(profile.HasRecordedRun(new RunId("recent-loss-01")));
        Assert.False(profile.HasRecordedRun(recordSetter.Identity.RunId));

        // Lifetime records survive after recordSetter ages out of Retained/Recent/Leaderboard windows.
        Assert.Equal((9, recordSetter.Identity.RunId), (profile.CareerRecords.MostElites!.Value, profile.CareerRecords.MostElites.RunId));
        Assert.Equal(100, profile.CareerRecords.CleanestVictory!.Value);
        Assert.Equal(2, profile.CareerRecords.LeanestVictory!.Value);
        Assert.Equal(7, profile.CareerRecords.BiggestRelicHoard!.Value);
        Assert.Equal(950, profile.CareerRecords.HighestSalvage!.Value);
        Assert.Equal<int>([0], profile.CommanderRecords[Vaelis].ClearedDepths);
        Assert.Equal(
            (MetaProfile.MaxLeaderboardRuns + MetaProfile.MaxRecentRuns + 1, MetaProfile.MaxLeaderboardRuns),
            (profile.ModeRecords[BattleModeKind.TacticalClash].Runs, profile.ModeRecords[BattleModeKind.TacticalClash].Victories));
        Assert.Equal((1, 1), (profile.ModeRecords[BattleModeKind.RealtimeBlitz].Runs, profile.ModeRecords[BattleModeKind.RealtimeBlitz].Victories));
    }

    [Fact]
    public void AMilestoneTieGoesToTheHigherScoringRunWhicheverWasRecordedFirst()
    {
        RunHistoryEntry blitzWin = WinEntry("run-blitz", 5UL, Vaelis, BattleModeKind.RealtimeBlitz, 2, 40);
        RunHistoryEntry clashWin = WinEntry("run-clash", 6UL, Kaelen, BattleModeKind.TacticalClash, 2, 50);
        Assert.Equal(blitzWin.Identity.BreachDepth, clashWin.Identity.BreachDepth);
        Assert.Equal(blitzWin.Performance.DeckSize, clashWin.Performance.DeckSize);
        Assert.True(blitzWin.Score.TotalScore > clashWin.Score.TotalScore);

        MetaProfile higherFirst = MetaProfile.Empty.RecordRun(blitzWin, Catalog).RecordRun(clashWin, Catalog);
        MetaProfile higherLast = MetaProfile.Empty.RecordRun(clashWin, Catalog).RecordRun(blitzWin, Catalog);

        // DeepestVictory ties through PickHigher, LeanestVictory through PickLower.
        Assert.Equal(blitzWin.Identity.RunId, higherFirst.CareerRecords.DeepestVictory!.RunId);
        Assert.Equal(blitzWin.Identity.RunId, higherLast.CareerRecords.DeepestVictory!.RunId);
        Assert.Equal(blitzWin.Identity.RunId, higherFirst.CareerRecords.LeanestVictory!.RunId);
        Assert.Equal(blitzWin.Identity.RunId, higherLast.CareerRecords.LeanestVictory!.RunId);
    }

    [Fact]
    public void GradeCountsCoverTheLeaderboardNotEveryRetainedRun()
    {
        MetaProfile profile = BuildAgedOutProfile(AgedOutRecordSetter());
        Assert.True(profile.RecordedRuns.Count > profile.LeaderboardRuns.Count);

        IReadOnlyDictionary<RunGrade, int> counts = profile.LeaderboardGradeCounts();

        Assert.Equal(RunGrades.AllDescending.Length, counts.Count);
        foreach (RunGrade grade in RunGrades.AllDescending)
        {
            Assert.Equal(profile.LeaderboardRuns.Count(run => run.Score.Grade == grade), counts[grade]);
        }
    }

    private static RunHistoryEntry AgedOutRecordSetter() => RunHistoryEntry.Create(
        new RunIdentity(new RunId("aged-record-setter"), 999UL, Vaelis, BattleModeKind.RealtimeBlitz, 0),
        new RunOutcome(true, RunActs.Total, BattlesWon: 10, ElitesDefeated: 9, FloorsCleared: 18),
        new RunPerformance(80, 80, FinalSalvage: 950, DeckSize: 2, UpgradedCards: 0, EnchantedCards: 0, EquippedGearCount: 0),
        new RunBuildSummary([.. Enumerable.Repeat(Relic, 7)], [Strike, Strike]),
        T0);

    private static MetaProfile BuildAgedOutProfile(RunHistoryEntry recordSetter)
    {
        MetaProfile profile = MetaProfile.Empty.RecordRun(recordSetter, Catalog);
        for (int i = 1; i <= MetaProfile.MaxLeaderboardRuns; i++)
        {
            RunHistoryEntry topWin = RunHistoryEntry.Create(
                new RunIdentity(new RunId($"top-{i:D2}"), (ulong)i, Kaelen, BattleModeKind.TacticalClash, 5),
                new RunOutcome(true, RunActs.Total, BattlesWon: 12, ElitesDefeated: 2, FloorsCleared: 20),
                new RunPerformance(70, 80, FinalSalvage: 200, DeckSize: 12, UpgradedCards: 4, EnchantedCards: 2, EquippedGearCount: 4),
                new RunBuildSummary([Relic], [.. Enumerable.Repeat(Strike, 12)]),
                T0.AddMinutes(i));
            profile = profile.RecordRun(topWin, Catalog);
        }

        for (int i = 1; i <= MetaProfile.MaxRecentRuns + 1; i++)
        {
            RunHistoryEntry template = DefeatEntry($"recent-loss-{i:D2}", (ulong)(1000 + i), Vaelis, 0, 100 + i);
            profile = profile.RecordRun(RunHistoryEntry.Create(
                template.Identity,
                new RunOutcome(false, 1, BattlesWon: 1, ElitesDefeated: 0, FloorsCleared: 1),
                template.Performance,
                template.Build,
                template.CompletedAtUtc), Catalog);
        }

        return profile;
    }

    private static MetaProfile AfterTheDefeatAndTheWin() => MetaProfile.Empty.RecordRun(VaelisDefeat, Catalog).RecordRun(VaelisWin, Catalog);

    private static RunHistoryEntry WinEntry(string id, ulong seed, CommanderDefId commander, BattleModeKind mode, int depth, int minutes) =>
        RunHistoryEntry.Create(
            new RunIdentity(new RunId(id), seed, commander, mode, depth),
            new RunOutcome(true, 3, depth == 4 ? 10 : 9, depth == 4 ? 3 : 2, depth == 4 ? 20 : 18),
            new RunPerformance(70, 80, FinalSalvage: 50, DeckSize: 2, UpgradedCards: 0, EnchantedCards: 0, EquippedGearCount: 0),
            new RunBuildSummary([Relic], [Strike, Strike]),
            T0.AddMinutes(minutes));

    private static RunHistoryEntry DefeatEntry(
        string id, ulong seed, CommanderDefId commander, int depth, int minutes) =>
        RunHistoryEntry.Create(
            new RunIdentity(new RunId(id), seed, commander, BattleModeKind.TacticalClash, depth),
            new RunOutcome(false, ActReached: 2, BattlesWon: 3, ElitesDefeated: 1, FloorsCleared: 6),
            new RunPerformance(0, 80, FinalSalvage: 50, DeckSize: 2, UpgradedCards: 0, EnchantedCards: 0, EquippedGearCount: 0),
            new RunBuildSummary([Relic], [Strike, Strike]),
            T0.AddMinutes(minutes));
}
