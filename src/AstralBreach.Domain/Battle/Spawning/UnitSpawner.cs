using AstralBreach.Domain.Battle.Augments;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Triggers;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>
/// Brings a unit into the battle: places it with the stats it enters with, puts its innate triggers and any doctrine
/// triggers it bears into play, promotes it to the tier it arrives at, settles it on its side, and reports its arrival.
/// </summary>
internal sealed class UnitSpawner(
    BattleRoster roster,
    SectorSpawnScaling scaling,
    IBattleTriggers triggers,
    UnitSettling settling,
    UnitPromotions promotions,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    /// <summary>The unit that has arrived, or null when its hex is off the board or taken.</summary>
    public Unit? TrySpawn(UnitArrival arrival)
    {
        Unit? unit = roster.TryPlace(arrival, scaling.StatsFor(arrival));
        if (unit is null)
        {
            return null;
        }

        // The innate and doctrine triggers go in first, as they do for a unit promoted in battle, so that the unlocks a
        // starting tier brings fire after them on the same event.
        foreach (TriggerDefinition carried in arrival.Definition.Kit.InnateTriggers.Concat(arrival.DoctrineTriggers))
        {
            triggers.Register(carried, unit.Id, arrival.Faction);
        }

        PromoteToStartingTier(unit, arrival);

        settling.Settle(unit);
        bus.Publish(new UnitDeployedEvent(timeline.CurrentTick, unit.Id, arrival.Definition.Id, arrival.Faction, arrival.Position));
        return unit;
    }

    /// <summary>
    /// Places the player's commander on <paramref name="start"/> with the HP and Max HP it brings from the run; a battle
    /// cannot open without it.
    /// </summary>
    public Unit DeployCommander(BattleCommander commander, HexCoord start) =>
        TrySpawn(new UnitArrival(commander.Definition, Faction.Player, start, SourceCardId: null, commander.StartingHp, commander.RunMaxHp))
        ?? throw new InvalidOperationException("Failed to place Player Commander.");

    /// <summary>
    /// Takes the unit up to the tier it arrives at, one promotion at a time, for an enemy and a deployed card alike,
    /// without announcing a promotion. Each tier passed brings its unlock when the arrival carries them.
    /// </summary>
    private void PromoteToStartingTier(Unit unit, UnitArrival arrival)
    {
        if (!PromotionTiers.IsStartingTier(arrival.StartingTier))
        {
            throw new ArgumentOutOfRangeException(
                nameof(arrival),
                arrival.StartingTier,
                $"A unit's starting tier is {PromotionTiers.Base} to {PromotionTiers.Apex}.");
        }

        for (int tier = PromotionTiers.Base; tier < arrival.StartingTier; tier++)
        {
            unit.Promote();
            if (arrival.CarriesTierUnlocks)
            {
                promotions.FitUnlockOfCurrentTier(unit);
            }
        }
    }
}
