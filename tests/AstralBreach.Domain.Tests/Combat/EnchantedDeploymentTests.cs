using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.EnchantmentContent;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class EnchantedDeploymentTests
{
    private readonly EnchantmentFixture _fixture = new();

    [Fact]
    public void DeployUnitFromCardWithUpgradeAndEnchantmentGrantsStatsShieldAndAugmentTrigger()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        var enchantment = new CardEnchantmentDefinition(
            new EnchantmentDefId("ench_barrier"),
            "Barrier Core",
            "Grants stats, starting shield, and Pulse Barrier.",
            new StatModifier { MaxHp = 25, Attack = 5, Flux = 10, Armor = 4, Haste = 0.20, Leech = 0.15 },
            new LoadoutOpening(StartingShield: 18, GrantedAugmentId: PulseBarrierId));

        HexCoord deployHex = HexCoord.FromOffset(1, 2);
        Unit? unit = battle.TryDeployUnitFromCard(
            TrooperDefId,
            Faction.Player,
            deployHex,
            new CardInstanceId(1),
            new DeployedCardLoadout(UpgradeLevel: 1, PromotionTiers.Base, enchantment, []));

        Assert.NotNull(unit);
        Assert.Equal(140, unit.Stats.MaxHp); // 100 * 1.15 + 25
        Assert.Equal(140, unit.CurrentHp);
        Assert.Equal(28, unit.Stats.Offense.Attack); // 20 * 1.15 + 5
        Assert.Equal(33, unit.Stats.Offense.Flux);   // 20 * 1.15 + 10
        Assert.Equal(4, unit.Stats.Armor);
        Assert.Equal(1.20, unit.Stats.Offense.Haste, precision: 3);
        Assert.Equal(0.15, unit.Stats.Leech, precision: 3);
        Assert.Equal(18, unit.Shield);

        TriggerDefinition attached = Assert.Single(unit.AttachedAugments);
        Assert.Equal(PulseBarrierId, attached.Id);
        Assert.Contains(_fixture.Events.Events, e => e is AugmentAttachedEvent ae && ae.TargetUnitId == unit.Id && ae.AugmentId == PulseBarrierId);

        // Trigger PulseStarted -> attached Pulse Barrier augment executes and adds +12 shield.
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Equal(30, unit.Shield);
    }

    [Fact]
    public void VolatileReactorDiesOffTheGridAndRecordsItsLastPosition()
    {
        (BattleAggregate battle, Unit reactorUnit) = DeployReactorBesideEnemies();

        KillReactor(battle, reactorUnit);

        Assert.False(reactorUnit.IsAlive);
        Assert.Null(battle.Grid.GetUnitPosition(reactorUnit.Id));

        UnitDiedEvent diedEvent = Assert.Single(_fixture.Events.Events.OfType<UnitDiedEvent>(), e => e.UnitId == reactorUnit.Id);
        Assert.Equal(ReactorHex, diedEvent.LastPosition);
    }

    [Fact]
    public void VolatileReactorFiresCenteredOnTheDyingUnitsLastPositionAfterRemovalFromGrid()
    {
        (BattleAggregate battle, Unit reactorUnit) = DeployReactorBesideEnemies();
        Unit adjacentEnemy = EnchantmentFixture.UnitAt(battle, 3, 2);
        Unit distantEnemy = EnchantmentFixture.UnitAt(battle, 6, 5);
        int adjHpBefore = adjacentEnemy.CurrentHp;
        int distantHpBefore = distantEnemy.CurrentHp;

        KillReactor(battle, reactorUnit);

        // Adjacent enemy took 20 Flux damage centered on LastPosition; distant enemy was untouched.
        Assert.Equal(adjHpBefore - 20, adjacentEnemy.CurrentHp);
        Assert.Equal(distantHpBefore, distantEnemy.CurrentHp);
    }

    private static readonly HexCoord ReactorHex = HexCoord.FromOffset(2, 2);

    private (BattleAggregate Battle, Unit Reactor) DeployReactorBesideEnemies()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_reactor"),
            "Reactor Test",
            [
                new EnemySpawnSpec(EnemyGruntDefId, 3, 2, StartingTier: PromotionTiers.Base), // Adjacent to (2, 2)
                new EnemySpawnSpec(EnemyTankDefId, 6, 5, StartingTier: PromotionTiers.Base)   // Distant from (2, 2)
            ],
            BattlefieldLayout.Standard7x6);

        BattleAggregate battle = _fixture.CreateBattle([], encounter);
        var enchantment = new CardEnchantmentDefinition(
            new EnchantmentDefId("ench_reactor"),
            "Volatile Core",
            "Attaches Volatile Reactor",
            Opening: new LoadoutOpening(GrantedAugmentId: VolatileReactorId));

        Unit? reactorUnit = battle.TryDeployUnitFromCard(
            TrooperDefId,
            Faction.Player,
            ReactorHex,
            new CardInstanceId(1),
            new DeployedCardLoadout(UpgradeLevel: 0, PromotionTiers.Base, enchantment, []));

        Assert.NotNull(reactorUnit);
        return (battle, reactorUnit);
    }

    private static void KillReactor(BattleAggregate battle, Unit reactorUnit)
    {
        Unit adjacentEnemy = EnchantmentFixture.UnitAt(battle, 3, 2);
        battle.DealDamage(adjacentEnemy.Id, reactorUnit.Id, reactorUnit.CurrentHp + 50, DamageType.True, DamageOrigin.Attack);
        battle.EventBus.Flush();
    }
}
