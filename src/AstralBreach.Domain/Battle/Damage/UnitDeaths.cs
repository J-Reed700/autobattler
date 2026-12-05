using AstralBreach.Domain.Battle.Economy;
using AstralBreach.Domain.Battle.Spawning;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Damage;

/// <summary>
/// Handles a unit's death: it leaves the board; a player unit's card goes back to the deck; an enemy may bank
/// first-kill energy; either may leave its side's Swarm summon, and its side's synergies are recounted; and the death
/// is reported.
/// </summary>
internal sealed class UnitDeaths(
    BattleRoster roster,
    IReadOnlyList<Action<UnitId>> cleanups,
    CommandEconomy economy,
    SwarmSummons swarm,
    BattleSynergies synergies,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    public void Handle(Unit dead, UnitId? killerId)
    {
        HexCoord lastHex = roster.PositionOfPlaced(dead);
        roster.RemoveFromBoard(dead.Id);
        foreach (Action<UnitId> forget in cleanups)
        {
            forget(dead.Id);
        }
        switch (dead.Faction)
        {
            case Faction.Player:
                if (dead.SourceCardId.HasValue)
                {
                    economy.ReturnCardOf(dead);
                }

                break;
            case Faction.Enemy:
                economy.OnEnemyKilled();
                break;
            default:
                throw new InvalidOperationException($"Unit {dead.Id.Value} fights for {dead.Faction}, neither the player nor the enemy.");
        }

        swarm.OnUnitDied(dead, lastHex);
        synergies.Recount(dead.Faction);

        bus.Publish(new UnitDiedEvent(timeline.CurrentTick, dead.Id, killerId, dead.Faction, lastHex));
    }
}
