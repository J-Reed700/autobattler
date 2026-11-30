using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The rules tying a run's phase to the state its screen needs and to the node it is on; see
/// <see cref="RunRestoreRules"/>. Runs after <see cref="RunMapRules"/>, so the current node is on the map.
/// </summary>
internal static class RunPhaseRules
{
    /// <exception cref="UnreachableStateException">The phase doesn't fit the state or the current node.</exception>
    public static void Check(RunMemento memento, ActMap map)
    {
        MapNode? currentNode = memento.CurrentNodeId is { } currentNodeId ? map.GetNode(currentNodeId) : null;
        CheckCurrentNode(memento.Phase, currentNode);
        CheckPhaseState(memento);
        CheckEvent(memento, currentNode);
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
    /// Each room's state is created on entering its phase and cleared on the only ways out of it, so it is held exactly
    /// while the run is in that phase. The last event summary is written on the way back to the map and cleared when the
    /// next node is selected.
    /// </summary>
    private static void CheckPhaseState(RunMemento memento)
    {
        RequireStateExactlyIn(memento.Phase, RunPhase.BattleReward, memento.PendingReward is not null, "pending reward");
        RequireStateExactlyIn(memento.Phase, RunPhase.VoidMarket, memento.ActiveShop is not null, "open Void Market");
        RequireStateExactlyIn(memento.Phase, RunPhase.TreasureVault, memento.ActiveVault is not null, "open vault");
        RequireStateExactlyIn(memento.Phase, RunPhase.ArmoryRelay, memento.ActiveArmory is not null, "open armory");
        RequireStateExactlyIn(memento.Phase, RunPhase.ActTransition, memento.PendingActTransition is not null, "pending transition");
        UnreachableStateException.ThrowUnless(
            memento.LastEventSummary is null || memento.Phase == RunPhase.MapNavigation,
            $"Saved run is in the {memento.Phase} phase but holds the last event's summary, which only the map shows.");
    }

    /// <summary>
    /// Entering a shrine opens the event on its node, and every shrine has one (<see cref="MapContentAssignmentRule"/>);
    /// resolving the event clears it.
    /// </summary>
    private static void CheckEvent(RunMemento memento, MapNode? currentNode)
    {
        if (memento.Phase != RunPhase.AnomalyShrine)
        {
            UnreachableStateException.ThrowUnless(
                memento.ActiveEventId is null,
                $"Saved run is in the {memento.Phase} phase but holds an active event.");
            return;
        }

        UnreachableStateException.ThrowUnless(memento.ActiveEventId is not null, "Saved run is at a shrine but holds no active event.");
        UnreachableStateException.ThrowUnless(
            memento.ActiveEventId == currentNode?.EventId,
            $"Saved run's active event '{memento.ActiveEventId}' is not the event on its shrine node, '{currentNode?.EventId}'.");
    }

    private static void RequireStateExactlyIn(RunPhase phase, RunPhase statePhase, bool holdsState, string state)
    {
        UnreachableStateException.ThrowUnless(
            holdsState || phase != statePhase,
            $"Saved run is in the {phase} phase but holds no {state}.");
        UnreachableStateException.ThrowUnless(
            !holdsState || phase == statePhase,
            $"Saved run is in the {phase} phase but holds the {statePhase} phase's {state}.");
    }
}
