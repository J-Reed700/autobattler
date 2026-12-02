using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Visits one act-map node at a time: picks it with <see cref="MapRoutePlanner"/>, clicks it on the star chart,
/// then lets <see cref="RoomResolver"/> work through the screens it opens.
/// </summary>
public sealed class MapWalker
{
    private readonly SmokeContext _ctx;
    private readonly MapRoutePlanner _planner = new();
    private readonly RoomResolver _rooms;

    public MapWalker(SmokeContext ctx)
    {
        _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
        _rooms = new RoomResolver(ctx);
    }

    /// <summary>Visits the node that best widens screen coverage.</summary>
    public Task<NodeOutcome> VisitNextNodeAsync() => VisitAsync(_planner.ChooseForCoverage);

    /// <summary>Visits a battle node when one is reachable, otherwise moves on toward one.</summary>
    public Task<NodeOutcome> VisitNextBattleAsync() => VisitAsync(_planner.ChooseBattle);

    private async Task<NodeOutcome> VisitAsync(Func<RunSnapshot, MapNodeId> choose)
    {
        SmokeContext.Require(_ctx.Screens.Current == PrimaryScreen.ActMap, "map nodes are selected from the act map");
        RunSnapshot run = _ctx.Probe.Run;
        MapNodeId nodeId = choose(run);
        MapNodeSnapshot node = run.Map.GetNode(nodeId);
        _planner.RecordVisit(node.NodeType);

        _ctx.Step($"act {run.Progress.ActNumber} floor {node.Placement.Floor}: select {node.NodeType} node {nodeId}");
        _ctx.Screens.ActMap.SmokeSelectNode(nodeId);
        await _ctx.WaitUntilAsync(
            () => _ctx.Screens.Current != PrimaryScreen.ActMap,
            $"the {node.NodeType} node to open its screen");
        return await _rooms.ResolveUntilMapAsync(run.Progress.ActNumber);
    }
}
