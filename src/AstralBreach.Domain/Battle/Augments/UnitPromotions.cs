using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Augments;

/// <summary>
/// Promotes a unit a tier and fits the augment its new tier unlocks: at tier 2 the one its definition names, or else
/// its movement archetype's; at tier 3 Apex Surge.
/// </summary>
internal sealed class UnitPromotions(
    AugmentCatalog augments,
    AugmentFitter fitter,
    BattleRoster roster,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    /// <summary>
    /// The engine names its built-in unlocks, this one and each archetype's tier 2 one; content that leaves one out
    /// leaves that tier without an unlock.
    /// </summary>
    private static readonly AugmentDefId ApexSurgeId = new("tier3_apex_surge");

    /// <summary>
    /// Promotes a living unit on the board and reports it. The report is delivered at once, with every event before
    /// it, even when the promotion happens inside another command (an augment that promotes, or every second
    /// reforging), because the battle has always delivered them there and its records keep that order.
    /// </summary>
    public bool Promote(UnitId unitId)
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
        if (unit.Tier == 2)
        {
            if (unit.Definition.Promotion.Tier2UnlockTriggerId is AugmentDefId named)
            {
                FitOnce(unit, named, augments.Get(named));
            }
            else
            {
                FitBuiltIn(unit, DefaultTier2UnlockId(unit.Definition.Profile.MovementArchetype));
            }
        }
        else if (unit.Tier == 3)
        {
            FitBuiltIn(unit, ApexSurgeId);
        }
    }

    private void FitBuiltIn(Unit unit, AugmentDefId id)
    {
        if (augments.Find(id) is TriggerDefinition augment)
        {
            FitOnce(unit, id, augment);
        }
    }

    /// <summary>A unit already carrying the unlock does not take it twice.</summary>
    private void FitOnce(Unit unit, AugmentDefId id, TriggerDefinition augment)
    {
        if (!unit.AttachedAugments.Any(attached => attached.Id == id))
        {
            fitter.Fit(unit, augment);
        }
    }

    private static AugmentDefId DefaultTier2UnlockId(MovementArchetype archetype) => archetype switch
    {
        MovementArchetype.Bulwark => new AugmentDefId("tier2_bulwark_bastion"),
        MovementArchetype.Vanguard => new AugmentDefId("tier2_vanguard_cleave"),
        MovementArchetype.Skirmisher => new AugmentDefId("tier2_skirmisher_volley"),
        MovementArchetype.PhaseStalker => new AugmentDefId("tier2_stalker_ambush"),
        MovementArchetype.Swarm => new AugmentDefId("tier2_swarm_brood"),
        MovementArchetype.Anchor => new AugmentDefId("tier2_banner_overdrive"),
        _ => throw new ArgumentOutOfRangeException(nameof(archetype), archetype, "Every movement archetype has a tier 2 unlock."),
    };
}
