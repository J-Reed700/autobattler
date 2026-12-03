using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run.Rooms;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>The seed a battle is fought on: the run's and the node's, so one node of one run always plays the same.</summary>
public sealed class RunSeedsTests
{
    private static RunAggregate Run(ulong seed) =>
        ForgeCampRun.Start(TestMaps.Linear((MapNodeType.Skirmish, null, null), (MapNodeType.Skirmish, null, null)), seed);

    [Fact]
    public void ANodeOfARunAlwaysHasTheSameBattleSeed()
    {
        RunAggregate run = Run(11UL);
        MapNode node = run.Map.GetNode(new MapNodeId(1));

        Assert.Equal(RunSeeds.ForBattle(run, node), RunSeeds.ForBattle(run, node));
    }

    [Fact]
    public void DifferentNodesAndDifferentRunSeedsHaveDifferentBattleSeeds()
    {
        RunAggregate run = Run(11UL);
        MapNode first = run.Map.GetNode(new MapNodeId(1));
        MapNode second = run.Map.GetNode(new MapNodeId(2));

        Assert.NotEqual(RunSeeds.ForBattle(run, first), RunSeeds.ForBattle(run, second));
        Assert.NotEqual(RunSeeds.ForBattle(run, first), RunSeeds.ForBattle(Run(12UL), first));
    }
}
