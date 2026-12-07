using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Opt-in Awakened Boss pact on the current act's Star Chart: allows awakening an unvisited Act Boss into an
/// <see cref="SectorModifier.Overclocked"/> encounter while navigating the map.
/// </summary>
internal static class BossAwakening
{
    /// <summary>
    /// True iff the run is on the act map and the act's Boss node is unvisited and not already Overclocked.
    /// </summary>
    public static bool CanAwaken(RunState state)
    {
        if (state.Position.Phase != RunPhase.MapNavigation)
        {
            return false;
        }

        MapNode boss = state.Position.Map.GetNode(state.Position.Map.BossNodeId);
        return boss.NodeType == MapNodeType.Boss
            && !state.Position.VisitedNodeIds.Contains(boss.Id)
            && boss.Modifier != SectorModifier.Overclocked;
    }

    /// <summary>
    /// Marks the current act's Boss node <see cref="SectorModifier.Overclocked"/>; throws if <see cref="CanAwaken"/> is false.
    /// </summary>
    /// <exception cref="InvalidOperationException">The act's boss cannot currently be awakened.</exception>
    public static RunState Awaken(RunState state)
    {
        if (!CanAwaken(state))
        {
            throw new InvalidOperationException(RefusalReason(state));
        }

        ActMap awakenedMap = state.Position.Map.WithNodeModifier(state.Position.Map.BossNodeId, SectorModifier.Overclocked);
        return state with { Position = state.Position with { Map = awakenedMap } };
    }

    private static string RefusalReason(RunState state)
    {
        if (state.Position.Phase != RunPhase.MapNavigation)
        {
            return $"Cannot awaken the Act {state.ActNumber} boss during {state.Position.Phase}; the run must be on the Act Map.";
        }

        MapNode boss = state.Position.Map.GetNode(state.Position.Map.BossNodeId);
        if (state.Position.VisitedNodeIds.Contains(boss.Id))
        {
            return $"Cannot awaken Act {state.ActNumber} boss node {boss.Id}: it has already been visited.";
        }

        if (boss.Modifier == SectorModifier.Overclocked)
        {
            return $"Cannot awaken Act {state.ActNumber} boss node {boss.Id}: it is already Overclocked.";
        }

        return $"Cannot awaken Act {state.ActNumber} boss node {boss.Id}: node type is {boss.NodeType}, not Boss.";
    }
}
