using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Units;

/// <summary>
/// Cleanly removes a living unit from the battlefield without killing it: frees its footprint hexes, clears tracking
/// state, recounts synergies, and raises <see cref="UnitDespawnedEvent"/> without raising <see cref="UnitDiedEvent"/>
/// or granting kill rewards.
/// </summary>
internal sealed class UnitDespawner(
    BattleRoster roster,
    IReadOnlyList<Action<UnitId>> cleanups,
    BattleSynergies synergies,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    public bool Despawn(UnitId targetId)
    {
        Unit? target = roster.FindLiving(targetId);
        if (target is null)
        {
            return false;
        }

        HexCoord lastHex = roster.PositionOfPlaced(target);
        target.MarkDespawned();
        roster.RemoveFromBoard(target.Id);
        foreach (Action<UnitId> forget in cleanups)
        {
            forget(target.Id);
        }

        synergies.Recount(target.Faction);
        bus.Publish(new UnitDespawnedEvent(timeline.CurrentTick, target.Id, target.Faction, lastHex));
        return true;
    }
}
