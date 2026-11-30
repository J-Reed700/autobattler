using AstralBreach.Domain.Battle.Deployment;
using AstralBreach.Domain.Battle.Economy;
using AstralBreach.Domain.Battle.Spawning;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Damage;

/// <summary>
/// Handles a unit's death: it leaves the board; a player unit's card goes back to the deck, it may leave a Swarm drone
/// and the synergies are recounted; an enemy may bank first-kill energy; and the death is reported.
/// </summary>
internal sealed class UnitDeaths(
    BattleRoster roster,
    Repositioning repositioning,
    CommandEconomy economy,
    SwarmDrones drones,
    PlayerSynergies synergies,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    public void Handle(Unit dead, UnitId? killerId)
    {
        HexCoord lastHex = roster.PositionOfPlaced(dead);
        roster.RemoveFromBoard(dead.Id);
        repositioning.Forget(dead.Id);
        switch (dead.Faction)
        {
            case Faction.Player:
                if (dead.SourceCardId.HasValue)
                {
                    economy.ReturnCardOf(dead);
                }

                drones.OnPlayerUnitDied(dead, lastHex);
                synergies.Recount();
                break;
            case Faction.Enemy:
                economy.OnEnemyKilled();
                break;
            default:
                throw new InvalidOperationException($"Unit {dead.Id.Value} fights for {dead.Faction}, neither the player nor the enemy.");
        }

        bus.Publish(new UnitDiedEvent(timeline.CurrentTick, dead.Id, killerId, dead.Faction, lastHex));
    }
}
