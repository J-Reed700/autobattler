using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Battles;

/// <summary>
/// An elite or boss encounter fought at Breach Depth 5 beside the same encounter at Depth 0: what the depth does to the
/// enemies' stats and to the pulses their waves arrive on.
/// </summary>
public sealed class BreachDepthEncounterTests : IClassFixture<RealContentFixture>
{
    // Iron Phalanx's last wave arrives on pulse 3, the first pulse a deep breach hastens.
    private static readonly EncounterDefId IronPhalanx = new("enc_elite_iron_phalanx");

    private readonly RealContentFixture _content;
    private readonly EncounterDefinition _encounter;
    private readonly BattleSnapshot _depthZero;
    private readonly BattleSnapshot _depthFive;

    public BreachDepthEncounterTests(RealContentFixture content)
    {
        _content = content;
        _encounter = content.Catalog.Encounters[IronPhalanx];

        CommanderDefinition commander = content.Catalog.GetCommander(new CommanderDefId("vaelis"));
        UnitDefinition commanderUnit = content.Catalog.GetUnit(commander.UnitDefId);
        BattleSetupConfig depthZeroSetup = TestHelpers.StandardSetup(
            _encounter.Id, commander.UnitDefId, commanderUnit.BaseStats.MaxHp, commander.StartingKit.DeckCardIds, seed: 9999UL);
        BattleSetupConfig depthFiveSetup = depthZeroSetup with { Encounter = depthZeroSetup.Encounter with { BreachDepth = 5 } };

        _depthZero = content.BattleFactory.CreateBattle(depthZeroSetup).GetSnapshot();
        _depthFive = content.BattleFactory.CreateBattle(depthFiveSetup).GetSnapshot();
    }

    [Fact]
    public void BothDepthsFieldTheSameEnemies()
    {
        Assert.Equal(
            Enemies(_depthZero).Select(u => u.Profile.DefId),
            Enemies(_depthFive).Select(u => u.Profile.DefId));
    }

    [Fact]
    public void DepthFiveEnemiesHaveTwelvePercentAndFifteenPercentMoreMaxHp()
    {
        BreachEnemyModifiers modifiers = BreachDepthModifiers.ForDepth(5).Enemies;
        double hpFactor = modifiers.HpMultiplier * modifiers.EliteBossHpBonusFor(_encounter.IsEliteOrBoss);
        foreach (UnitSnapshot scaledEnemy in Enemies(_depthFive))
        {
            UnitStats baseStats = _content.Catalog.GetUnit(scaledEnemy.Profile.DefId).BaseStats;
            int expectedHp = (int)Math.Round(baseStats.MaxHp * hpFactor);
            Assert.Equal(expectedHp, scaledEnemy.Stats.MaxHp);
            Assert.Equal(expectedHp, scaledEnemy.Condition.CurrentHp);
        }
    }

    // The faster attack speed is a domain rule: BreachDepthEnemyScalingTests covers it.
    [Fact]
    public void DepthFiveEnemiesHaveTwelvePercentMoreAttack()
    {
        double damageFactor = BreachDepthModifiers.ForDepth(5).Enemies.DamageMultiplier;
        foreach (UnitSnapshot scaledEnemy in Enemies(_depthFive))
        {
            UnitStats baseStats = _content.Catalog.GetUnit(scaledEnemy.Profile.DefId).BaseStats;
            if (baseStats.Offense.Attack > 0)
            {
                int expectedAttack = (int)Math.Round(baseStats.Offense.Attack * damageFactor);
                Assert.Equal(expectedAttack, scaledEnemy.Stats.Attack);
            }
        }
    }

    [Fact]
    public void ADepthZeroEncounterHasAWavePerPulseUpToItsLatestSpawn()
    {
        Assert.Equal(3, _depthZero.Forecast.TotalWaves);
    }

    [Fact]
    public void DepthFiveSpawnsFromPulseThreeArriveOnePulseEarlier()
    {
        Assert.Equal(2, _depthFive.Forecast.TotalWaves);
    }

    [Fact]
    public void NoBreachIsUpcomingAtTheOriginalLatestPulseAtDepthFive()
    {
        Assert.DoesNotContain(_depthFive.Forecast.UpcomingBreaches, s => s.SpawnPulse == 3);
    }

    private static List<UnitSnapshot> Enemies(BattleSnapshot battle) =>
        [.. battle.Battlefield.Units.Where(static u => u.Faction == Faction.Enemy)];
}
