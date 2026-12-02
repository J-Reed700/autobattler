using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The rules a run's map and its place on it keep; see <see cref="RunRestoreRules"/>.</summary>
internal static class RunMapRules
{
    /// <exception cref="UnreachableStateException">The map or the run's place on it breaks one of the rules.</exception>
    public static void Check(RunMemento memento, ActMap map)
    {
        CheckMap(map);
        CheckRoute(memento, map);
    }

    /// <summary>
    /// A run is only played on maps <see cref="MapGeneration.ActMapGenerator"/> returns, and it returns only maps that pass
    /// <see cref="ActMapRuleValidator.ForPlayableMaps"/>. A saved map is held to the same rules, so a map the generator
    /// would have thrown away can't be restored.
    /// </summary>
    private static void CheckMap(ActMap map)
    {
        ActMapValidationResult result = ActMapRuleValidator.ForPlayableMaps().Validate(map);
        UnreachableStateException.ThrowUnless(
            result.IsValid,
            $"Saved map breaks the map rules: {string.Join("; ", result.Violations.Select(static violation => $"[{violation.RuleName}] {violation.Message}"))}");
    }

    /// <summary>
    /// Selecting a node makes it the current node and adds it to the visited ones, and only a node the current one links
    /// to can be selected, starting on floor 0; a new act clears both. So the visited nodes are one path, a node a floor
    /// from floor 0, that ends at the current node.
    /// </summary>
    private static void CheckRoute(RunMemento memento, ActMap map)
    {
        List<MapNode> route = VisitedByFloor(memento, map);
        for (int floor = 0; floor < route.Count; floor++)
        {
            UnreachableStateException.ThrowUnless(
                route[floor].Placement.Floor == floor,
                $"Saved run has visited node {route[floor].Id} on floor {route[floor].Placement.Floor} but none on floor {floor}; a run visits one node a floor, from floor 0.");
        }

        for (int floor = 1; floor < route.Count; floor++)
        {
            UnreachableStateException.ThrowUnless(
                route[floor - 1].NextNodeIds.Contains(route[floor].Id),
                $"Saved visited node {route[floor].Id} is not linked from visited node {route[floor - 1].Id}, the one before it.");
        }

        CheckCurrentNode(memento.Position.CurrentNodeId, route, map);
    }

    private static List<MapNode> VisitedByFloor(RunMemento memento, ActMap map)
    {
        var route = new List<MapNode>(memento.Position.VisitedNodeIds.Count);
        foreach (MapNodeId visitedId in memento.Position.VisitedNodeIds)
        {
            MapNode? visited = map.TryGetNode(visitedId);
            UnreachableStateException.ThrowUnless(visited is not null, $"Saved visited node {visitedId} is not on the saved map.");
            UnreachableStateException.ThrowUnless(!route.Contains(visited), $"Saved run has visited node {visitedId} twice.");
            route.Add(visited);
        }

        route.Sort(static (a, b) => a.Placement.Floor.CompareTo(b.Placement.Floor));
        return route;
    }

    private static void CheckCurrentNode(MapNodeId? currentNodeId, List<MapNode> route, ActMap map)
    {
        if (currentNodeId is not { } currentId)
        {
            UnreachableStateException.ThrowUnless(route.Count == 0, "Saved run has visited nodes but has no current node.");
            return;
        }

        UnreachableStateException.ThrowUnless(
            map.TryGetNode(currentId) is not null,
            $"Saved current node {currentId} is not on the saved map.");
        UnreachableStateException.ThrowUnless(route.Count > 0, $"Saved run is on node {currentId} but has visited none.");
        UnreachableStateException.ThrowUnless(
            route[^1].Id == currentId,
            $"Saved current node {currentId} is not the last node the run visited, {route[^1].Id}.");
    }
}
