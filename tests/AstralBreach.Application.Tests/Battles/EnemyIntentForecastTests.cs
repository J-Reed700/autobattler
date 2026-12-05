using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Battles;

/// <summary>The forecast of what each enemy will do next, in a battle's opening snapshot.</summary>
public sealed class EnemyIntentForecastTests : IClassFixture<RealContentFixture>
{
    private readonly RealContentFixture _content;
    private readonly BattleSnapshot _snapshot;

    public EnemyIntentForecastTests(RealContentFixture content)
    {
        _content = content;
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

    [Fact]
    public void EnemyIntentReasonsReflectCommanderHuntAndTaunt()
    {
        var encounterId = new EncounterDefId("enc_act1_phantom_cutthroats");
        var setup = TestHelpers.StandardSetup(
            encounterId,
            TestHelpers.CommanderVaelisId,
            commanderHp: 88,
            [new CardDefId("card_aegis_bulwark"), new CardDefId("card_aegis_bulwark")],
            seed: 99UL);

        BattleSession huntSession = _content.BattleFactory.CreateBattle(setup);
        BattleSnapshot before = huntSession.GetSnapshot();
        UnitSnapshot phantom = Assert.Single(before.Battlefield.Units, u => u.Profile.DefId == new UnitDefId("enemy_rift_phantom") && u.Position == HexCoord.FromOffset(4, 2));
        UnitSnapshot trooper = Assert.Single(before.Battlefield.Units, u => u.Profile.DefId == new UnitDefId("breach_trooper"));
        Assert.Equal(TargetReason.CommanderHunt, IntentOf(before, phantom.Id).Reason);
        Assert.Equal(TargetReason.Role, IntentOf(before, trooper.Id).Reason);

        Assert.True(huntSession.Execute(new PlayCardCommand(before.Deck.Hand[0].InstanceId, HexCoord.FromOffset(1, 2))).Succeeded);
        Assert.Equal(TargetReason.CommanderHunt, IntentOf(huntSession.GetSnapshot(), phantom.Id).Reason);

        BattleSession tauntSession = _content.BattleFactory.CreateBattle(setup);
        BattleSnapshot tauntBefore = tauntSession.GetSnapshot();
        Assert.True(tauntSession.Execute(new PlayCardCommand(tauntBefore.Deck.Hand[0].InstanceId, HexCoord.FromOffset(2, 2))).Succeeded);
        Assert.Equal(TargetReason.Taunted, IntentOf(tauntSession.GetSnapshot(), phantom.Id).Reason);
    }

    private static EnemyIntentSnapshot IntentOf(BattleSnapshot snap, UnitId enemyId)
    {
        Assert.NotNull(snap.Forecast.EnemyIntents);
        return Assert.Single(snap.Forecast.EnemyIntents, i => i.EnemyUnitId == enemyId);
    }
}
