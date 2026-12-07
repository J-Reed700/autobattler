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
    /// Promotes a living unit on the board and reports it, queued with the events of the command it happens in and
    /// delivered with them.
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
        return true;
    }

    /// <summary>
    /// Brings a newly deployed player unit up to its card's permanent <paramref name="startingTier"/>, fitting each
    /// unlocked promotion augment without publishing mid-battle promotion events.
    /// </summary>
    public void PromoteToStartingTier(Unit unit, int startingTier)
    {
        ArgumentNullException.ThrowIfNull(unit);
        if (!PromotionTiers.IsDeckStartingTier(startingTier))
        {
            throw new ArgumentOutOfRangeException(nameof(startingTier), startingTier, "A deck card's starting tier is 1 to 3.");
        }

        for (int tier = PromotionTiers.Base; tier < startingTier; tier++)
        {
            unit.Promote();
            UnlockTier(unit);
        }
    }

    private void UnlockTier(Unit unit)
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
