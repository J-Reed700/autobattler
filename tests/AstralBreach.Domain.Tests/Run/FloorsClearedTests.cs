using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.EdgeCaseRun;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// The floors a run has cleared within an act, on the small run of <see cref="EdgeCaseRun"/>: a node's floor counts once
/// its battle is won or its room is left for the map. The Application's tests count whole acts on the game's own maps.
/// </summary>
public sealed class FloorsClearedTests
{
    [Fact]
    public void AnActStartsWithNoFloorOfItClearedYet()
    {
        Assert.Equal(0, RunOn(MapNodeType.Skirmish).FloorsCleared);
    }

    [Fact]
    public void ABattlesFloorIsNotClearedWhileTheBattleIsFought()
    {
        RunAggregate run = RunOn(MapNodeType.Skirmish);

        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId));

        Assert.Equal(0, run.FloorsCleared);
    }

    [Fact]
    public void ABattlesFloorIsClearedOnceTheBattleIsWonAndStaysClearedOnTheMap()
    {
        RunAggregate run = RunOn(MapNodeType.Skirmish);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId));

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, NoCosmetics));
        int choosingTheReward = run.FloorsCleared;
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());

        Assert.Equal((1, 1), (choosingTheReward, run.FloorsCleared));
    }

    [Fact]
    public void TheFloorTheCommanderFellOnIsNotCleared()
    {
        RunAggregate run = RunOn(MapNodeType.Skirmish);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId));

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Defeat, 0, NoCosmetics));

        Assert.Equal(RunPhase.Defeat, run.Phase);
        Assert.Single(run.VisitedNodeIds);
        Assert.Equal(0, run.FloorsCleared);
    }

    [Fact]
    public void ARoomsFloorIsClearedOnceTheRunLeavesItForTheMap()
    {
        RunAggregate run = RunOn(MapNodeType.ForgeCamp);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId));
        int inTheRoom = run.FloorsCleared;

        Assert.Equal(RunOperationError.None, run.UseForgeRest());

        Assert.Equal(RunPhase.MapNavigation, run.Phase);
        Assert.Equal((0, 1), (inTheRoom, run.FloorsCleared));
    }

    [Fact]
    public void TheBossFloorIsClearedOnceTheBossFallsAndTheActEnds()
    {
        RunAggregate run = RunOn(MapNodeType.ForgeCamp);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId));
        Assert.Equal(RunOperationError.None, run.UseForgeRest());
        Assert.Equal(RunOperationError.None, run.SelectNode(run.Map.BossNodeId));

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, NoCosmetics));

        Assert.Equal(RunPhase.ActTransition, run.Phase);
        Assert.Equal(run.Map.TotalFloors, run.FloorsCleared);
    }

    private static RunAggregate RunOn(MapNodeType firstRoom)
    {
        ActMap map = MapOf(1, firstRoom);
        return Start(map, ContentFor(map, Cards).WithStockedShelves(Commander.FactionTag));
    }
}
