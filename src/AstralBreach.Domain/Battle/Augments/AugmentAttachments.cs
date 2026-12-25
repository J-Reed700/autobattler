using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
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
    BattleSynergies synergies,
    UnitPromotions promotions,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    /// <summary>
    /// Attaches <paramref name="augmentDefId"/> to <paramref name="target"/>; false when the target has fallen. An
    /// augment missing from the catalog is a fault.
    /// </summary>
    public bool TryAttach(Unit target, AugmentDefId augmentDefId)
    {
        TriggerDefinition augment = augments.Get(augmentDefId);
        if (!target.IsAlive)
        {
            return false;
        }

        fitter.Fit(target, augment);
        effects.GrantShield(target.Id, target.Id, augment.Attachment.Shield);
        effects.GrantShield(target.Id, target.Id, synergies.For(target.Faction).ForgeArmamentShield);

        if (augment.Attachment.PromotesTarget && !promotions.TryPromote(target.Id))
        {
            throw new InvalidOperationException($"Unit {target.Id.Value} could not be promoted while attaching augment '{augmentDefId}'.");
        }

        bus.Publish(new AugmentAttachedEvent(timeline.CurrentTick, target.Id, augmentDefId));
        return true;
    }
}
