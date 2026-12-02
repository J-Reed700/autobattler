using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Transitions;

/// <summary>Which map nodes a run on the branching map can enter, and when.</summary>
public sealed class NodeSelectionTests
{
    private readonly RunAggregate _run = StartOnTheBranchingMap();

    [Fact]
    public void ANodeAFloorAheadIsNotReachableBeforeAFloorZeroNodeIsSelected()
    {
        // Floor 1 node is unreachable before selecting a Floor 0 node.
        RunOperationError unreachable = _run.SelectNode(new MapNodeId(3));

        Assert.Equal(RunOperationError.NodeNotReachable, unreachable);
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
        Assert.Null(_run.CurrentNodeId);
    }

    [Fact]
    public void AnUnknownNodeIsNotReachable()
    {
        RunOperationError missing = _run.SelectNode(new MapNodeId(999));

        Assert.Equal(RunOperationError.NodeNotReachable, missing);
    }

    [Fact]
    public void AFloorZeroNodeEntersItsBattle()
    {
        RunOperationError ok = _run.SelectNode(new MapNodeId(1));

        Assert.Equal(RunOperationError.None, ok);
        Assert.Equal(RunPhase.InBattle, _run.Phase);
        Assert.Equal(new MapNodeId(1), _run.CurrentNodeId);
        Assert.Contains(new MapNodeId(1), _run.VisitedNodeIds);
    }

    [Fact]
    public void ANodeCannotBeSelectedWhileInBattle()
    {
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));

        RunOperationError wrongPhase = _run.SelectNode(new MapNodeId(3));

        Assert.Equal(RunOperationError.WrongPhase, wrongPhase);
    }

    private static RunAggregate StartOnTheBranchingMap()
    {
        ActMap map = TestMaps.BranchingFloorZero();
        return Start(VanguardWorld.Commander(), map, 42UL, VanguardWorld.Content(VanguardWorld.Commander(), map));
    }
}
