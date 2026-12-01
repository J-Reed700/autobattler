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
    private readonly RealContentFixture _content;
    private readonly EncounterDefinition _encounter;
    private readonly BattleSnapshot _depthZero;
    private readonly BattleSnapshot _depthFive;

    public BreachDepthEncounterTests(RealContentFixture content)
    {
        _content = content;
        _encounter = content.Catalog.Encounters.Values
            .First(e => (e.Tier is EncounterTier.Elite or EncounterTier.Boss || e.IsBossEncounter) &&
                        e.Spawns.Any(s => s.SpawnPulse >= 3));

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
        foreach (UnitSnapshot scaledEnemy in Enemies(_depthFive))
        {
            UnitStats baseStats = _content.Catalog.GetUnit(scaledEnemy.Profile.DefId).BaseStats;
            int expectedHp = (int)Math.Round(baseStats.MaxHp * 1.12 * 1.15);
            Assert.Equal(expectedHp, scaledEnemy.Stats.MaxHp);
            Assert.Equal(expectedHp, scaledEnemy.Condition.CurrentHp);
        }
    }

    // The faster attack speed is a domain rule: BreachDepthEnemyScalingTests covers it.
    [Fact]
    public void DepthFiveEnemiesHaveTwelvePercentMoreAttack()
    {
        foreach (UnitSnapshot scaledEnemy in Enemies(_depthFive))
        {
            UnitStats baseStats = _content.Catalog.GetUnit(scaledEnemy.Profile.DefId).BaseStats;
            if (baseStats.Offense.Attack > 0)
            {
                int expectedAttack = (int)Math.Round(baseStats.Offense.Attack * 1.12);
                Assert.Equal(expectedAttack, scaledEnemy.Stats.Attack);
            }
        }
    }

    [Fact]
    public void ADepthZeroEncounterHasAsManyWavesAsItsLatestSpawnPulse()
    {
        Assert.Equal(LatestSpawnPulse(), _depthZero.Forecast.TotalWaves);
    }

    [Fact]
    public void DepthFiveSpawnsFromPulseThreeArriveOnePulseEarlier()
    {
        // Pulse 3+ spawns arrive 1 pulse earlier at Depth 4+, reducing TotalWaves accordingly.
        int expectedLatestPulse = _encounter.Spawns.Max(s => s.SpawnPulse >= 3 ? Math.Max(2, s.SpawnPulse - 1) : s.SpawnPulse);

        Assert.Equal(expectedLatestPulse, _depthFive.Forecast.TotalWaves);
    }

    [Fact]
    public void NoBreachIsUpcomingAtTheOriginalLatestPulseAtDepthFive()
    {
        int latestPulse = LatestSpawnPulse();

        Assert.DoesNotContain(_depthFive.Forecast.UpcomingBreaches, s => s.SpawnPulse >= latestPulse && latestPulse >= 3);
    }

    private static List<UnitSnapshot> Enemies(BattleSnapshot battle) =>
        [.. battle.Battlefield.Units.Where(static u => u.Faction == Faction.Enemy)];

    private int LatestSpawnPulse() => _encounter.Spawns.Max(s => s.SpawnPulse);
}
