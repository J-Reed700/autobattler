using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>A trigger scoped to allies answers an attack by whose unit makes it, the attacker's side, and not by whose unit takes it.</summary>
public sealed class TriggerScopeTests
{
    private const int Shield = 5;
    private static readonly UnitDefId WatcherId = new("unit_net_watcher");

    [Fact]
    public void AnAlliedTriggerAnswersAnAttackAnAllyMakes()
    {
        (BattleAggregate battle, Unit watcher) = BattleWithWatcher();

        Attack(battle, attacker: battle.PlayerCommander, target: Enemy(battle));

        Assert.Equal(Shield, watcher.Shield);
    }

    [Fact]
    public void AnAlliedTriggerIgnoresAnAttackOnAnAllyByAFoe()
    {
        (BattleAggregate battle, Unit watcher) = BattleWithWatcher();

        Attack(battle, attacker: Enemy(battle), target: battle.PlayerCommander);

        Assert.Equal(0, watcher.Shield);
    }

    private static (BattleAggregate Battle, Unit Watcher) BattleWithWatcher()
    {
        UnitDefinition watcher = new UnitDefinitionBuilder()
            .Named(WatcherId, "Net Watcher")
            .WithInnateTriggers(ShieldOnAlliedAttack())
            .Build();
        BattleAggregate battle = new BattleBuilder().WithUnit(watcher).Build();
        battle.BeginCommandPhase();
        Unit? deployed = battle.TryDeployUnitFromCard(WatcherId, Faction.Player, HexCoord.FromOffset(1, 1), new CardInstanceId(9), DeployedCardLoadouts.Plain);
        Assert.NotNull(deployed);
        return (battle, deployed);
    }

    private static Unit Enemy(BattleAggregate battle) => battle.GetAliveUnits(Faction.Enemy)[0];

    private static void Attack(BattleAggregate battle, Unit attacker, Unit target)
    {
        battle.EventBus.Publish(new AttackExecutedEvent(battle.CurrentTick, attacker.Id, target.Id, Damage: 1, IsCritical: false));
        battle.EventBus.Flush();
    }

    private static TriggerDefinition ShieldOnAlliedAttack() =>
        new(
            new AugmentDefId("trigger_net_watch"),
            "Net Watch",
            string.Empty,
            new TriggerReaction(
                DomainEventKinds.For<AttackExecutedEvent>(),
                TriggerPriority.Innate,
                TriggerScope.Allied,
                [new TargetedStep(new AllSelector(TargetSide.Allies), [new GrantShieldAction(new FlatAmount(Shield))], [])],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment());
}
