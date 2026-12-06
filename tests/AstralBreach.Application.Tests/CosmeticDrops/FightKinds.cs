using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.CosmeticDrops;

/// <summary>Tells which kind of fight a run in battle is fighting, from the map node it stands on.</summary>
internal static class FightKinds
{
    /// <exception cref="InvalidOperationException">The run stands on no battle node, or on the boss of an act these tests don't know.</exception>
    public static FightKind Of(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        MapNodeId nodeId = snapshot.Map.Route.CurrentNodeId
            ?? throw new InvalidOperationException("The run stands on no map node, so it is in no fight.");
        MapNodeSnapshot node = snapshot.Map.GetNode(nodeId);
        RunProgressSnapshot progress = snapshot.Progress;
        return (node.NodeType, progress.ActNumber) switch
        {
            (MapNodeType.Skirmish, _) => FightKind.Skirmish,
            (MapNodeType.Elite, _) => node.Threat.Modifier == SectorModifier.Overclocked ? FightKind.ApexElite : FightKind.Elite,
            (MapNodeType.Boss, int act) when RunActs.CanWinIn(act) => FightKind.FinalBoss,
            (MapNodeType.Boss, 1) => FightKind.ActOneBoss,
            (MapNodeType.Boss, 2) => FightKind.ActTwoBoss,
            _ => throw new InvalidOperationException($"A {node.NodeType} node in act {progress.ActNumber} is no fight these tests know.")
        };
    }
}
