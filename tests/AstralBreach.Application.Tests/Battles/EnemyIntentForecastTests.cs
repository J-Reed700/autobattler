using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Battles;

/// <summary>The forecast of what each enemy will do next, in a battle's opening snapshot.</summary>
public sealed class EnemyIntentForecastTests : IClassFixture<RealContentFixture>
{
    private readonly BattleSnapshot _snapshot;

    public EnemyIntentForecastTests(RealContentFixture content)
    {
        _snapshot = content.BattleFactory
            .CreateBattle(TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId) with { Seed = 4242UL })
            .GetSnapshot();
    }

    private IReadOnlyList<EnemyIntentSnapshot> Intents
    {
        get
        {
            Assert.NotNull(_snapshot.Forecast.EnemyIntents);
            return _snapshot.Forecast.EnemyIntents;
        }
    }

    [Fact]
    public void TheForecastHasAnIntentForEachOpeningEnemy()
    {
        Assert.NotNull(_snapshot.Forecast.EnemyIntents);
        Assert.Equal(3, _snapshot.Forecast.EnemyIntents.Count);
    }

    [Fact]
    public void EveryIntentBelongsToAnEnemyUnit()
    {
        HashSet<UnitId> enemyUnitIds = [.. _snapshot.Battlefield.Units.Where(static u => u.Faction == Faction.Enemy).Select(static u => u.Id)];

        Assert.All(Intents, intent => Assert.Contains(intent.EnemyUnitId, enemyUnitIds));
    }

    [Fact]
    public void EveryIntentHasATargetAndPredictedDamage()
    {
        foreach (EnemyIntentSnapshot intent in Intents)
        {
            Assert.True(intent.TargetUnitId.HasValue);
            Assert.True(intent.TargetPosition.HasValue);
            Assert.True(intent.PredictedDamage > 0);
        }
    }

    [Fact]
    public void EveryIntentTargetsALivingPlayerUnitWhereItStands()
    {
        Dictionary<UnitId, UnitSnapshot> playerUnitsById = _snapshot.Battlefield.Units
            .Where(static u => u.Faction == Faction.Player)
            .ToDictionary(static u => u.Id);

        foreach (EnemyIntentSnapshot intent in Intents)
        {
            Assert.True(
                playerUnitsById.TryGetValue(intent.TargetUnitId!.Value, out UnitSnapshot? targetUnit),
                $"Enemy intent target {intent.TargetUnitId} was not found among living player units.");
            Assert.Equal(targetUnit!.Position, intent.TargetPosition!.Value);
        }
    }
}
