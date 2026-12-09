using System.Collections.Immutable;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.PrimitivesBattle;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>A relocated unit lands on the anchor its strategy chooses, moving whatever stands there aside.</summary>
public sealed class RelocateStrategyTests
{
    [Fact]
    public void RelocateDensestEnemyRowMovesColossalBossAndDisplacesSingleHexOccupantsDeterministically()
    {
        HexCoord bossStart = HexCoord.FromOffset(6, 6);
        BattleAggregate battle = BuildBattle([new EnemySpawnSpec(BossId, 6, 6, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Colossal9x7, out RecordingEventListener events);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).Single();

        // Cluster 3 player units on row 1 so the boss relocates to cover row 1 on the enemy half.
        DeployPlayer(battle, TrooperId, HexCoord.FromOffset(1, 1));
        DeployPlayer(battle, TrooperId, HexCoord.FromOffset(2, 1));
        DeployPlayer(battle, TrooperId, HexCoord.FromOffset(3, 1));

        // Put two single-hex enemy units across the top enemy rows where the boss may land.
        Unit blockerA = battle.TrySummonUnitNear(TrooperId, Faction.Enemy, HexCoord.FromOffset(5, 1))!;
        Unit blockerB = battle.TrySummonUnitNear(TrooperId, Faction.Enemy, HexCoord.FromOffset(6, 1))!;
        ImmutableArray<HexCoord> oldBossHexes = battle.Grid.OccupiedHexesOf(boss.Id);

        var executor = new EffectExecutor();
        var ctx = new EffectContext(battle, boss, Faction.Enemy, boss, bossStart, bossStart, 0);
        executor.Execute([new TargetedStep(new SelfSelector(), [new RelocateAction(RelocateStrategy.DensestEnemyRow)], [])], ctx);
        battle.EventBus.Flush();

        HexCoord newAnchor = battle.Grid.GetUnitPosition(boss.Id)!.Value;
        Assert.NotEqual(bossStart, newAnchor);
        ImmutableArray<HexCoord> newBossHexes = battle.Grid.OccupiedHexesOf(boss.Id);
        Assert.Equal(4, newBossHexes.Length);
        Assert.Contains(newBossHexes, h => h.ToOffset().Row == 1);

        // Old hexes that are no longer part of the footprint are free of the boss.
        foreach (HexCoord oldHex in oldBossHexes.Where(h => !newBossHexes.Contains(h)))
        {
            Assert.NotEqual(boss.Id, battle.Grid.GetOccupant(oldHex));
        }

        // Every displaced unit still stands on a valid, distinct open hex outside the boss's new footprint.
        HexCoord posA = battle.Grid.GetUnitPosition(blockerA.Id)!.Value;
        HexCoord posB = battle.Grid.GetUnitPosition(blockerB.Id)!.Value;
        Assert.DoesNotContain(posA, newBossHexes);
        Assert.DoesNotContain(posB, newBossHexes);
        Assert.NotEqual(posA, posB);
        Assert.Contains(events.Events.OfType<UnitBlinkedEvent>(), e => e.UnitId == boss.Id && e.From == bossStart && e.To == newAnchor);
    }

    [Fact]
    public void RelocateDensestEnemyRowAvoidsImmovableUnitAndNeverOverlapsItsFootprint()
    {
        BattleAggregate battle = BuildBattle([new EnemySpawnSpec(BossId, 6, 6, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Colossal9x7, out _);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).Single();
        DeployPlayer(battle, TrooperId, HexCoord.FromOffset(1, 1));
        DeployPlayer(battle, TrooperId, HexCoord.FromOffset(2, 1));

        // Second immovable boss occupies the top-left of the enemy zone around row 1.
        Unit secondBoss = battle.TrySummonUnitNear(BossId, Faction.Enemy, HexCoord.FromOffset(5, 1))!;
        ImmutableArray<HexCoord> secondBossHexes = battle.Grid.OccupiedHexesOf(secondBoss.Id);

        Assert.True(battle.TryRelocateUnit(boss.Id, RelocateStrategy.DensestEnemyRow));
        ImmutableArray<HexCoord> movedBossHexes = battle.Grid.OccupiedHexesOf(boss.Id);
        Assert.Empty(movedBossHexes.Intersect(secondBossHexes));
        Assert.Equal<HexCoord>(secondBossHexes, battle.Grid.OccupiedHexesOf(secondBoss.Id));
    }

    [Fact]
    public void RelocateFurthestFromEnemiesCarriesTheBossToTheFarEdgeOfItsSide()
    {
        BattleAggregate battle = BuildBattle([new EnemySpawnSpec(BossId, 6, 2, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Colossal9x7, out _);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).Single();
        Unit[] players =
        [
            DeployPlayer(battle, TrooperId, HexCoord.FromOffset(3, 0)),
            DeployPlayer(battle, TrooperId, HexCoord.FromOffset(3, 1)),
            DeployPlayer(battle, TrooperId, HexCoord.FromOffset(3, 2))
        ];
        int before = NearestPlayerDistance(battle, boss, players);

        Assert.True(battle.TryRelocateUnit(boss.Id, RelocateStrategy.FurthestFromEnemies));

        Assert.True(NearestPlayerDistance(battle, boss, players) > before);
        int lastColumn = BattlefieldLayouts.Columns(BattlefieldLayout.Colossal9x7) - 1;
        Assert.Contains(battle.Grid.OccupiedHexesOf(boss.Id), hex => hex.ToOffset().Col == lastColumn);
    }

    private static int NearestPlayerDistance(BattleAggregate battle, Unit boss, IEnumerable<Unit> players) =>
        players.Min(player => UnitFootprints.DistanceBetween(
            boss.Definition.Profile.Footprint,
            battle.Grid.GetUnitPosition(boss.Id)!.Value,
            UnitFootprint.Single,
            battle.Grid.GetUnitPosition(player.Id)!.Value));
}
