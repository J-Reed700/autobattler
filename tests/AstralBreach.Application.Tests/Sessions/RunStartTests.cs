using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>What a new run holds when it starts, for each commander the run can start with.</summary>
public sealed class RunStartTests : IClassFixture<RealContentFixture>, IDisposable
{
    private const ulong Seed = 20260101UL;

    private readonly RealContentFixture _content;
    private readonly RunSaveFile _save = new();

    public RunStartTests(RealContentFixture content) => _content = content;

    public static TheoryData<string> Commanders => new() { "vaelis", "kaelen" };

    public void Dispose() => _save.Dispose();

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheRunHasTheChosenCommander(string commanderId)
    {
        RunSnapshot snapshot = Start(commanderId);
        CommanderDefinition commander = _content.Catalog.GetCommander(new CommanderDefId(commanderId));

        Assert.Equal(new CommanderDefId(commanderId), snapshot.Commander.Definition.Id);
        Assert.Equal(commander.Name, snapshot.Commander.Definition.Name);
        Assert.Equal(commander.Blurb.Title, snapshot.Commander.Definition.Blurb.Title);
        Assert.Equal(commander.FactionTag, snapshot.Commander.Definition.FactionTag);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheRunUsesTacticalClash(string commanderId)
    {
        Assert.Equal(BattleModeKind.TacticalClash, Start(commanderId).Settings.Mode);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheRunStartsInActOne(string commanderId)
    {
        Assert.Equal(1, Start(commanderId).Progress.ActNumber);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheCommanderStartsAtFullHealth(string commanderId)
    {
        RunSnapshot snapshot = Start(commanderId);
        UnitDefinition commanderUnit = _content.Catalog.GetUnit(_content.Catalog.GetCommander(new CommanderDefId(commanderId)).UnitDefId);

        Assert.Equal(commanderUnit.BaseStats.MaxHp, snapshot.Commander.MaxHp);
        Assert.Equal(snapshot.Commander.MaxHp, snapshot.Commander.CurrentHp);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheRunStartsOnTheMapBeforeAnyNodeIsEntered(string commanderId)
    {
        RunSnapshot snapshot = Start(commanderId);

        Assert.Equal(RunPhase.MapNavigation, snapshot.Phase);
        Assert.Null(snapshot.Map.Route.CurrentNodeId);
        Assert.Empty(snapshot.Map.Route.VisitedNodeIds);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheDeckIsTheCommandersStarterDeck(string commanderId)
    {
        RunSnapshot snapshot = Start(commanderId);
        CommanderDefinition commander = _content.Catalog.GetCommander(new CommanderDefId(commanderId));

        Assert.Equal(commander.StartingKit.DeckCardIds.Count, snapshot.Inventory.Deck.Count);
        Assert.Equal(
            commander.StartingKit.DeckCardIds,
            snapshot.Inventory.Deck.Select(c => c.Definition.Id).ToList());
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheCommandersStartingRelicIsTheOnlyRelic(string commanderId)
    {
        RunSnapshot snapshot = Start(commanderId);
        CommanderDefinition commander = _content.Catalog.GetCommander(new CommanderDefId(commanderId));

        RelicDefinition relic = Assert.Single(snapshot.Inventory.Relics);
        Assert.Equal(commander.StartingKit.RelicId, relic.Id);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheMapHasTheDefaultNumberOfFloors(string commanderId)
    {
        Assert.Equal(ActMapLayout.TotalFloors, Start(commanderId).Map.TotalFloors);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void ThreeOrFourFirstFloorNodesAreReachable(string commanderId)
    {
        RunSnapshot snapshot = Start(commanderId);

        Assert.InRange(snapshot.Map.Route.ReachableNodeIds.Count, 3, 4);
        Assert.All(
            snapshot.Map.Route.ReachableNodeIds,
            nodeId => Assert.Equal(0, snapshot.Map.GetNode(nodeId).Placement.Floor));
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheNewRunIsSavedAtOnce(string commanderId)
    {
        Start(commanderId);

        Assert.True(_save.Repository.Load().IsLoaded);
        Assert.True(_save.Exists);
    }

    private RunSnapshot Start(string commanderId) => _content.StartRun(_save.Repository, Seed, commanderId).GetSnapshot();
}
