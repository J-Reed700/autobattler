using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Augments;

/// <summary>
/// Promotes a unit a tier and fits the augment its new tier unlocks: at tier 2 the one its definition names, or else
/// its movement archetype's; at tier 3 the apex unlock.
/// </summary>
internal sealed class UnitPromotions(
    AugmentCatalog augments,
    AugmentFitter fitter,
    BattleRoster roster,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    /// <summary>
    /// Promotes a living unit on the board and reports it. The report is delivered at once, with every event before
    /// it, even when the promotion happens inside another command (an augment that promotes, or every second
    /// reforging), because the battle has always delivered them there and its records keep that order.
    /// </summary>
    public bool TryPromote(UnitId unitId)
    {
        Unit? unit = roster.FindLiving(unitId);
        HexCoord? hex = roster.PositionOf(unitId);
        if (unit is null || !hex.HasValue)
        {
            return false;
        }

        unit.Promote();
        UnlockTier(unit);
        bus.Publish(new UnitPromotedEvent(timeline.CurrentTick, unit.Id, unit.Tier, hex.Value));
        bus.Flush();
        return true;
    }

    private void UnlockTier(Unit unit)
    {
        if (unit.Tier == PromotionTiers.Veteran)
        {
            TriggerDefinition unlock = unit.Definition.Promotion.Tier2UnlockTriggerId is AugmentDefId named
                ? augments.Get(named)
                : augments.Tier2UnlockOf(unit.Definition.Profile.MovementArchetype);
            FitOnce(unit, unlock);
        }
        else if (unit.Tier == PromotionTiers.Apex)
        {
            FitOnce(unit, augments.ApexUnlock);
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
