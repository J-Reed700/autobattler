using AstralBreach.Domain.Battle.Triggers;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Puts the battle's listeners on its bus: the status rules, and each trigger put into play. It lives beside the
/// aggregate, not with the collaborators that put triggers into play, because the status rules and a trigger's effects
/// act on the whole battle, which those collaborators never see.
/// </summary>
internal sealed class BattleTriggers(IBattleCombatContext battle, IEffectExecutor effects, IDomainEventBus bus) : IBattleTriggers
{
    /// <summary>
    /// Puts the status rules of <paramref name="statusHandlers"/> and the triggers of <paramref name="relics"/> into
    /// play before anything arrives, so they hear every unit that does.
    /// </summary>
    public void RegisterStanding(IReadOnlyList<IStatusEffectHandler> statusHandlers, IReadOnlyList<RelicDefinition> relics)
    {
        bus.RegisterListener(new StatusEventListener(battle, statusHandlers));
        foreach (TriggerDefinition relicTrigger in relics.Select(relic => relic.Trigger).OfType<TriggerDefinition>())
        {
            Register(relicTrigger, ownerId: null, Faction.Player);
        }
    }

    public void Register(TriggerDefinition trigger, UnitId? ownerId, Faction ownerFaction)
    {
        TriggerReaction reaction = trigger.Reaction
            ?? throw new InvalidOperationException($"Trigger '{trigger.Id}' answers no event, so it cannot be put into play.");
        bus.RegisterListener(new DomainTriggerListener(battle, effects, reaction, ownerId, ownerFaction));
    }
}
