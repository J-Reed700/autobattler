using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Which phase a run is in on a node of each type: the one selecting the node enters, then, after a battle won short of
/// winning the run, the one the win leads to. <see cref="RoomEntry"/> and <see cref="BattleCompletion"/> move the run
/// through these phases, and a saved run is checked against them.
/// </summary>
internal static class MapNodePhases
{
    /// <summary>The phase selecting a node of <paramref name="nodeType"/> enters.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="nodeType"/> is not a defined <see cref="MapNodeType"/>.</exception>
    public static RunPhase Entered(MapNodeType nodeType) => nodeType switch
    {
        MapNodeType.Skirmish or MapNodeType.Elite or MapNodeType.Boss => RunPhase.InBattle,
        MapNodeType.ForgeCamp => RunPhase.ForgeCamp,
        MapNodeType.VoidMarket => RunPhase.VoidMarket,
        MapNodeType.AnomalyShrine => RunPhase.AnomalyShrine,
        MapNodeType.TreasureVault => RunPhase.TreasureVault,
        MapNodeType.ArmoryRelay => RunPhase.ArmoryRelay,
        _ => throw new ArgumentOutOfRangeException(nameof(nodeType), nodeType, $"Node type {nodeType} leads to no room.")
    };

    /// <summary>The phase a battle won on a node of <paramref name="nodeType"/> leads to, unless it wins the run.</summary>
    public static RunPhase AfterBattleWon(MapNodeType nodeType) =>
        nodeType == MapNodeType.Boss ? RunPhase.ActTransition : RunPhase.BattleReward;

    /// <summary>
    /// Whether a run can be in <paramref name="phase"/> on a node of <paramref name="nodeType"/> before going back to the
    /// map: in the phase selecting the node entered, or, once its battle is won, in the phase the win led to.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="nodeType"/> is not a defined <see cref="MapNodeType"/>.</exception>
    public static bool Holds(MapNodeType nodeType, RunPhase phase)
    {
        RunPhase entered = Entered(nodeType);
        return phase == entered || (entered == RunPhase.InBattle && phase == AfterBattleWon(nodeType));
    }
}
