using AstralBreach.Domain.Battle.Deployment;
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
/// triggers it bears into play, settles it on its side, and reports its arrival.
/// </summary>
internal sealed class UnitSpawner(
    BattleRoster roster,
    SectorSpawnScaling scaling,
    IBattleTriggers triggers,
    Repositioning repositioning,
    BattleSynergies synergies,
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

        PromoteToStartingTier(unit, arrival.StartingTier);

        foreach (TriggerDefinition carried in arrival.Definition.Kit.InnateTriggers.Concat(arrival.DoctrineTriggers))
        {
            triggers.Register(carried, unit.Id, arrival.Faction);
        }

        Settle(unit);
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
    /// A player unit may be repositioned; an enemy takes the sector's starting shield; either joins its side's synergy
    /// count.
    /// </summary>
    private void Settle(Unit unit)
    {
        switch (unit.Faction)
        {
            case Faction.Player:
                repositioning.Track(unit);
                break;
            case Faction.Enemy:
                unit.AddShield(scaling.EnemyStartingShield(unit));
                break;
            default:
                throw new InvalidOperationException($"Unit {unit.Id.Value} fights for {unit.Faction}, neither the player nor the enemy.");
        }

        synergies.Recount(unit.Faction);
    }

    private static void PromoteToStartingTier(Unit unit, int startingTier)
    {
        if (startingTier < PromotionTiers.Base)
        {
            throw new ArgumentOutOfRangeException(nameof(startingTier), startingTier, "A unit's starting tier cannot be below 1.");
        }

        for (int tier = PromotionTiers.Base; tier < startingTier; tier++)
        {
            unit.Promote();
        }
    }
}
