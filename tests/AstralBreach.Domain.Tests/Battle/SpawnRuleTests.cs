using AstralBreach.Domain.Battle.Spawning;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>The one rule an enemy spawn follows: its own hex, else the nearest open hex, else it is skipped and reported.</summary>
public sealed class SpawnRuleTests
{
    private static readonly HexCoord CommanderStart = HexCoord.FromOffset(0, BattlefieldGrid.DefaultRows / 2);
    private static readonly EnemySpawnSpec Opening = new(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Base);

    private static BattleBuilder OnAFullBoard()
    {
        var builder = new BattleBuilder().WithSpawns(Opening, new EnemySpawnSpec(BattleBuilder.EnemyId, 6, 2, SpawnPulse: 2, StartingTier: PromotionTiers.Base));
        int next = 900;
        foreach (HexCoord hex in builder.Grid.AllHexes.Where(hex => hex != CommanderStart))
        {
            builder.Grid.TryPlace(new UnitId(next++), hex, UnitFootprint.Single);
        }

        return builder;
    }

    [Fact]
    public void AnOpeningEnemyWithNoOpenHexIsSkippedAndReported()
    {
        BattleAggregate battle = OnAFullBoard().Build();

        Assert.Equal([new SkippedSpawn(Opening, SpawnSkipReason.NoOpenHex)], battle.SkippedWaveSpawns);
        Assert.Empty(battle.GetAliveUnits(Faction.Enemy));
    }

    [Fact]
    public void AReinforcementWithNoOpenHexIsSkippedAndReportedToo()
    {
        BattleAggregate battle = OnAFullBoard().Build();

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.BeginCommandPhase();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        Assert.Equal(2, battle.SkippedWaveSpawns.Count);
        Assert.All(battle.SkippedWaveSpawns, skipped => Assert.Equal(SpawnSkipReason.NoOpenHex, skipped.Reason));
        Assert.Empty(battle.PendingWaveSpawns);
    }

    [Fact]
    public void AnEnemyNamingAHexOffTheBoardIsAFault()
    {
        BattleBuilder builder = new BattleBuilder().WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 99, 99, StartingTier: PromotionTiers.Base));

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Fact]
    public void ASkippedEnemySpendsNoId()
    {
        var builder = OnAFullBoard();
        BattleAggregate battle = builder.Build();
        HexCoord freed = builder.Grid.GetUnitPosition(new UnitId(900))!.Value;
        builder.Grid.Remove(new UnitId(900));

        Assert.Equal(new UnitId(1), battle.PlayerCommanderId);
        Assert.Equal(new UnitId(2), battle.TryDeployUnitFromCard(BattleBuilder.EnemyId, Faction.Enemy, freed, new CardInstanceId(1), DeployedCardLoadouts.Plain)?.Id);
    }

    [Fact]
    public void AnEnemySpawnWithStartingTierEntersAlreadyPromotedToThatTier()
    {
        BattleAggregate battle = new BattleBuilder()
            .WithSpawns(
                new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 1, StartingTier: PromotionTiers.Base),
                new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Veteran),
                new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 3, StartingTier: PromotionTiers.Apex))
            .Build();

        List<Domain.Combat.Entities.Unit> enemies = battle.GetAliveUnits(Faction.Enemy).OrderBy(u => u.Tier).ToList();
        Assert.Equal([PromotionTiers.Base, PromotionTiers.Veteran, PromotionTiers.Apex], enemies.Select(u => u.Tier));
        Assert.True(enemies[1].Stats.MaxHp > enemies[0].Stats.MaxHp);
        Assert.True(enemies[2].Stats.MaxHp > enemies[1].Stats.MaxHp);
        Assert.True(enemies[2].Stats.Armor > enemies[1].Stats.Armor);
    }

    /// <summary>A unit that arrives at a tier has the stats of each tier it passes but earns none of their unlocks.</summary>
    [Fact]
    public void AnEnemyArrivingAtATierCarriesNoUnlock()
    {
        BattleBuilder builder = new BattleBuilder().WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Apex));
        foreach (TriggerDefinition unlock in PromotionUnlocks.Inert())
        {
            builder.WithAugment(unlock.Id, unlock);
        }

        BattleAggregate battle = builder.Build();

        Assert.Empty(Assert.Single(battle.GetAliveUnits(Faction.Enemy)).AttachedAugments);
    }

    [Fact]
    public void AnEnemySpawnPastTheApexTierThrows()
    {
        BattleBuilder builder = new BattleBuilder()
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Apex + 1));

        Assert.Throws<ArgumentOutOfRangeException>(() => builder.Build());
    }

    [Fact]
    public void AnEnemySpawnBelowBaseTierThrows()
    {
        BattleBuilder builder = new BattleBuilder()
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: 0));

        Assert.Throws<ArgumentOutOfRangeException>(() => builder.Build());
    }
}
