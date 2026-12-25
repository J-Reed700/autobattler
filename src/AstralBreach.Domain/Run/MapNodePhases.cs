using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Which phase a run is in on a node of each type: the one selecting the node enters, then, after a battle won short of
/// winning the run, the one the win leads to. <see cref="RoomEntry"/> and <see cref="BattleCompletion"/> move the run
/// through these phases, and a saved run is checked against them.
/// </summary>
internal static class MapNodePhases
{
    /// <summary>Whether selecting a node of <paramref name="nodeType"/> enters a room, so a map may hold such a node.</summary>
    public static bool LeadsToRoom(MapNodeType nodeType) => EnteredOrNone(nodeType) is not null;

    /// <summary>The phase selecting a node of <paramref name="nodeType"/> enters.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="nodeType"/> leads to no room (<see cref="LeadsToRoom"/>).</exception>
    public static RunPhase Entered(MapNodeType nodeType) =>
        EnteredOrNone(nodeType) ?? throw new ArgumentOutOfRangeException(nameof(nodeType), nodeType, $"Node type {nodeType} leads to no room.");

    /// <summary>
    /// The phase of each node type's room, and so the one statement of which node types lead to a room: any other has
    /// none.
    /// </summary>
    private static RunPhase? EnteredOrNone(MapNodeType nodeType) => nodeType switch
    {
        MapNodeType.Skirmish or MapNodeType.Elite or MapNodeType.Boss => RunPhase.InBattle,
        MapNodeType.ForgeCamp => RunPhase.ForgeCamp,
        MapNodeType.VoidMarket => RunPhase.VoidMarket,
        MapNodeType.AnomalyShrine => RunPhase.AnomalyShrine,
        MapNodeType.TreasureVault => RunPhase.TreasureVault,
        MapNodeType.ArmoryRelay => RunPhase.ArmoryRelay,
        _ => null
    };

    /// <summary>The phase a battle won on a node of <paramref name="nodeType"/> leads to, unless it wins the run.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="nodeType"/> is not a battle node.</exception>
    public static RunPhase AfterBattleWon(MapNodeType nodeType) => nodeType switch
    {
        MapNodeType.Boss => RunPhase.ActTransition,
        MapNodeType.Skirmish or MapNodeType.Elite => RunPhase.BattleReward,
        MapNodeType.ForgeCamp or MapNodeType.VoidMarket or MapNodeType.AnomalyShrine or
            MapNodeType.TreasureVault or MapNodeType.ArmoryRelay =>
            throw new ArgumentOutOfRangeException(nameof(nodeType), nodeType, $"Node type {nodeType} is not a battle node."),
        _ => throw new ArgumentOutOfRangeException(nameof(nodeType), nodeType, $"Undefined node type {nodeType}.")
    };

    /// <summary>
    /// Whether a run can be in <paramref name="phase"/> on a node of <paramref name="nodeType"/> before going back to the
    /// map: in the phase selecting the node entered, or, once its battle is won, in the phase the win led to.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="nodeType"/> leads to no room (<see cref="LeadsToRoom"/>).</exception>
    public static bool Holds(MapNodeType nodeType, RunPhase phase)
    {
        RunPhase entered = Entered(nodeType);
        return phase == entered || (entered == RunPhase.InBattle && phase == AfterBattleWon(nodeType));
    }
}
