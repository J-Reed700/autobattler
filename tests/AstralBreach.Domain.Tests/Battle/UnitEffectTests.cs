using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>What the battle's effects leave alone: a unit that has fallen, and a status of no stacks.</summary>
public sealed class UnitEffectTests
{
    [Fact]
    public void AFallenUnitTakesNoStatus()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.DealDamage(null, enemy.Id, 10_000, DamageType.True);

        battle.ApplyStatus(null, enemy.Id, StatusType.Blight, 3);

        Assert.Equal(0, enemy.Statuses.GetStacks(StatusType.Blight));
    }

    /// <summary>A cleanse finds nothing to lift from a unit that has fallen, so the afflictions it fell with stay.</summary>
    [Fact]
    public void ACleanseLeavesAFallenUnitsAfflictions()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.ApplyStatus(null, enemy.Id, StatusType.Blight, 2);
        battle.DealDamage(null, enemy.Id, 10_000, DamageType.True);

        battle.CleanseUnitStatuses(enemy.Id);

        Assert.Equal(2, enemy.Statuses.GetStacks(StatusType.Blight));
    }

    [Fact]
    public void NoAugmentAttachesToAFallenUnit()
    {
        AugmentDefId plain = new("aug_net_plain");
        var augment = new TriggerDefinition(plain, "Net Plain", "", new TriggerReaction("", TriggerPriority.Augment, false, false, []), new TriggerAttachment());
        BattleAggregate battle = new BattleBuilder().WithAugment(plain, augment).Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.DealDamage(null, enemy.Id, 10_000, DamageType.True);

        bool attached = battle.AttachAugment(enemy.Id, plain);

        Assert.False(attached);
        Assert.Empty(enemy.AttachedAugments);
    }

    /// <summary>A status of no stacks is no status: nothing is applied, so nothing is reported.</summary>
    [Fact]
    public void AStatusOfNoStacksIsNotReported()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);

        battle.ApplyStatus(null, enemy.Id, StatusType.Blight, 0);
        battle.EventBus.Flush();

        Assert.DoesNotContain(events.Events, e => e is StatusAppliedEvent);
    }
}
