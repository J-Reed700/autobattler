using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Sessions;

public sealed class BossAwakeningAndVisualTierTests : IClassFixture<RealContentFixture>
{
    private readonly RealContentFixture _content;

    public BossAwakeningAndVisualTierTests(RealContentFixture content) => _content = content;

    [Theory]
    [InlineData(0, PromotionStage.Base, PromotionStage.Veteran)]
    [InlineData(1, PromotionStage.Base, PromotionStage.Veteran)]
    [InlineData(2, PromotionStage.Veteran, PromotionStage.Apex)]
    [InlineData(3, PromotionStage.Veteran, PromotionStage.Apex)]
    [InlineData(4, PromotionStage.Apex, PromotionStage.Apex)]
    [InlineData(5, PromotionStage.Apex, PromotionStage.Apex)]
    public void AwakeningActBossUpdatesSnapshotCanAwakenAndFeaturedUnitStage(
        int breachDepth,
        PromotionStage beforeStage,
        PromotionStage afterStage)
    {
        using var save = new RunSaveFile();
        RunSession session = _content.StartRun(save.Repository, seed: 42UL, breachDepth: breachDepth);

        MapNodeSnapshot beforeBoss = BossNodeOf(session.GetSnapshot());
        Assert.True(beforeBoss.CanAwaken);
        Assert.Equal(SectorModifier.None, beforeBoss.Threat.Modifier);
        Assert.Equal(beforeStage, beforeBoss.FeaturedUnitStage);
        Assert.All(
            session.GetSnapshot().Map.Nodes.Where(n => n.Id != beforeBoss.Id),
            other => Assert.False(other.CanAwaken));

        session.AwakenActBoss();

        MapNodeSnapshot afterBoss = BossNodeOf(session.GetSnapshot());
        Assert.False(afterBoss.CanAwaken);
        Assert.Equal(SectorModifier.Overclocked, afterBoss.Threat.Modifier);
        Assert.Equal(afterStage, afterBoss.FeaturedUnitStage);
        Assert.Throws<InvalidOperationException>(() => session.AwakenActBoss());
    }

    [Fact]
    public void AwakenedBossNodeRoundTripsThroughJsonSaveAndResume()
    {
        using var save = new RunSaveFile();
        RunSession session = _content.StartRun(save.Repository, seed: 99UL, breachDepth: 0);
        session.AwakenActBoss();

        MetaProgression meta = MetaProgression.Unsaved(_content.Catalog);
        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(_content.Catalog, _content.BattleFactory, save.Repository, meta);

        Assert.True(resumed.IsLoaded);
        MapNodeSnapshot boss = BossNodeOf(resumed.Value!.GetSnapshot());
        Assert.Equal(SectorModifier.Overclocked, boss.Threat.Modifier);
        Assert.False(boss.CanAwaken);
        Assert.Equal(PromotionStage.Veteran, boss.FeaturedUnitStage);
    }

    [Theory]
    [InlineData(0, SectorModifier.None, PromotionStage.Base)]
    [InlineData(0, SectorModifier.Overclocked, PromotionStage.Veteran)]
    [InlineData(2, SectorModifier.None, PromotionStage.Veteran)]
    [InlineData(2, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(4, SectorModifier.None, PromotionStage.Apex)]
    [InlineData(5, SectorModifier.Overclocked, PromotionStage.Apex)]
    public void BossBattleSnapshotCarriesEscalatedVisualStageWithoutPromotingCombatStats(
        int breachDepth,
        SectorModifier modifier,
        PromotionStage expectedVisualStage)
    {
        EncounterDefinition bossEncounter = _content.Catalog.Encounters.Values.First(e => e.Tier == EncounterTier.Boss && e.ActNumber == 1);
        BattleSnapshot snapshot = CreateBattleSnapshot(bossEncounter, actNumber: 1, breachDepth, modifier);

        UnitSnapshot boss = Assert.Single(snapshot.Battlefield.Units, u => u.Faction == Faction.Enemy && u.Profile.UnitClass == UnitClass.Boss);
        Assert.Equal(expectedVisualStage, boss.Loadout.VisualStage);
        Assert.Equal(PromotionTiers.Base, boss.Loadout.Tier);
        Assert.Equal(PromotionStage.Base, boss.Loadout.Stage);
        Assert.Equal(UnlockedTierBonuses.None, boss.Loadout.UnlockedTierBonuses);

        // Verify boss HP uses strictly SectorScalingPolicy (never player Promote() multipliers).
        UnitDefinition bossDef = _content.Catalog.GetUnit(boss.Profile.DefId);
        SectorCombatScaling scaling = SectorScalingPolicy.Compute(1, floorIndex: 11, isEliteOrBoss: true, modifier, breachDepth);
        int expectedHp = Math.Max(1, (int)Math.Round(bossDef.BaseStats.MaxHp * scaling.EnemyStats.HpMultiplier));
        Assert.Equal(expectedHp, boss.Stats.MaxHp);

        // Non-boss escorts in a boss battle stay Base visually.
        Assert.All(
            snapshot.Battlefield.Units.Where(u => u.Faction == Faction.Enemy && u.Profile.UnitClass != UnitClass.Boss),
            minion => Assert.Equal(PromotionStage.Base, minion.Loadout.VisualStage));
    }

    [Theory]
    [InlineData(1, SectorModifier.Overclocked, PromotionStage.Veteran)]
    [InlineData(2, SectorModifier.Overclocked, PromotionStage.Veteran)]
    [InlineData(3, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(4, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(5, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(3, SectorModifier.None, PromotionStage.Base)]
    public void OverclockedEliteBattleSnapshotEscalatesOnlyDoctrineBearer(
        int actNumber,
        SectorModifier modifier,
        PromotionStage expectedBearerStage)
    {
        EncounterDefinition elite = _content.Catalog.Encounters.Values.First(e =>
            e.Tier == EncounterTier.Elite
            && e.ActNumber == actNumber
            && e.Spawns.Any(s => s.IsDoctrineBearer && s.SpawnPulse == ReinforcementWaves.OpeningPulse));
        BattleSnapshot snapshot = CreateBattleSnapshot(elite, actNumber, breachDepth: 0, modifier);

        UnitId bearerId = Assert.IsType<UnitId>(snapshot.Encounter.Doctrine?.BearerUnitId);
        UnitSnapshot bearer = Assert.Single(snapshot.Battlefield.Units, u => u.Id == bearerId);
        Assert.Equal(expectedBearerStage, bearer.Loadout.VisualStage);
        Assert.Equal(PromotionTiers.Base, bearer.Loadout.Tier);

        Assert.All(
            snapshot.Battlefield.Units.Where(u => u.Faction == Faction.Enemy && u.Id != bearerId),
            escort => Assert.Equal(PromotionStage.Base, escort.Loadout.VisualStage));
    }

    private BattleSnapshot CreateBattleSnapshot(EncounterDefinition encounter, int actNumber, int breachDepth, SectorModifier modifier)
    {
        CommanderDefinition commander = _content.Catalog.Commanders.Values.First();
        UnitDefinition cmdUnit = _content.Catalog.GetUnit(commander.UnitDefId);
        var config = new BattleSetupConfig(
            Encounter: new BattleEncounterSetup(encounter.Id, actNumber, FloorIndex: 11, breachDepth, modifier),
            Commander: new BattleCommanderSetup(commander.UnitDefId, cmdUnit.BaseStats.MaxHp, cmdUnit.BaseStats.MaxHp, []),
            Deck: [.. commander.StartingKit.DeckCardIds.Select(id => new BattleDeckCard(id, 0, null, []))],
            RelicIds: [commander.StartingKit.RelicId],
            Mode: BattleModeKind.TacticalClash,
            PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
            Seed: 77UL);
        return _content.BattleFactory.CreateBattle(config).GetSnapshot();
    }

    private static MapNodeSnapshot BossNodeOf(RunSnapshot run) => run.Map.GetNode(run.Map.BossNodeId);
}
