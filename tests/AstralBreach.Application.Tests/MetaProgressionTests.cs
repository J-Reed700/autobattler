using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class MetaProgressionTests
{
    private static readonly CommanderDefId Vaelis = new("vaelis");
    private static readonly CosmeticDefId Crown = new("cos_crown_scrapyard_halo");
    private static readonly JsonContentCatalog Catalog = ShippedContent.Catalog;
    private static readonly DateTimeOffset FinishedAt = new(2026, 11, 28, 12, 0, 0, TimeSpan.Zero);

    /// <summary>A Breach Depth above 0, so a history entry that drops the depth shows.</summary>
    private const int LostRunDepth = 2;

    private const int LostRunRotation = 7;
    private const int WonRunRotation = 1;

    [Fact]
    public void LoadWithoutASaveStartsFromAnEmptyProfile()
    {
        var repository = new InMemoryMetaRepository();

        MetaProgressionLoad load = MetaProgression.Load(repository, Catalog);

        Assert.Equal(SaveLoadStatus.NotFound, load.SaveStatus);
        Assert.Null(load.Diagnostic);
        AssertEmpty(load.Progression.GetSnapshot());
        Assert.Equal(0, repository.SaveCount);
    }

    /// <summary>The unusable save is reported and left alone until the player's first change replaces it.</summary>
    [Fact]
    public void LoadReportsAnUnusableSaveAndStartsAfreshUntilTheFirstChangeReplacesIt()
    {
        var repository = new InMemoryMetaRepository();
        repository.HoldUnusableSave("truncated json");

        MetaProgressionLoad load = MetaProgression.Load(repository, Catalog);

        Assert.Equal(SaveLoadStatus.Corrupt, load.SaveStatus);
        Assert.Equal("truncated json", load.Diagnostic);
        AssertEmpty(load.Progression.GetSnapshot());
        Assert.Equal(0, repository.SaveCount);

        load.Progression.UnlockCosmetic(Crown);

        Assert.Equal(1, repository.SaveCount);
        Assert.Equal([Crown], repository.Saved!.UnlockedCosmeticIds);
    }

    /// <summary>An unsaved progression keeps its changes, and nothing it changes reaches another.</summary>
    [Fact]
    public void AnUnsavedProgressionStartsEmptyAndKeepsItsChangesToItself()
    {
        MetaProgression unsaved = MetaProgression.Unsaved(Catalog);
        AssertEmpty(unsaved.GetSnapshot());

        unsaved.UnlockCosmetic(Crown);
        unsaved.EquipCosmetic(Vaelis, Crown);

        Assert.Equal(Crown, unsaved.GetSnapshot().Cosmetics.EquippedFor(Vaelis)[CosmeticSlot.Crown]);
        AssertEmpty(MetaProgression.Unsaved(Catalog).GetSnapshot());
    }

    [Fact]
    public void LoadSnapshotsTheSavedRecordsHistoryAndCosmetics()
    {
        var repository = new InMemoryMetaRepository();
        var cmd = Catalog.GetCommander(Vaelis);
        var entry = RunHistoryEntry.Create(
            new RunIdentity(RunIds.For(42UL, Vaelis, TestHelpers.RunStamp), 42UL, Vaelis, BattleModeKind.RealtimeBlitz, 3),
            new RunOutcome(true, 3, 9, 2, 18),
            new RunPerformance(60, 75, 110, cmd.StartingKit.DeckCardIds.Count, 2, 1, 1),
            new RunBuildSummary([cmd.StartingKit.RelicId], cmd.StartingKit.DeckCardIds),
            FinishedAt);
        repository.Save(MetaProfile.Empty.RecordRun(entry, Catalog).UnlockCosmetic(Crown).EquipCosmetic(Vaelis, Catalog.GetCosmetic(Crown)));

        MetaSnapshot meta = MetaProgression.Load(repository, Catalog).Progression.GetSnapshot();

        Assert.Equal(1, meta.Records.TotalRuns);
        Assert.Equal(1, meta.Records.TotalVictories);
        Assert.Equal(3, meta.Records.HighestBreachDepthCleared);
        Assert.Equal(3, meta.Records.HighestDepthByCommander[Vaelis]);
        RunHistorySnapshot run = Assert.Single(meta.RecentRuns);
        Assert.Equal(new RunSettingsSnapshot(entry.Identity.RunId, 42UL, BattleModeKind.RealtimeBlitz, 3), run.Settings);
        Assert.Equal((Vaelis, FinishedAt), (run.CommanderId, run.CompletedAtUtc));
        Assert.Equal(new RunOutcomeSnapshot(Victory: true, ActReached: 3, BattlesWon: 9, ElitesDefeated: 2, FloorsCleared: 18, VictoryTier: RunVictoryTier.Standard), run.Outcome);
        Assert.Single(meta.Leaderboard);
        Assert.Equal(1, meta.Leaderboard[0].OverallRank);
        Assert.True(meta.Cosmetics.IsUnlocked(Crown));
        Assert.Equal(Crown, meta.Cosmetics.EquippedFor(Vaelis)[CosmeticSlot.Crown]);
    }

    /// <summary>The snapshot names the profile's cap on its history, which the leaderboard shows.</summary>
    [Fact]
    public void TheSnapshotSaysHowManyOfTheLatestRunsTheHistoryKeeps()
    {
        MetaSnapshot meta = MetaProgression.Unsaved(Catalog).GetSnapshot();

        Assert.Equal(MetaProfile.MaxRecentRuns, meta.Limits.MaxRecentRuns);
        Assert.Equal(MetaProfile.MaxLeaderboardRuns, meta.Limits.MaxLeaderboardRuns);
    }

    [Fact]
    public void UnlockingACosmeticSavesItOnce()
    {
        var repository = new InMemoryMetaRepository();
        MetaProgression progression = MetaProgression.Load(repository, Catalog).Progression;

        progression.UnlockCosmetic(Crown);
        progression.UnlockCosmetic(Crown);

        Assert.True(progression.GetSnapshot().Cosmetics.IsUnlocked(Crown));
        Assert.Equal(1, repository.SaveCount);
        Assert.Equal([Crown], repository.Saved!.UnlockedCosmeticIds);
    }

    [Fact]
    public void EquippingAnUnlockedCosmeticPutsItOnAndAnEmptySlotTakesItOff()
    {
        var repository = new InMemoryMetaRepository();
        MetaProgression progression = MetaProgression.Load(repository, Catalog).Progression;
        progression.UnlockCosmetic(Crown);

        progression.EquipCosmetic(Vaelis, Crown);

        Assert.Equal(Crown, progression.GetSnapshot().Cosmetics.EquippedFor(Vaelis)[CosmeticSlot.Crown]);
        Assert.Equal(2, repository.SaveCount);

        progression.ClearCosmetic(Vaelis, CosmeticSlot.Crown);

        Assert.Empty(progression.GetSnapshot().Cosmetics.EquippedFor(Vaelis));
        Assert.True(progression.GetSnapshot().Cosmetics.IsUnlocked(Crown));
        Assert.Equal(3, repository.SaveCount);
    }

    [Fact]
    public void EquippingWhatASlotAlreadyHoldsDoesNotSave()
    {
        var repository = new InMemoryMetaRepository();
        MetaProgression progression = MetaProgression.Load(repository, Catalog).Progression;
        progression.UnlockCosmetic(Crown);
        progression.EquipCosmetic(Vaelis, Crown);
        int savesBefore = repository.SaveCount;

        progression.EquipCosmetic(Vaelis, Crown);
        progression.ClearCosmetic(Vaelis, CosmeticSlot.Aura);

        Assert.Equal(savesBefore, repository.SaveCount);
        Assert.Equal(Crown, progression.GetSnapshot().Cosmetics.EquippedFor(Vaelis)[CosmeticSlot.Crown]);
    }

    [Fact]
    public void EquippingALockedCosmeticIsRejected()
    {
        var repository = new InMemoryMetaRepository();
        MetaProgression progression = MetaProgression.Load(repository, Catalog).Progression;

        Assert.Throws<InvalidOperationException>(() => progression.EquipCosmetic(Vaelis, Crown));

        Assert.False(progression.GetSnapshot().Cosmetics.IsUnlocked(Crown));
        Assert.Empty(progression.GetSnapshot().Cosmetics.EquippedFor(Vaelis));
        Assert.Equal(0, repository.SaveCount);
    }

    [Fact]
    public void EquippingACosmeticTheCatalogDoesNotDefineIsRejected()
    {
        var repository = new InMemoryMetaRepository();
        MetaProgression progression = MetaProgression.Load(repository, Catalog).Progression;

        Assert.Throws<KeyNotFoundException>(() => progression.EquipCosmetic(Vaelis, new CosmeticDefId("cos_crown_removed")));

        Assert.Equal(0, repository.SaveCount);
    }

    /// <summary>
    /// Recording a won run unlocks only its earned prestige-mastery cosmetics (and never battle trophy drops when
    /// battles were completed without the profile), and recording the same run again is idempotent.
    /// </summary>
    [Fact]
    public void RecordingAWonRunAddsItToTheHistoryOnceAndUnlocksOnlyMasteryCosmetics()
    {
        var repository = new InMemoryMetaRepository();
        MetaProgression progression = MetaProgression.Load(repository, Catalog).Progression;
        RunSession session = PlayWonRun(new RunPolicy(WonRunRotation));
        RunSnapshot won = session.GetSnapshot();
        Assert.NotNull(won.PhaseState.VictoryCosmeticReward);

        progression.RecordFinishedRun(session, FinishedAt);
        progression.RecordFinishedRun(session, FinishedAt.AddMinutes(5));
        IReadOnlyList<CosmeticDefId> expectedMastery = progression.MasteryUnlocksOf(won.Settings.RunId);

        MetaSnapshot meta = progression.GetSnapshot();
        Assert.Equal((1, 1, (int?)0), (meta.Records.TotalRuns, meta.Records.TotalVictories, meta.Records.HighestBreachDepthCleared));
        Assert.Equal(0, meta.Records.HighestDepthByCommander[Vaelis]);
        RunHistorySnapshot run = Assert.Single(meta.RecentRuns);
        Assert.Equal(won.Settings, run.Settings);
        Assert.Equal((Vaelis, FinishedAt), (run.CommanderId, run.CompletedAtUtc));
        Assert.Equal(
            new RunOutcomeSnapshot(true, won.Progress.ActNumber, won.Progress.BattlesWon, won.Progress.ElitesDefeated, won.Progress.FloorsCleared, won.Progress.VictoryTier),
            run.Outcome);
        Assert.Equal(1, progression.StandingOf(won.Settings.RunId).LeaderboardRank);
        Assert.Equal(
            [new CosmeticDefId("cos_aura_slipstream_rings"), new CosmeticDefId("cos_crown_breach_laurel")],
            expectedMastery);
        Assert.Equal(expectedMastery.OrderBy(static c => c.Value, StringComparer.Ordinal), meta.Cosmetics.UnlockedIds.OrderBy(static c => c.Value, StringComparer.Ordinal));
        Assert.DoesNotContain(won.PhaseState.VictoryCosmeticReward.Value, meta.Cosmetics.UnlockedIds);
        Assert.Equal(1, repository.SaveCount);
    }

    [Fact]
    public void MasteryUnlocksOfARunThatWasNeverRecordedThrows()
    {
        MetaProgression progression = MetaProgression.Load(new InMemoryMetaRepository(), Catalog).Progression;

        Assert.Throws<KeyNotFoundException>(() => progression.MasteryUnlocksOf(new RunId("never-recorded")));
    }

    /// <summary>
    /// The game completes each battle through <see cref="BattleCompleter"/>, so completing the last one collects the
    /// victory's trophy, and recording the finished run then adds any newly earned prestige-mastery cosmetics.
    /// </summary>
    [Fact]
    public void AWonRunsTrophyIsCollectedWhenItsLastBattleCompletesAndRecordingAddsMasteryUnlocks()
    {
        var repository = new InMemoryMetaRepository();
        MetaProgression progression = MetaProgression.Load(repository, Catalog).Progression;
        RunSession session = PlayWonRun(new RunPolicy(WonRunRotation, run => BattleCompleter.CompleteActiveBattle(run, progression)));
        CosmeticDefId trophy = session.GetSnapshot().PhaseState.VictoryCosmeticReward!.Value;
        Assert.True(progression.GetSnapshot().Cosmetics.IsUnlocked(trophy));
        IReadOnlySet<CosmeticDefId> unlockedBefore = progression.GetSnapshot().Cosmetics.UnlockedIds;
        int savesBefore = repository.SaveCount;

        progression.RecordFinishedRun(session, FinishedAt);
        IReadOnlyList<CosmeticDefId> mastery = progression.MasteryUnlocksOf(session.GetSnapshot().Settings.RunId);

        Assert.Equal(savesBefore + 1, repository.SaveCount);
        Assert.Single(progression.GetSnapshot().RecentRuns);
        Assert.Equal(
            unlockedBefore.Concat(mastery).OrderBy(static c => c.Value, StringComparer.Ordinal),
            progression.GetSnapshot().Cosmetics.UnlockedIds.OrderBy(static c => c.Value, StringComparer.Ordinal));
    }

    [Fact]
    public void RecordingALostRunCountsItWithoutAVictoryAtTheActAndDepthItReached()
    {
        var repository = new InMemoryMetaRepository();
        MetaProgression progression = MetaProgression.Load(repository, Catalog).Progression;
        RunSession session = PlayToTheEnd(Catalog, BattleModeKind.RealtimeBlitz, 0x5EED2002UL, new RunPolicy(LostRunRotation), LostRunDepth);
        RunSnapshot lost = session.GetSnapshot();
        Assert.Equal(RunPhase.Defeat, lost.Phase);
        Assert.InRange(lost.Progress.ActNumber, 1, RunActs.Total - 1);

        progression.RecordFinishedRun(session, FinishedAt);

        MetaSnapshot meta = progression.GetSnapshot();
        Assert.Equal((1, 0, (int?)null), (meta.Records.TotalRuns, meta.Records.TotalVictories, meta.Records.HighestBreachDepthCleared));
        Assert.Empty(meta.Records.HighestDepthByCommander);
        RunHistorySnapshot run = Assert.Single(meta.RecentRuns);
        Assert.False(run.Outcome.Victory);
        Assert.Equal(lost.Progress.ActNumber, run.Outcome.ActReached);
        Assert.Equal(LostRunDepth, run.Settings.BreachDepth);
        Assert.Equal(lost.Settings, run.Settings);
        Assert.Equal(1, repository.SaveCount);
    }

    /// <summary>Replaying a seed with the same commander is a run of its own, recorded beside the first.</summary>
    [Fact]
    public void ARunReplayingAnEarlierRunsSeedAndCommanderIsRecordedAsARunOfItsOwn()
    {
        var repository = new InMemoryMetaRepository();
        MetaProgression progression = MetaProgression.Load(repository, Catalog).Progression;
        RunSession first = PlayToTheEnd(Catalog, BattleModeKind.RealtimeBlitz, 0x5EED2002UL, new RunPolicy(LostRunRotation), LostRunDepth);
        RunSession replay = PlayToTheEnd(Catalog, BattleModeKind.RealtimeBlitz, 0x5EED2002UL, new RunPolicy(LostRunRotation), LostRunDepth);

        progression.RecordFinishedRun(first, FinishedAt);
        progression.RecordFinishedRun(replay, FinishedAt.AddHours(1));

        MetaSnapshot meta = progression.GetSnapshot();
        Assert.Equal(2, meta.Records.TotalRuns);
        Assert.Equal(
            [replay.GetSnapshot().Settings.RunId, first.GetSnapshot().Settings.RunId],
            meta.RecentRuns.Select(run => run.Settings.RunId));
        Assert.Equal(2, repository.SaveCount);
    }

    [Fact]
    public void RecordingARunThatHasNotFinishedIsRejected()
    {
        var repository = new InMemoryMetaRepository();
        MetaProgression progression = MetaProgression.Load(repository, Catalog).Progression;
        JsonContentCatalog catalog = ShippedContent.Catalog;
        var request = new NewRunRequest(Vaelis, BattleModeKind.TacticalClash, Seed: 20260101UL, BreachDepth: 0);
        RunSession session = RunSession.StartNewRun(request, catalog, new BattleFactory(catalog), new InMemoryRunRepository());

        Assert.Throws<ArgumentException>(() => progression.RecordFinishedRun(session, FinishedAt));

        Assert.Empty(progression.GetSnapshot().RecentRuns);
        Assert.Equal(0, repository.SaveCount);
    }

    /// <summary>
    /// A Vaelis Tactical Clash run on the run golden master's seed, played by <paramref name="policy"/>, which wins all
    /// three acts.
    /// </summary>
    private static RunSession PlayWonRun(RunPolicy policy)
    {
        // Against fights the autopilot always wins, so the run is won whatever the shipped fights' difficulty is.
        RunSession session = PlayToTheEnd(PushoverContent.Load(), BattleModeKind.TacticalClash, 0x5EED1001UL, policy, breachDepth: 0);
        Assert.Equal(RunPhase.Victory, session.GetSnapshot().Phase);
        return session;
    }

    /// <summary>Autopilots a Vaelis run at the Breach Depth until it ends, as the run golden master plays it.</summary>
    private static RunSession PlayToTheEnd(JsonContentCatalog catalog, BattleModeKind mode, ulong seed, RunPolicy policy, int breachDepth)
    {
        var request = new NewRunRequest(Vaelis, mode, seed, breachDepth);
        RunSession session = RunSession.StartNewRun(request, catalog, new BattleFactory(catalog), new InMemoryRunRepository());
        RunAutopilot.Play(session, policy);
        return session;
    }

    private static void AssertEmpty(MetaSnapshot meta)
    {
        Assert.Equal((0, 0, (int?)null), (meta.Records.TotalRuns, meta.Records.TotalVictories, meta.Records.HighestBreachDepthCleared));
        Assert.Empty(meta.Records.HighestDepthByCommander);
        Assert.Empty(meta.RecentRuns);
        Assert.Empty(meta.Cosmetics.UnlockedIds);
        Assert.Empty(meta.Cosmetics.EquippedFor(Vaelis));
    }
}
