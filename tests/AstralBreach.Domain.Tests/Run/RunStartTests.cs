using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run.Restore;
using static AstralBreach.Domain.Tests.Run.EdgeCaseRun;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// What starting a run and moving it on to the next act check before they change anything: the breach depth the run is
/// played at, and that the content defines everything the commander and the map refer to.
/// </summary>
public sealed class RunStartTests
{
    [Theory]
    [InlineData(BreachDepthModifiers.MinBreachDepth - 1)]
    [InlineData(BreachDepthModifiers.MaxBreachDepth + 1)]
    public void ARunIsNeverStartedAtADepthItIsNotPlayedAt(int breachDepth)
    {
        ActMap map = MapOf(1, MapNodeType.ForgeCamp);

        ArgumentOutOfRangeException thrown = Assert.Throws<ArgumentOutOfRangeException>(() => StartAt(breachDepth, map, ContentFor(map, Cards)));

        Assert.Equal("breachDepth", thrown.ParamName);
        Assert.Equal(breachDepth, thrown.ActualValue);
    }

    [Theory]
    [InlineData(BreachDepthModifiers.MinBreachDepth)]
    [InlineData(BreachDepthModifiers.MaxBreachDepth)]
    public void ARunStartsAtTheShallowestAndTheDeepestDepth(int breachDepth)
    {
        ActMap map = MapOf(1, MapNodeType.ForgeCamp);

        RunAggregate run = StartAt(breachDepth, map, ContentFor(map, Cards));

        Assert.Equal(breachDepth, run.BreachDepth);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
    }

    [Fact]
    public void ARunIsNeverStartedWithACommanderTheContentDoesNotDefine()
    {
        ActMap map = MapOf(1, MapNodeType.ForgeCamp);
        var content = new TestContent(Commander with { Id = new CommanderDefId("cmd_other") }, map);

        UnknownContentException thrown = Assert.Throws<UnknownContentException>(() => Start(map, content));

        Assert.Equal(
            "A new run refers to content that doesn't exist: commander cmd_guard; commander unit unit_cmd_guard; " +
            "starter deck card card_unit; starter deck card card_order; starting relic relic_starter.",
            thrown.Message);
    }

    [Fact]
    public void ARunIsNeverStartedOnAMapNamingAnEncounterOrEventTheContentDoesNotDefine()
    {
        var shrineId = new MapNodeId(2);
        var bossId = new MapNodeId(3);
        MapNode[] nodes =
        [
            new(FirstRoomId, new MapNodePlacement(0, 0), MapNodeType.Skirmish, new EncounterDefId("enc_missing"), null, [shrineId]),
            new(shrineId, new MapNodePlacement(1, 0), MapNodeType.AnomalyShrine, null, new AnomalyEventDefId("evt_missing"), [bossId]),
            new(bossId, new MapNodePlacement(2, 0), MapNodeType.Boss, new EncounterDefId("enc_boss"), null, [])
        ];
        var map = new ActMap(1, nodes.Length, 1, nodes, bossId);

        UnknownContentException thrown = Assert.Throws<UnknownContentException>(() => Start(map, ContentFor(MapOf(1, MapNodeType.ForgeCamp), Cards)));

        Assert.Equal("A new run refers to content that doesn't exist: map node 1 encounter enc_missing; map node 2 event evt_missing.", thrown.Message);
    }

    [Fact]
    public void ARunNeverMovesOnToAMapNamingAnEncounterTheContentDoesNotDefine()
    {
        RunAggregate run = RestoreFixture.Restore(RestoreFixture.AtTransitionRelicClaimed(), RestoreFixture.Map);

        UnknownContentException thrown = Assert.Throws<UnknownContentException>(() => run.AdvanceToNextAct(MapOf(2, MapNodeType.Skirmish)));

        Assert.Equal("Act 2's map refers to content that doesn't exist: map node 1 encounter enc_first; map node 2 encounter enc_boss.", thrown.Message);
        Assert.Equal(RunPhase.ActTransition, run.Phase);
        Assert.Equal(1, run.ActNumber);
        Assert.Equal(RunOperationError.None, run.AdvanceToNextAct(RestoreFixture.MapFor(2)));
        Assert.Equal(2, run.ActNumber);
    }

    private static RunAggregate StartAt(int breachDepth, ActMap map, TestContent content) =>
        RunAggregate.StartNew(Commander, BattleModeKind.TacticalClash, seed: 0x5EEDUL, breachDepth, map, content, TestRuns.Stamp);
}
