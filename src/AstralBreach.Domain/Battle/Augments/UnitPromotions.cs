using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Augments;

/// <summary>
/// Promotes a unit a tier and fits the augment its new tier unlocks: at Veteran the one its definition names, or else
/// its movement archetype's; at Apex the apex unlock. A unit deployed from a card at a starting tier takes each tier's
/// unlock as it is promoted past it, as a promotion in battle does.
/// </summary>
internal sealed class UnitPromotions(
    AugmentCatalog augments,
    AugmentFitter fitter,
    BattleRoster roster,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    /// <summary>
    /// Promotes a living unit on the board by one tier and reports it, queued with the events of the command it happens
    /// in and delivered with them.
    /// </summary>
    public bool TryPromote(UnitId unitId) => TryPromoteFromCard(unitId, PromotionTiers.Base);

    /// <summary>
    /// Promotes a living unit on the board using a unit card's starting tier, fitting every tier unlock passed along
    /// the way and reporting the resulting tier once.
    /// </summary>
    public bool TryPromoteFromCard(UnitId unitId, int cardStartingTier)
    {
        if (!PromotionTiers.IsStartingTier(cardStartingTier))
        {
            throw new ArgumentOutOfRangeException(
                nameof(cardStartingTier),
                cardStartingTier,
                $"A card's starting tier is {PromotionTiers.Base} to {PromotionTiers.Apex}.");
        }

        Unit? unit = roster.FindLiving(unitId);
        HexCoord? hex = roster.PositionOf(unitId);
        if (unit is null || !hex.HasValue)
        {
            return false;
        }

        int targetTier = PromotionTiers.TierAfterCardPromotion(unit.Tier, cardStartingTier);
        while (unit.Tier < targetTier)
        {
            unit.Promote();
            FitUnlockOfCurrentTier(unit);
        }

        bus.Publish(new UnitPromotedEvent(timeline.CurrentTick, unit.Id, unit.Tier, hex.Value));
        return true;
    }

    /// <summary>Fits the augment that the tier <paramref name="unit"/> has just reached unlocks, if it unlocks one.</summary>
    public void FitUnlockOfCurrentTier(Unit unit)
    {
        switch (unit.Stage)
        {
            case PromotionStage.Veteran:
                TriggerDefinition unlock = unit.Definition.Promotion.Tier2UnlockTriggerId is AugmentDefId named
                    ? augments.Get(named)
                    : augments.Tier2UnlockOf(unit.Definition.Profile.MovementArchetype);
                FitOnce(unit, unlock);
                break;
            case PromotionStage.Apex:
                FitOnce(unit, augments.ApexUnlock);
                break;
            case PromotionStage.Base:
            case PromotionStage.PastApex:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(unit), unit.Stage, "Undefined promotion stage.");
        }
    }

    /// <summary>A unit already carrying the unlock does not take it twice.</summary>
    private void FitOnce(Unit unit, TriggerDefinition augment)
    {
        if (!unit.AttachedAugments.Any(attached => attached.Id == augment.Id))
        {
            fitter.Fit(unit, augment);
        }
    }
}
