using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The room a saved phase and its state make. A memento holds the phase beside a field for each room's state, so this is
/// where a save whose phase and state disagree is refused; see <see cref="RunRestoreRules"/>.
/// </summary>
internal static class RunRoomMapping
{
    /// <summary>
    /// Each room's state is created on entering its phase and cleared on the only ways out of it, so it is held exactly
    /// while the run is in that phase. The last room outcome is written on the way back to the map and cleared when the
    /// next node is selected. Entering a shrine opens the event on its node, which every shrine names
    /// (<see cref="MapContentAssignmentRule"/>), and resolving the event clears it.
    /// </summary>
    /// <exception cref="UnreachableStateException">The memento holds a room's state outside its phase, or not in it.</exception>
    public static RunRoom FromMemento(RunPositionMemento position)
    {
        RunPhase phase = position.Phase;
        RunRoomMemento room = position.Room;
        RunRoom?[] stateRooms =
        [
            HeldExactlyIn(phase, RunPhase.BattleReward, room.PendingReward, "pending reward", static reward => new RewardRoom(reward)),
            HeldExactlyIn(phase, RunPhase.VoidMarket, room.Stops.Shop, "open Void Market", static shop => new ShopRoom(shop)),
            HeldExactlyIn(phase, RunPhase.TreasureVault, room.Stops.Vault, "open vault", static vault => new VaultRoom(vault)),
            HeldExactlyIn(phase, RunPhase.ArmoryRelay, room.Stops.Armory, "open armory", static armory => new ArmoryRoom(armory)),
            HeldExactlyIn(phase, RunPhase.ForgeCamp, room.Stops.Forge, "open forge camp", static forge => new ForgeRoom(forge)),
            HeldExactlyIn(
                phase, RunPhase.ActTransition, room.PendingActTransition, "pending transition",
                static transition => new ActTransitionRoom(transition))
        ];
        UnreachableStateException.ThrowUnless(
            room.LastOutcome is null || phase == RunPhase.MapNavigation,
            $"Saved run is in the {phase} phase but holds the last room's outcome, which only the map shows.");
        UnreachableStateException.ThrowUnless(
            room.LastOutcome is null or { IsWellFormed: true },
            $"Saved run holds a room outcome ({room.LastOutcome}) whose amounts don't fit its kind.");
        UnreachableStateException.ThrowUnless(
            room.ActiveEventId is null || phase == RunPhase.AnomalyShrine,
            $"Saved run is in the {phase} phase but holds an active event.");
        return stateRooms.OfType<RunRoom>().SingleOrDefault() ?? RoomWithoutState(phase, room);
    }

    /// <summary>
    /// A room whose state, if any, the memento keeps beside the room fields: the map's outcome and the shrine's event.
    /// An ended run has no save and a phase no node holds isn't restored, both refused first by <see cref="RunPhaseRules"/>,
    /// so no other phase gets here.
    /// </summary>
    private static RunRoom RoomWithoutState(RunPhase phase, RunRoomMemento room) => phase switch
    {
        RunPhase.MapNavigation => new MapRoom(room.LastOutcome),
        RunPhase.InBattle => BattleRoom.Entered,
        RunPhase.AnomalyShrine => new ShrineRoom(
            room.ActiveEventId ?? throw new UnreachableStateException("Saved run is at a shrine but holds no active event.")),
        _ => throw new UnreachableStateException($"Saved run is in the {phase} phase, which has no room a save restores.")
    };

    private static RunRoom? HeldExactlyIn<TState>(
        RunPhase phase, RunPhase statePhase, TState? state, string stateName, Func<TState, RunRoom> room)
        where TState : class
    {
        UnreachableStateException.ThrowUnless(
            state is not null || phase != statePhase,
            $"Saved run is in the {phase} phase but holds no {stateName}.");
        UnreachableStateException.ThrowUnless(
            state is null || phase == statePhase,
            $"Saved run is in the {phase} phase but holds the {statePhase} phase's {stateName}.");
        return state is null ? null : room(state);
    }
}
