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
    // Iron Phalanx has spawns on pulses 1, 2 and 3: Depth 5 folds pulse 2 into the opening wave and brings pulse 3 to pulse 2.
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
    public void DepthFiveFieldsTheOpeningWavePlusHastenedPulseTwoReinforcements()
    {
        IEnumerable<UnitDefId> expectedDepthZero =
            ReinforcementWaves.Opening(_encounter.Spawns, BreachDepthModifiers.ForDepth(0).Enemies).Select(static s => s.UnitDefId);
        IEnumerable<UnitDefId> expectedDepthFive =
            ReinforcementWaves.Opening(_encounter.Spawns, BreachDepthModifiers.ForDepth(5).Enemies).Select(static s => s.UnitDefId);

        Assert.Equal(expectedDepthZero, Enemies(_depthZero).Select(u => u.Profile.DefId));
        Assert.Equal(expectedDepthFive, Enemies(_depthFive).Select(u => u.Profile.DefId));
        Assert.True(Enemies(_depthFive).Count > Enemies(_depthZero).Count);
    }

    [Fact]
    public void DepthFiveEnemiesHaveTwelvePercentAndFifteenPercentMoreMaxHp()
    {
        BreachEnemyModifiers modifiers = BreachDepthModifiers.ForDepth(5).Enemies;
        double hpFactor = modifiers.HpMultiplier * modifiers.EliteBossHpBonusFor(_encounter.IsEliteOrBoss);
        foreach ((UnitSnapshot baseEnemy, UnitSnapshot scaledEnemy) in Enemies(_depthZero).Zip(Enemies(_depthFive)))
        {
            int expectedHp = (int)Math.Round(baseEnemy.Stats.MaxHp * hpFactor);
            Assert.InRange(scaledEnemy.Stats.MaxHp, expectedHp - 2, expectedHp + 2);
            Assert.Equal(scaledEnemy.Stats.MaxHp, scaledEnemy.Condition.CurrentHp);
        }
    }

    // The faster attack speed is a domain rule: BreachDepthEnemyScalingTests covers it.
    [Fact]
    public void DepthFiveEnemiesHaveTwelvePercentMoreAttack()
    {
        double damageFactor = BreachDepthModifiers.ForDepth(5).Enemies.DamageMultiplier;
        foreach ((UnitSnapshot baseEnemy, UnitSnapshot scaledEnemy) in Enemies(_depthZero).Zip(Enemies(_depthFive)))
        {
            if (baseEnemy.Stats.Attack > 0)
            {
                int expectedAttack = (int)Math.Round(baseEnemy.Stats.Attack * damageFactor);
                Assert.InRange(scaledEnemy.Stats.Attack, expectedAttack - 1, expectedAttack + 1);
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
