using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>What a hit reports about itself: where it came from, whether it was critical, and whether it broke a shield.</summary>
public sealed class DamageOriginTests
{
    private static BattleAggregate WithCriticalEnemy()
    {
        UnitDefinition enemy = new UnitDefinitionBuilder().Named(BattleBuilder.EnemyId, "Net Enemy").Build();
        UnitDefinition critter = enemy with { BaseStats = enemy.BaseStats with { Offense = enemy.BaseStats.Offense with { CritChance = 1.0 } } };
        return new BattleBuilder().WithUnit(critter).Build();
    }

    [Theory]
    [InlineData(DamageOrigin.Attack, true)]
    [InlineData(DamageOrigin.Ability, false)]
    [InlineData(DamageOrigin.Reflected, false)]
    [InlineData(DamageOrigin.Lethal, false)]
    [InlineData(DamageOrigin.Collision, false)]
    [InlineData(DamageOrigin.BlightBurn, false)]
    [InlineData(DamageOrigin.BlightDetonation, false)]
    [InlineData(DamageOrigin.PlasmaBurn, false)]
    [InlineData(DamageOrigin.RiftBleed, false)]
    [InlineData(DamageOrigin.OverloadArc, false)]
    public void OnlyAnAttackCanBeCritical(DamageOrigin origin, bool critical)
    {
        BattleAggregate battle = WithCriticalEnemy();
        Unit attacker = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);

        DamageResult hit = battle.DealDamage(attacker.Id, battle.PlayerCommanderId, 5, DamageType.True, origin);
        battle.EventBus.Flush();

        LandedDamage landed = Assert.Single(events.Events.OfType<DamageDealtEvent>()).Damage;
        Assert.Equal(critical, hit.WasCritical);
        Assert.Equal(critical, landed.IsCritical);
        Assert.Equal(origin, landed.Origin);
    }

    [Theory]
    [InlineData(DamageOrigin.Ability, true)]
    [InlineData(DamageOrigin.Collision, true)]
    [InlineData(DamageOrigin.Lethal, true)]
    [InlineData(DamageOrigin.Reflected, true)]
    [InlineData(DamageOrigin.Attack, false)]
    [InlineData(DamageOrigin.BlightBurn, false)]
    [InlineData(DamageOrigin.PlasmaBurn, false)]
    public void OnlyAnAbilityClassOriginCountsAsAbilityDamage(DamageOrigin origin, bool isAbility)
    {
        Assert.Equal(isAbility, new LandedDamage(1, 0, 1, DamageType.True, origin, false, false).IsAbilityDamage);
    }

    [Fact]
    public void AHitOnAnUnshieldedUnitBreaksNothing()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));

        DamageResult hit = battle.DealDamage(null, enemy.Id, 5, DamageType.True, DamageOrigin.Ability);

        Assert.False(hit.BrokeShield);
    }

    [Fact]
    public void AHitThatEmptiesAShieldReportsItBroken()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.GrantShield(null, enemy.Id, 6);
        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);

        DamageResult hit = battle.DealDamage(null, enemy.Id, 10, DamageType.True, DamageOrigin.Ability);
        battle.EventBus.Flush();

        Assert.True(hit.BrokeShield);
        Assert.True(Assert.Single(events.Events.OfType<DamageDealtEvent>()).Damage.BrokeShield);
    }

    [Fact]
    public void AHitThatLeavesAShieldDoesNotReportItBroken()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.GrantShield(null, enemy.Id, 10);

        DamageResult hit = battle.DealDamage(null, enemy.Id, 4, DamageType.True, DamageOrigin.Ability);

        Assert.False(hit.BrokeShield);
    }

    [Fact]
    public void AnExecuteReportsTheHealthAndShieldItTookAndNothingMore()
    {
        var edge = new ItemDefinition(new ItemDefId("item_net_edge"), "Net Edge", "", Passives: new ItemPassives(ExecuteThresholdPercent: 0.3));
        BattleAggregate battle = new BattleBuilder().WithCommanderItem(edge).Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.GrantShield(null, enemy.Id, 5);
        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);

        battle.DealDamage(battle.PlayerCommanderId, enemy.Id, 75, DamageType.True, DamageOrigin.Ability);
        battle.EventBus.Flush();

        LandedDamage finisher = Assert.Single(events.Events.OfType<DamageDealtEvent>(), e => e.Damage.Origin == DamageOrigin.Lethal).Damage;
        Assert.Equal(30, finisher.FinalAmount);
        Assert.False(enemy.IsAlive);
    }
}
