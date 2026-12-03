using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class StatusHandlerTests
{
    [Fact]
    public void PlasmaBurnHandlerTicksEvery20TicksDealsFluxDamageAndDecaysOneStack()
    {
        var context = new MiniCombatContext();
        Unit target = context.AddUnit(1, Faction.Enemy, HexCoord.FromOffset(4, 2), maxHp: 100, armor: 10);
        target.AddStatusStacks(StatusType.PlasmaBurn, 4);

        var handler = new PlasmaBurnHandler();

        // Tick 0 and non-multiples of 20 do not trigger.
        handler.OnTick(context, target, tick: 0);
        handler.OnTick(context, target, tick: 19);
        Assert.Empty(context.DamageCalls);
        Assert.Equal(4, target.Statuses.GetStacks(StatusType.PlasmaBurn));

        // Tick 20 deals 4 * 3 = 12 Flux damage (ignores Armor) and decays to 3 stacks.
        handler.OnTick(context, target, tick: 20);
        Assert.Single(context.DamageCalls);
        Assert.Equal(12, context.DamageCalls[0].RawAmount);
        Assert.Equal(DamageType.Flux, context.DamageCalls[0].DamageType);
        Assert.Equal(88, target.CurrentHp);
        Assert.Equal(3, target.Statuses.GetStacks(StatusType.PlasmaBurn));

        // Tick 40 deals 3 * 3 = 9 Flux damage and decays to 2 stacks.
        handler.OnTick(context, target, tick: 40);
        Assert.Equal(2, context.DamageCalls.Count);
        Assert.Equal(9, context.DamageCalls[1].RawAmount);
        Assert.Equal(79, target.CurrentHp);
        Assert.Equal(2, target.Statuses.GetStacks(StatusType.PlasmaBurn));
    }

    [Fact]
    public void RiftBleedHandlerTriggersTrueDamageOnMoveAndAttack()
    {
        var context = new MiniCombatContext();
        Unit afflicted = context.AddUnit(1, Faction.Enemy, HexCoord.FromOffset(4, 2), maxHp: 100, armor: 20);
        Unit defender = context.AddUnit(2, Faction.Player, HexCoord.FromOffset(2, 2), maxHp: 100);
        afflicted.AddStatusStacks(StatusType.RiftBleed, 3);

        var handler = new RiftBleedHandler();

        handler.OnDomainEvent(context, new UnitMovedEvent(10, afflicted.Id, HexCoord.FromOffset(4, 2), HexCoord.FromOffset(3, 2)));
        handler.OnDomainEvent(context, new AttackExecutedEvent(15, afflicted.Id, defender.Id, Damage: 20, IsCritical: false));

        Assert.Equal(2, context.DamageCalls.Count);
        Assert.Equal(6, context.DamageCalls[0].RawAmount); // 3 stacks * 2 True damage, decays to 2
        Assert.Equal(4, context.DamageCalls[1].RawAmount); // 2 stacks * 2 True damage, decays to 1
        Assert.All(context.DamageCalls, call =>
        {
            Assert.Equal(afflicted.Id, call.TargetId);
            Assert.Equal(DamageType.True, call.DamageType);
        });
        // True damage ignores the unit's 20 Armor: 100 - 6 - 4 = 90, and 1 stack remains.
        Assert.Equal(90, afflicted.CurrentHp);
        Assert.Equal(1, afflicted.Statuses.GetStacks(StatusType.RiftBleed));
    }

    [Fact]
    public void OverloadHandlerConsumesStacksOnAbilityDamageAndArcsToUpTo2AdjacentAllies()
    {
        var context = new MiniCombatContext();
        HexCoord center = HexCoord.FromOffset(4, 2);
        Unit caster = context.AddUnit(1, Faction.Player, HexCoord.FromOffset(1, 2));
        Unit primaryTarget = context.AddUnit(2, Faction.Enemy, center, maxHp: 100);
        primaryTarget.AddStatusStacks(StatusType.Overload, 2); // 2 * 8 = 16 arc damage

        // Place 3 adjacent Enemy allies around primaryTarget (sorted by UnitId -> 3, 4 hit; 5 skipped).
        List<HexCoord> neighbors = context.Grid.GetValidNeighbors(center).ToList();
        Unit adjEnemyA = context.AddUnit(3, Faction.Enemy, neighbors[0], maxHp: 100);
        Unit adjEnemyB = context.AddUnit(4, Faction.Enemy, neighbors[1], maxHp: 100);
        Unit adjEnemyC = context.AddUnit(5, Faction.Enemy, neighbors[2], maxHp: 100);
        // Adjacent unit of opposite faction should never be hit by Overload arc.
        Unit adjPlayer = context.AddUnit(6, Faction.Player, neighbors[3], maxHp: 100);

        var handler = new OverloadHandler();

        // Non-ability damage must NOT consume Overload or arc.
        handler.OnDomainEvent(context, new DamageDealtEvent(5, caster.Id, primaryTarget.Id, center, new LandedDamage(10, 0, 10, DamageType.Kinetic, DamageOrigin.Attack, false, false)));
        Assert.Equal(2, primaryTarget.Statuses.GetStacks(StatusType.Overload));
        Assert.Empty(context.DamageCalls);

        // Ability damage consumes Overload and arcs to lowest-ID 2 adjacent allies,
        // even if the primary target was already removed from the grid upon dying.
        handler.OnDomainEvent(context, new DamageDealtEvent(6, caster.Id, primaryTarget.Id, center, new LandedDamage(20, 0, 20, DamageType.Flux, DamageOrigin.Ability, false, false)));

        Assert.Equal(0, primaryTarget.Statuses.GetStacks(StatusType.Overload));
        Assert.Equal(2, context.DamageCalls.Count);
        Assert.Equal(adjEnemyA.Id, context.DamageCalls[0].TargetId);
        Assert.Equal(adjEnemyB.Id, context.DamageCalls[1].TargetId);
        Assert.All(context.DamageCalls, c =>
        {
            Assert.Equal(16, c.RawAmount);
            Assert.Equal(DamageType.Flux, c.DamageType);
            Assert.Equal(DamageOrigin.OverloadArc, c.Origin);
        });
        Assert.Equal(84, adjEnemyA.CurrentHp);
        Assert.Equal(84, adjEnemyB.CurrentHp);
        Assert.Equal(100, adjEnemyC.CurrentHp);
        Assert.Equal(100, adjPlayer.CurrentHp);
    }

    [Fact]
    public void OverloadHandlerStillArcsWhenTriggeringAbilityKillsAndRemovesPrimaryTargetFromGrid()
    {
        var context = new MiniCombatContext();
        HexCoord center = HexCoord.FromOffset(4, 2);
        Unit caster = context.AddUnit(1, Faction.Player, HexCoord.FromOffset(1, 2));
        Unit primaryTarget = context.AddUnit(2, Faction.Enemy, center, maxHp: 10);
        primaryTarget.AddStatusStacks(StatusType.Overload, 2);

        List<HexCoord> neighbors = context.Grid.GetValidNeighbors(center).ToList();
        Unit adjEnemy = context.AddUnit(3, Faction.Enemy, neighbors[0], maxHp: 100);

        // Simulate lethal ability hit removing target from grid BEFORE EventBus flushes DamageDealtEvent.
        primaryTarget.ApplyDamage(50, DamageType.Flux);
        context.RemoveFromGrid(primaryTarget.Id);

        var handler = new OverloadHandler();
        handler.OnDomainEvent(context, new DamageDealtEvent(6, caster.Id, primaryTarget.Id, center, new LandedDamage(50, 0, 10, DamageType.Flux, DamageOrigin.Ability, false, false)));

        Assert.Equal(84, adjEnemy.CurrentHp);
    }

    [Fact]
    public void BlightHandlerDetonatesOnDeathDamagingAdjacentAlliesOnly()
    {
        var context = new MiniCombatContext();
        HexCoord deathPos = HexCoord.FromOffset(4, 2);
        Unit dyingUnit = context.AddUnit(1, Faction.Enemy, deathPos, maxHp: 100);
        dyingUnit.AddStatusStacks(StatusType.Blight, 5); // 5 * 3 = 15 Flux detonation

        List<HexCoord> neighbors = context.Grid.GetValidNeighbors(deathPos).ToList();
        Unit adjAllyA = context.AddUnit(2, Faction.Enemy, neighbors[0], maxHp: 100);
        Unit adjAllyB = context.AddUnit(3, Faction.Enemy, neighbors[1], maxHp: 100);
        Unit adjEnemy = context.AddUnit(4, Faction.Player, neighbors[2], maxHp: 100);
        Unit distantAlly = context.AddUnit(5, Faction.Enemy, HexCoord.FromOffset(6, 5), maxHp: 100);

        var listener = new StatusEventListener(context, [new BlightHandler()]);
        context.EventBus.RegisterListener(listener);

        context.EventBus.Publish(new UnitDiedEvent(30, dyingUnit.Id, adjEnemy.Id, dyingUnit.Faction, deathPos));
        context.EventBus.Flush();

        Assert.Equal(0, dyingUnit.Statuses.GetStacks(StatusType.Blight));
        Assert.Equal(2, context.DamageCalls.Count);
        Assert.Equal(85, adjAllyA.CurrentHp);
        Assert.Equal(85, adjAllyB.CurrentHp);
        Assert.Equal(100, adjEnemy.CurrentHp);
        Assert.Equal(100, distantAlly.CurrentHp);
    }
}
