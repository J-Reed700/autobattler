using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>How the sector scales the stats a unit spawns with, and when it leaves them as they are.</summary>
public sealed class SpawnScalingTests
{
    private const int DeepestDepth = BreachDepthModifiers.MaxBreachDepth;

    [Fact]
    public void AnUnscaledSectorLeavesAnEnemysHasteUnrounded()
    {
        Unit enemy = SpawnedEnemy(Enemy().WithHaste(1.23456), b => b);

        Assert.Equal(1.23456, enemy.Stats.Offense.Haste);
        Assert.Equal(UnitDefinitionBuilder.DefaultMaxHp, enemy.Stats.MaxHp);
    }

    [Fact]
    public void AScaledEnemysHasteIsRoundedToThreePlaces()
    {
        Unit enemy = SpawnedEnemy(Enemy().WithHaste(1.11111), b => b.AtSector(2, 0, 0, SectorModifier.None));

        Assert.Equal(1.141, enemy.Stats.Offense.Haste);
    }

    /// <summary>
    /// The double nearest 0.8905 lies a hair below it, so it rounds to 0.89. The same haste taken through attack ticks
    /// and back comes out a hair above 0.8905 and would round up to 0.891.
    /// </summary>
    [Fact]
    public void AScaledEnemysHasteOutsideAnEliteFightIsRoundedOnce()
    {
        Unit enemy = SpawnedEnemy(Enemy().WithHaste(0.8905), b => b.AtSector(1, 0, 0, SectorModifier.FluxSurge));

        Assert.Equal(0.89, enemy.Stats.Offense.Haste);
    }

    /// <summary>
    /// A later act adds haste to an enemy, and an elite fight deep in the breach quickens its attack, but an enemy that
    /// never attacks keeps its haste of 0, as it does through a stat change.
    /// </summary>
    [Theory]
    [InlineData(EncounterTier.Skirmish)]
    [InlineData(EncounterTier.Elite)]
    public void AnEnemyThatNeverAttacksGainsNoHasteInALaterAct(EncounterTier tier)
    {
        Unit enemy = SpawnedEnemy(
            Enemy().WithAttack(0).WithHaste(0.0),
            b => b.InEncounter(tier, isBossEncounter: false).AtSector(3, 0, DeepestDepth, SectorModifier.None));

        Assert.Equal(0.0, enemy.Stats.Offense.Haste);
    }

    [Fact]
    public void AFluxSurgeScalesEnemyDamageAlone()
    {
        Unit enemy = SpawnedEnemy(Enemy().WithAttack(20), b => b.AtSector(1, 0, 0, SectorModifier.FluxSurge));

        Assert.Equal(23, enemy.Stats.Offense.Attack);
        Assert.Equal(UnitDefinitionBuilder.DefaultMaxHp, enemy.Stats.MaxHp);
    }

    [Fact]
    public void AFluxSurgeLeavesAnEnemysZeroAttackAndFluxAtZero()
    {
        Unit enemy = SpawnedEnemy(Enemy().WithAttack(0).WithFlux(0), b => b.AtSector(1, 0, 0, SectorModifier.FluxSurge));

        Assert.Equal(0, enemy.Stats.Offense.Attack);
        Assert.Equal(0, enemy.Stats.Offense.Flux);
    }

    [Fact]
    public void AFluxSurgeLeavesAPlayerUnitsZeroFluxAtZero()
    {
        UnitDefinition commander = new UnitDefinitionBuilder()
            .Named(BattleBuilder.CommanderId, "Net Commander")
            .OfClass(UnitClass.Commander)
            .WithFlux(0)
            .Build();

        BattleAggregate battle = new BattleBuilder().WithUnit(commander).AtSector(1, 0, 0, SectorModifier.FluxSurge).Build();

        Assert.Equal(0, battle.PlayerCommander.Stats.Offense.Flux);
    }

    [Fact]
    public void ABossClassEnemyIsScaledAsABossInAnyEncounter()
    {
        Unit boss = SpawnedEnemy(Enemy().OfClass(UnitClass.Boss), b => b.AtSector(1, 0, DeepestDepth, SectorModifier.None));

        Assert.Equal(129, boss.Stats.MaxHp);
        Assert.Equal(1.176, boss.Stats.Offense.Haste);
    }

    [Fact]
    public void ABossEncounterScalesEveryEnemyAsABoss()
    {
        Unit enemy = SpawnedEnemy(
            Enemy(),
            b => b.InEncounter(EncounterTier.Skirmish, isBossEncounter: true).AtSector(1, 0, DeepestDepth, SectorModifier.None));

        Assert.Equal(129, enemy.Stats.MaxHp);
    }

    [Theory]
    [InlineData(EncounterTier.Skirmish, true)]
    [InlineData(EncounterTier.Elite, false)]
    [InlineData(EncounterTier.Boss, false)]
    public void TheBattleOfAnEliteOrBossEncounterIsScaledAsOne(EncounterTier tier, bool isBossEncounter)
    {
        BattleAggregate battle = new BattleBuilder()
            .InEncounter(tier, isBossEncounter)
            .AtSector(1, 0, DeepestDepth, SectorModifier.None)
            .Build();

        Assert.Equal(1.288, battle.SectorScaling.EnemyStats.HpMultiplier);
        Assert.Equal(0.85, battle.SectorScaling.EnemyStats.EliteBossCooldownMultiplier);
    }

    [Fact]
    public void AnEliteEnemysQuickenedAttackStopsAtSixTicks()
    {
        Unit enemy = SpawnedEnemy(
            Enemy().WithHaste(3.0),
            b => b.InEncounter(EncounterTier.Elite, isBossEncounter: false).AtSector(1, 0, DeepestDepth, SectorModifier.None));

        Assert.Equal(3.333, enemy.Stats.Offense.Haste);
    }

    [Fact]
    public void AnEliteEnemyAlreadyQuickerThanSixTicksKeepsItsPace()
    {
        Unit enemy = SpawnedEnemy(
            Enemy().WithHaste(4.0),
            b => b.InEncounter(EncounterTier.Elite, isBossEncounter: false).AtSector(1, 0, DeepestDepth, SectorModifier.None));

        Assert.Equal(4.0, enemy.Stats.Offense.Haste);
    }

    private static UnitDefinitionBuilder Enemy() => new UnitDefinitionBuilder().Named(BattleBuilder.EnemyId, "Net Enemy");

    private static Unit SpawnedEnemy(UnitDefinitionBuilder enemy, Func<BattleBuilder, BattleBuilder> sector) =>
        Assert.Single(sector(new BattleBuilder().WithUnit(enemy.Build())).Build().GetAliveUnits(Faction.Enemy));
}
