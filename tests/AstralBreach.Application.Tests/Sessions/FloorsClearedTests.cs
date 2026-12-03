using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Application.Tests.Persistence.SaveSweep;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// The floors cleared that a run's snapshot carries, on the game's own maps of twelve floors an act: every floor of a
/// won run, all of each act before the one the run is in, and none of the floor the commander fell on.
/// </summary>
public sealed class FloorsClearedTests : IClassFixture<ActTransitionSaveFixture>, IDisposable
{
    // The golden master's run, which the fixture plays to its first act transition.
    private const ulong GoldenSeed = 0x5EED1001UL;

    private readonly ActTransitionSaveFixture _atTransition;
    private readonly RunSaveFile _save = new();

    public FloorsClearedTests(ActTransitionSaveFixture atTransition)
    {
        _atTransition = atTransition;
    }

    public void Dispose() => _save.Dispose();

    [Fact]
    public void AWonRunHasClearedAllThirtySixFloorsOfItsThreeActs()
    {
        // Against fights the autopilot always wins, so the run is won whatever the shipped fights' difficulty is.
        JsonContentCatalog catalog = PushoverContent.Load();
        var request = new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, GoldenSeed, BreachDepth: 0);
        RunSession session = TestHelpers.StartRun(request, catalog, new BattleFactory(catalog), new InMemoryRunRepository());

        RunAutopilot.Play(session, rotationOffset: 0);

        RunSnapshot won = session.GetSnapshot();
        Assert.Equal(RunPhase.Victory, won.Phase);
        Assert.Equal(36, won.Progress.FloorsCleared);
    }

    [Fact]
    public void ARunLostInActTwosFirstNodeHasClearedActOnesTwelveFloorsAlone()
    {
        RunSession session = ResumeAtTheTransition();
        Assert.Equal(RunOperationError.None, session.ProceedToNextAct().Error);
        Assert.Equal(RunOperationError.None, session.SelectMapNode(FirstSkirmish(session.GetSnapshot().Map)).Error);

        PassiveBattle.Lose(session, TestHelpers.NewPlayer(_atTransition.Content.Catalog));

        RunSnapshot lost = session.GetSnapshot();
        Assert.Equal(RunPhase.Defeat, lost.Phase);
        Assert.Single(lost.Map.Route.VisitedNodeIds);
        Assert.Equal(12, lost.Progress.FloorsCleared);
    }

    [Fact]
    public void ARunOnTheMapBetweenNodesHasClearedEachNodeItVisited()
    {
        RunSession session = _atTransition.Content.StartRun(new InMemoryRunRepository(), GoldenSeed);
        var policy = new RunPolicy(rotationOffset: 6);
        RunSnapshot snapshot = session.GetSnapshot();
        while (snapshot is not { Phase: RunPhase.MapNavigation, Map.Route.VisitedNodeIds.Count: 2 })
        {
            policy.Act(session, snapshot);
            snapshot = session.GetSnapshot();
        }

        Assert.Equal(2, snapshot.Progress.FloorsCleared);
    }

    [Fact]
    public void ARunInABattleHasNotClearedTheBattlesFloorYet()
    {
        RunSession session = _atTransition.Content.StartRun(new InMemoryRunRepository(), GoldenSeed);

        Assert.Equal(RunOperationError.None, session.SelectMapNode(FirstSkirmish(session.GetSnapshot().Map)).Error);

        RunSnapshot inBattle = session.GetSnapshot();
        Assert.Equal(RunPhase.InBattle, inBattle.Phase);
        Assert.Equal(0, inBattle.Progress.FloorsCleared);
    }

    private RunSession ResumeAtTheTransition()
    {
        _atTransition.CopySaveTo(_save.FilePath);
        return _atTransition.Content.Resume(_save.Reopen());
    }

    // A map's first floor always holds skirmishes, and an act's map opens with only its first floor reachable.
    private static MapNodeId FirstSkirmish(ActMapSnapshot map) =>
        map.Route.ReachableNodeIds.Select(map.GetNode).First(static node => node.NodeType == MapNodeType.Skirmish).Id;
}
