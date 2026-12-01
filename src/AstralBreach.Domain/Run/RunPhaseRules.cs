using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The rules tying a run's phase to the state its screen needs and to the node it is on; see
/// <see cref="RunRestoreRules"/>. Runs after <see cref="RunMapRules"/>, so the current node is on the map. The phase and
/// its state are checked by mapping them to a room, in <see cref="RunRoomMapping"/>.
/// </summary>
internal static class RunPhaseRules
{
    /// <summary>The room the memento's phase and state make, once they fit each other and the current node.</summary>
    /// <exception cref="UnreachableStateException">The phase doesn't fit the state or the current node.</exception>
    public static RunRoom CheckedRoom(RunMemento memento, ActMap map)
    {
        MapNode? currentNode = memento.Position.CurrentNodeId is { } currentNodeId ? map.GetNode(currentNodeId) : null;
        CheckCurrentNode(memento.Position.Phase, currentNode);
        RunRoom room = RunRoomMapping.FromMemento(memento.Position);
        if (room is ShrineRoom shrine)
        {
            CheckShrineEvent(shrine, currentNode);
        }

        return room;
    }

    /// <summary>
    /// Selecting a node enters the phase its type leads to, and a won battle leads on to the reward or, after the boss,
    /// to the act transition (<see cref="MapNodePhases"/>). Every room but the boss's leads back to the map; the boss's
    /// leads to the next act or ends the run. A run that has ended, won or lost, deletes its save instead of writing one.
    /// </summary>
    private static void CheckCurrentNode(RunPhase phase, MapNode? currentNode)
    {
        UnreachableStateException.ThrowUnless(
            phase is not (RunPhase.Victory or RunPhase.Defeat),
            $"Saved run is in the {phase} phase; a run that has ended deletes its save.");
        if (phase == RunPhase.MapNavigation)
        {
            UnreachableStateException.ThrowUnless(
                currentNode?.NodeType != MapNodeType.Boss,
                $"Saved run is back on the map from boss node {currentNode?.Id}; beating the boss leaves the act.");
            return;
        }

        UnreachableStateException.ThrowUnless(currentNode is not null, $"Saved run is in the {phase} phase but on no map node.");
        UnreachableStateException.ThrowUnless(
            MapNodePhases.Holds(currentNode.NodeType, phase),
            $"Saved run is in the {phase} phase on {currentNode.NodeType} node {currentNode.Id}.");
    }

    /// <summary>
    /// Entering a shrine opens the event on its node, and every shrine has one (<see cref="MapContentAssignmentRule"/>).
    /// </summary>
    private static void CheckShrineEvent(ShrineRoom shrine, MapNode? currentNode) =>
        UnreachableStateException.ThrowUnless(
            shrine.EventId == currentNode?.EventId,
            $"Saved run's active event '{shrine.EventId}' is not the event on its shrine node, '{currentNode?.EventId}'.");
}
