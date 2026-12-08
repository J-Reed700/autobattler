using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>A card deployed at a starting tier registers its innate triggers before the unlocks that tier brings.</summary>
public sealed class CardTierTriggerOrderTests
{
    private const int InnateShield = 5;
    private const int UnlockShield = 7;
    private static readonly UnitDefId WatcherId = new("unit_net_watcher");
    private static readonly AugmentDefId UnlockId = new("aug_net_unlock");

    /// <summary>Each trigger shields every ally, so an amount repeats; the order the amounts first appear in is the order the triggers fired.</summary>
    [Fact]
    public void AnInnateTriggerFiresBeforeTheUnlockOfAStartingTierOnTheSameEvent()
    {
        UnitDefinition watcher = new UnitDefinitionBuilder()
            .Named(WatcherId, "Net Watcher")
            .WithInnateTriggers(ShieldOnAlliedAttack("trigger_net_innate", InnateShield))
            .UnlockingAtTier2(UnlockId)
            .Build();
        BattleBuilder builder = new BattleBuilder()
            .WithUnit(watcher)
            .WithAugment(UnlockId, ShieldOnAlliedAttack(UnlockId.Value, UnlockShield));
        foreach (TriggerDefinition unlock in PromotionUnlocks.Inert())
        {
            builder.WithAugment(unlock.Id, unlock);
        }

        RecordingEventListener events = RecordingEventListener.AttachTo(builder.Bus);
        BattleAggregate battle = builder.Build();
        battle.BeginCommandPhase();
        var loadout = new DeployedCardLoadout(UpgradeLevel: 0, PromotionTiers.Veteran, Enchantment: null, EquippedItems: []);
        Assert.NotNull(battle.TryDeployUnitFromCard(WatcherId, Faction.Player, HexCoord.FromOffset(1, 1), new CardInstanceId(9), loadout));

        battle.EventBus.Publish(new AttackExecutedEvent(battle.CurrentTick, battle.PlayerCommander.Id, battle.GetAliveUnits(Faction.Enemy)[0].Id, Damage: 1, IsCritical: false));
        battle.EventBus.Flush();

        Assert.Equal([InnateShield, UnlockShield], events.Events.OfType<ShieldGainedEvent>().Select(gained => gained.Amount).Distinct());
    }

    private static TriggerDefinition ShieldOnAlliedAttack(string id, int shield) =>
        new(
            new AugmentDefId(id),
            id,
            string.Empty,
            new TriggerReaction(
                DomainEventKinds.For<AttackExecutedEvent>(),
                TriggerPriority.Innate,
                TriggerScope.Allied,
                [new TargetedStep(new AllSelector(TargetSide.Allies), [new GrantShieldAction(new FlatAmount(shield))], [])],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment());
}
