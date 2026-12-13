using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Damage;
using AstralBreach.Domain.Battle.Queries;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle.Queries;

public sealed class BattleUnitReadoutsTests
{
    private static readonly DeployedCardLoadout BaseLoadout = new(UpgradeLevel: 0, PromotionTiers.Base, Enchantment: null, EquippedItems: []);
    private readonly ITargetingPolicy _targeting = new TargetingPolicyResolver();

    [Fact]
    public void ComputesCooldownsEffectiveStatsTargetAndLockForBothFactions()
    {
        (BattleAggregate battle, Unit ally, Unit enemy) = BuildChronoClash();
        ally.AddMana(75.0);
        ally.StartAttackCooldown(6.5);
        ally.StartMoveCooldown(4);
        ally.StartDashCooldown(12);
        ally.StartBlinkRecovery(3);
        battle.LockTarget(ally.Id, enemy.Id);

        IReadOnlyDictionary<UnitId, UnitCombatReadout> readouts = BattleUnitReadouts.Compute(battle, _targeting);
        UnitCombatReadout allyReadout = readouts[ally.Id];

        Assert.Equal(6.5, allyReadout.Cooldowns.AttackTicksRemaining);
        Assert.Equal(BasicAttackCadence.TicksPerAttack(ally, battle.SynergiesOf(Faction.Player)), allyReadout.Cooldowns.AttackIntervalTicks, precision: 10);
        Assert.Equal((4, 12, 3, 0), (allyReadout.Cooldowns.MoveTicksRemaining, allyReadout.Cooldowns.DashTicksRemaining, allyReadout.Cooldowns.BlinkRecoveryTicksRemaining, allyReadout.Cooldowns.FreezeTicksRemaining));
        Assert.Equal(BasicAttackCadence.EffectiveHaste(ally, battle.SynergiesOf(Faction.Player)), allyReadout.EffectiveHaste, precision: 10);
        Assert.Equal(BasicAttackDamage.For(ally, battle.SynergiesOf(Faction.Player)), allyReadout.EffectiveAttackDamage);
        Assert.False(allyReadout.CanCastAbility);
        Assert.False(allyReadout.IsTaunted);

        UnitTargetReadout target = Assert.IsType<UnitTargetReadout>(allyReadout.Target);
        Assert.Equal((enemy.Id, HexCoord.FromOffset(3, 2), true, true, true), (target.TargetUnitId, target.TargetPosition, target.IsLocked, target.IsInRange, target.WillCastAbilitySoon));
        Assert.Equal(ally.Id, readouts[enemy.Id].Target?.TargetUnitId);
    }

    [Fact]
    public void ReportsFreezeTicksTauntOverrideAndCommanderThreat()
    {
        (BattleAggregate battle, Unit bulwark, Unit enemy) = BuildBulwarkPeelClash();
        battle.DealDamage(enemy.Id, battle.PlayerCommanderId, 12, DamageType.Kinetic, DamageOrigin.Attack);
        enemy.AddStatusStacks(StatusType.Stasis, StatusContainer.StasisFreezeThreshold);

        IReadOnlyDictionary<UnitId, UnitCombatReadout> readouts = BattleUnitReadouts.Compute(battle, _targeting);

        UnitCombatReadout enemyReadout = readouts[enemy.Id];
        Assert.Equal(StatusContainer.StasisFreezeDurationTicks, enemyReadout.Cooldowns.FreezeTicksRemaining);
        Assert.True(enemyReadout.IsTaunted);
        Assert.Equal(TargetReason.Taunted, enemyReadout.Target?.Reason);
        Assert.Equal(bulwark.Id, enemyReadout.Target?.TargetUnitId);
        Assert.True(enemyReadout.CommanderThreat > 0.0);

        UnitCombatReadout bulwarkReadout = readouts[bulwark.Id];
        Assert.Equal(TargetReason.CommanderDefense, bulwarkReadout.Target?.Reason);
        Assert.Equal(enemy.Id, bulwarkReadout.Target?.TargetUnitId);
    }

    [Fact]
    public void ImminentAbilityThresholdMatchesExactBoundary()
    {
        UnitDefinition casterDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_imminent_caster"), "Caster").Build();
        var unit = new Unit(new UnitId(10), casterDef, Faction.Player);

        unit.AddMana(69.0);
        Assert.False(BattleUnitReadouts.IsAbilityImminent(unit));

        unit.AddMana(1.0);
        Assert.True(BattleUnitReadouts.IsAbilityImminent(unit));
    }

    private static (BattleAggregate Battle, Unit Ally, Unit Enemy) BuildChronoClash()
    {
        UnitDefinition allyDef = new UnitDefinitionBuilder()
            .Named(new UnitDefId("unit_readout_ally"), "Readout Ally")
            .WithMaxHp(100).WithAttack(18).WithRange(2).WithHaste(1.25).WithTraits(UnitTrait.Chrono).Build();
        UnitDefinition partnerDef = new UnitDefinitionBuilder()
            .Named(new UnitDefId("unit_readout_partner"), "Chrono Partner")
            .WithTraits(UnitTrait.Chrono).Build();
        UnitDefinition enemyDef = new UnitDefinitionBuilder()
            .Named(new UnitDefId("unit_readout_enemy"), "Readout Enemy")
            .WithMaxHp(120).WithAttack(14).WithRange(1).Build();

        BattleAggregate battle = new BattleBuilder()
            .WithUnit(allyDef).WithUnit(partnerDef).WithUnit(enemyDef)
            .WithSpawns(new EnemySpawnSpec(enemyDef.Id, Col: 3, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();
        Unit ally = battle.TryDeployUnitFromCard(allyDef.Id, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(1), BaseLoadout)!;
        battle.TryDeployUnitFromCard(partnerDef.Id, Faction.Player, HexCoord.FromOffset(0, 0), new CardInstanceId(2), BaseLoadout);
        return (battle, ally, battle.GetAliveUnits(Faction.Enemy).Single());
    }

    private static (BattleAggregate Battle, Unit Bulwark, Unit Enemy) BuildBulwarkPeelClash()
    {
        UnitDefinition bulwarkDef = new UnitDefinitionBuilder()
            .Named(new UnitDefId("unit_readout_bulwark"), "Readout Bulwark")
            .Moving(MovementArchetype.Bulwark).WithMaxHp(150).WithAttack(10).WithRange(1).Build();
        UnitDefinition attackerDef = new UnitDefinitionBuilder()
            .Named(new UnitDefId("unit_readout_attacker"), "Readout Attacker")
            .WithMaxHp(100).WithAttack(15).WithRange(1).Build();

        BattleAggregate battle = new BattleBuilder()
            .WithUnit(bulwarkDef).WithUnit(attackerDef)
            .WithSpawns(new EnemySpawnSpec(attackerDef.Id, Col: 2, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();
        Unit bulwark = battle.TryDeployUnitFromCard(bulwarkDef.Id, Faction.Player, HexCoord.FromOffset(1, 2), new CardInstanceId(1), BaseLoadout)!;
        return (battle, bulwark, battle.GetAliveUnits(Faction.Enemy).Single());
    }
}
