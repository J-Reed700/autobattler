using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Application.Tests.Playthrough;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// End-to-end session and JSON persistence round-trips across the post-Act 3 Breach Threshold (Extract vs Descend),
/// Act 4 3-floor progression, Mythic Victory, and meta-profile save/restore for both Standard and Mythic victories.
/// </summary>
public sealed class ActFourBreachFlowTests : IDisposable
{
    private static readonly Guid RunStamp = new("a4000000-0000-4000-8000-000000000004");

    private readonly TempSaveDirectory _directory = new();
    private readonly EditableContentCatalog _catalog = CatalogWithActFourEncounters();
    private readonly BattleFactory _battleFactory;
    private readonly SimpleBattlePlayer _battlePlayer;

    public ActFourBreachFlowTests()
    {
        _battleFactory = new BattleFactory(_catalog);
        _battlePlayer = new SimpleBattlePlayer(_catalog);
    }

    public void Dispose() => _directory.Dispose();

    [Fact]
    public void ActThreeBreachThresholdRoundTripsThroughJsonAndAllowsExtractionToStandardVictory()
    {
        string runPath = _directory.PathFor("breach_extract.json");
        var runRepo = new JsonRunRepository(runPath);
        var metaRepo = new JsonMetaRepository(_directory.PathFor("meta_extract.json"));
        MetaProgression meta = MetaProgression.Load(metaRepo, _catalog).Progression;

        RunSession session = PlayToActThreeBreachThreshold(runRepo);
        RunSnapshot atThreshold = session.GetSnapshot();
        Assert.Equal(RunPhase.ActTransition, atThreshold.Phase);
        Assert.Equal((3, 4, true), (
            atThreshold.PhaseState.PendingActTransition!.CompletedActNumber,
            atThreshold.PhaseState.PendingActTransition.NextActNumber,
            atThreshold.PhaseState.PendingActTransition.Threshold.CanExtract));

        RunSession resumed = ResumeAndAssertMatch(atThreshold, runRepo, meta);
        Assert.Equal(RunOperationError.None, resumed.ExtractForVictory().Error);
        RunSnapshot won = resumed.GetSnapshot();
        Assert.Equal((RunPhase.Victory, 3, RunVictoryTier.Standard), (won.Phase, won.Progress.ActNumber, won.Progress.VictoryTier));
        Assert.False(File.Exists(runPath));

        meta.RecordFinishedRun(resumed, new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero));
        RunHistorySnapshot recorded = Assert.Single(MetaProgression.Load(metaRepo, _catalog).Progression.GetSnapshot().RecentRuns);
        Assert.Equal((true, 3, RunVictoryTier.Standard), (recorded.Outcome.Victory, recorded.Outcome.ActReached, recorded.Outcome.VictoryTier));
    }

    [Fact]
    public void DescendingIntoActFourOpensVoidPortalAndAllowsMythicExtractionOrVoidAscendantVictory()
    {
        string runPath = _directory.PathFor("breach_mythic.json");
        var runRepo = new JsonRunRepository(runPath);
        var metaRepo = new JsonMetaRepository(_directory.PathFor("meta_mythic.json"));
        MetaProgression meta = MetaProgression.Load(metaRepo, _catalog).Progression;

        RunSession session = PlayToActThreeBreachThreshold(runRepo);
        Assert.Equal(RunOperationError.None, session.ProceedToNextAct().Error);

        RunSnapshot enteredAct4 = session.GetSnapshot();
        Assert.Equal((RunPhase.MapNavigation, RunActs.MythicFinal, ActMapLayout.MythicTotalFloors, 36),
            (enteredAct4.Phase, enteredAct4.Progress.ActNumber, enteredAct4.Map.TotalFloors, enteredAct4.Progress.FloorsCleared));

        RunSession active = ResumeAndAssertMatch(enteredAct4, runRepo, meta);
        MapNodeSnapshot market = active.GetSnapshot().Map.Nodes.Single(static n => n.NodeType == MapNodeType.VoidMarket);
        Assert.Equal(RunOperationError.None, active.SelectMapNode(market.Id).Error);
        active = ResumeAndAssertMatch(active.GetSnapshot(), runRepo, meta);
        Assert.Equal(RunOperationError.None, active.LeaveShop().Error);

        ClearActFourCombatFloors(active);
        RunSnapshot voidPortal = active.GetSnapshot();
        Assert.Equal((RunPhase.ActTransition, RunActs.MythicFinal, ActTransitionKind.VoidPortal, 39),
            (voidPortal.Phase, voidPortal.Progress.ActNumber, voidPortal.PhaseState.PendingActTransition!.Threshold.Kind, voidPortal.Progress.FloorsCleared));

        active = ResumeAndAssertMatch(voidPortal, runRepo, meta);
        Assert.Equal(RunOperationError.None, active.ProceedToNextAct().Error);
        RunSnapshot enteredAct5 = active.GetSnapshot();
        Assert.Equal((RunPhase.MapNavigation, RunActs.Total, ActMapLayout.VoidTotalFloors, 39),
            (enteredAct5.Phase, enteredAct5.Progress.ActNumber, enteredAct5.Map.TotalFloors, enteredAct5.Progress.FloorsCleared));

        ClearActFiveToBoss(active);
        RunSnapshot voidWin = active.GetSnapshot();
        Assert.Equal((RunPhase.Victory, RunActs.Total, RunVictoryTier.VoidAscendant, 45),
            (voidWin.Phase, voidWin.Progress.ActNumber, voidWin.Progress.VictoryTier, voidWin.Progress.FloorsCleared));
        Assert.False(File.Exists(runPath));

        meta.RecordFinishedRun(active, new DateTimeOffset(2026, 12, 1, 1, 0, 0, TimeSpan.Zero));
        RunHistorySnapshot recorded = Assert.Single(MetaProgression.Load(metaRepo, _catalog).Progression.GetSnapshot().RecentRuns);
        Assert.Equal((true, RunActs.Total, RunVictoryTier.VoidAscendant), (recorded.Outcome.Victory, recorded.Outcome.ActReached, recorded.Outcome.VictoryTier));
    }

    private RunSession ResumeAndAssertMatch(RunSnapshot expected, JsonRunRepository runRepo, MetaProgression meta)
    {
        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(_catalog, _battleFactory, runRepo, meta);
        Assert.True(resumed.IsLoaded, resumed.Diagnostic);
        RunSnapshotAssertions.AssertEquivalent(expected, resumed.Value.GetSnapshot());
        return resumed.Value;
    }

    private void ClearActFourCombatFloors(RunSession session)
    {
        MapNodeSnapshot elite = session.GetSnapshot().Map.Nodes.Single(static n => n.NodeType == MapNodeType.Elite);
        Assert.Equal(RunOperationError.None, session.SelectMapNode(elite.Id).Error);
        WinActiveBattle(session);
        Assert.Equal(RunOperationError.None, session.FinishReward().Error);

        Assert.Equal(RunOperationError.None, session.SelectMapNode(session.GetSnapshot().Map.BossNodeId).Error);
        WinActiveBattle(session);
    }

    private void ClearActFiveToBoss(RunSession session)
    {
        foreach (MapNodeId nodeId in RoutePlanner.FindAnyPathToBoss(session.GetSnapshot().Map))
        {
            Assert.Equal(RunOperationError.None, session.SelectMapNode(nodeId).Error);
            ResolveRoom(session);
        }
    }

    private RunSession PlayToActThreeBreachThreshold(JsonRunRepository repository)
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());
        ActMap act3Map = generator.Generate(
            3,
            999UL,
            ContentOrder.ById(_catalog.Encounters.Values, static e => e.Id.Value),
            ContentOrder.ById(_catalog.AnomalyEvents.Values, static e => e.Id.Value),
            _catalog.Units);

        ActMap act1Map = generator.Generate(
            RunActs.First,
            999UL,
            ContentOrder.ById(_catalog.Encounters.Values, static e => e.Id.Value),
            ContentOrder.ById(_catalog.AnomalyEvents.Values, static e => e.Id.Value),
            _catalog.Units);
        CommanderDefinition commander = _catalog.GetCommander(new CommanderDefId("vaelis"));
        RunMemento act1Memento = RunAggregate.StartNew(commander, BattleModeKind.TacticalClash, 999UL, 0, act1Map, _catalog, RunStamp).ToMemento();
        RunMemento act3Memento = act1Memento with { Position = act1Memento.Position with { ActNumber = 3 } };
        repository.Save(new SavedRun(act3Memento, act3Map));
        SaveLoadResult<RunSession> loaded = SavedRunResumer.Resume(_catalog, _battleFactory, repository, MetaProgression.Unsaved(_catalog));
        Assert.True(loaded.IsLoaded, loaded.Diagnostic);
        RunSession session = loaded.Value;

        foreach (MapNodeId nodeId in RoutePlanner.FindAnyPathToBoss(session.GetSnapshot().Map))
        {
            Assert.Equal(RunOperationError.None, session.SelectMapNode(nodeId).Error);
            ResolveRoom(session);
        }

        return session;
    }

    private void ResolveRoom(RunSession session)
    {
        RunSnapshot snap = session.GetSnapshot();
        switch (snap.Phase)
        {
            case RunPhase.InBattle:
                WinActiveBattle(session);
                if (session.GetSnapshot().Phase == RunPhase.BattleReward)
                {
                    Assert.Equal(RunOperationError.None, session.FinishReward().Error);
                }

                break;
            case RunPhase.ForgeCamp:
                Assert.Equal(RunOperationError.None, session.UseForgeRest().Error);
                break;
            case RunPhase.VoidMarket:
                Assert.Equal(RunOperationError.None, session.LeaveShop().Error);
                break;
            case RunPhase.TreasureVault:
                Assert.Equal(RunOperationError.None, session.ClaimVaultSalvageCache().Error);
                break;
            case RunPhase.ArmoryRelay:
                Assert.Equal(RunOperationError.None, session.LeaveArmoryRelay().Error);
                break;
            case RunPhase.AnomalyShrine:
                int choice = snap.PhaseState.ActiveEvent!.Choices.First(static c => c.CanChoose).Index;
                Assert.Equal(RunOperationError.None, session.ResolveAnomalyChoice(choice).Error);
                break;
            default:
                throw new InvalidOperationException($"Unexpected room phase {snap.Phase}.");
        }
    }

    private void WinActiveBattle(RunSession session)
    {
        _battlePlayer.PlayToCompletion(session.ActiveBattle!);
        Assert.Equal(RunOperationError.None, session.CompleteActiveBattle(TestHelpers.NoOwnedCosmetics).Error);
    }

    private static EditableContentCatalog CatalogWithActFourEncounters()
    {
        EditableContentCatalog catalog = EditableContentCatalog.CopyOf(ShippedContent.Catalog);
        UnitDefinition templateUnit = catalog.Units.Values.First(static u => u.Profile.UnitClass != UnitClass.Boss);
        UnitDefinition weakEnemy = templateUnit with
        {
            Id = new UnitDefId("test_act4_drone"),
            BaseStats = templateUnit.BaseStats with
            {
                MaxHp = 1,
                Armor = 0,
                Offense = templateUnit.BaseStats.Offense with { Attack = 1, Flux = 0 }
            }
        };
        UnitDefinition weakBoss = weakEnemy with
        {
            Id = new UnitDefId("test_act4_boss"),
            Profile = weakEnemy.Profile with { UnitClass = UnitClass.Boss }
        };
        catalog.Put(weakEnemy);
        catalog.Put(weakBoss);

        foreach (EncounterDefinition existing in catalog.Encounters.Values.ToList())
        {
            UnitDefId spawnId = existing.IsBoss ? weakBoss.Id : weakEnemy.Id;
            catalog.Put(existing with { Spawns = [new EnemySpawnSpec(spawnId, 5, 2, StartingTier: PromotionTiers.Base)], DoctrineId = null });
        }

        catalog.Put(new EncounterDefinition(
            new EncounterDefId("enc_test_act4_elite"), "Breach Vanguard", [new EnemySpawnSpec(weakEnemy.Id, 5, 2, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Standard7x6, EncounterTier.Elite, ActNumber: 4));
        catalog.Put(new EncounterDefinition(
            new EncounterDefId("enc_test_act4_boss"), "Mythic Sovereign", [new EnemySpawnSpec(weakBoss.Id, 5, 2, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Standard7x6, EncounterTier.Boss, ActNumber: 4));
        return catalog;
    }
}
