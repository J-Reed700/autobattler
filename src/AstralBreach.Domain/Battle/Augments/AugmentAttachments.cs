using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Augments;

/// <summary>
/// Attaches an augment a card, an item or an enchantment grants: fits it, gives the shields it and the Forge synergy
/// grant, promotes the unit when the augment says so, and reports it.
/// </summary>
internal sealed class AugmentAttachments(
    AugmentCatalog augments,
    AugmentFitter fitter,
    UnitEffects effects,
    PlayerSynergies synergies,
    UnitPromotions promotions,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    /// <summary>
    /// Attaches <paramref name="augmentDefId"/> to <paramref name="target"/>; false when the target has fallen or the
    /// augment is not in the catalog.
    /// </summary>
    public bool Attach(Unit target, AugmentDefId augmentDefId)
    {
        if (!target.IsAlive || augments.Find(augmentDefId) is not TriggerDefinition augment)
        {
            return false;
        }

        fitter.Fit(target, augment);
        effects.GrantShield(target.Id, target.Id, augment.GrantShieldOnAttach);
        if (target.Faction == Faction.Player)
        {
            effects.GrantShield(target.Id, target.Id, TraitSynergyService.GetForgeArmamentShield(synergies.Active));
        }

        if (augment.PromotesTargetOnAttach)
        {
            promotions.Promote(target.Id);
        }

        bus.Publish(new AugmentAttachedEvent(timeline.CurrentTick, target.Id, augmentDefId));
        return true;
    }
}
