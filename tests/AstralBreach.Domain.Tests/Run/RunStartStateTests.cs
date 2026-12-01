using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>What a run holds the moment <see cref="RunAggregate.StartNew"/> has started it.</summary>
public sealed class RunStartStateTests
{
    private readonly CommanderDefinition _commander = VanguardWorld.Commander();
    private readonly RunAggregate _run;

    public RunStartStateTests()
    {
        ActMap map = TestMaps.BranchingFloorZero();
        _run = Start(_commander, map, 0x1234UL, VanguardWorld.Content(_commander, map, maxHp: 115));
    }

    [Fact]
    public void ANewRunStartsAtItsCommandersHpWithTheStartingSalvageOnTheMap()
    {
        Assert.Equal(115, _run.MaxHp);
        Assert.Equal(115, _run.CurrentHp);
        Assert.Equal(80, _run.Salvage);
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
        Assert.Equal(BattleModeKind.TacticalClash, _run.Mode);
        Assert.Null(_run.CurrentNodeId);
        Assert.Empty(_run.VisitedNodeIds);
    }

    [Fact]
    public void ANewRunHasWonNoBattleAndTakenNoStep()
    {
        Assert.Equal(0, _run.BattlesWon);
        Assert.Equal(0, _run.ElitesDefeated);
        Assert.Equal(0, _run.StepCounter);
    }

    [Fact]
    public void ANewRunHoldsTheStarterDeckWithADistinctIdForEachCard()
    {
        Assert.Equal(_commander.StartingKit.DeckCardIds.Count, _run.Deck.Count);
        Assert.Equal(_commander.StartingKit.DeckCardIds, _run.Deck.Select(static c => c.CardDefId).ToArray());
        Assert.Equal(_run.Deck.Count, _run.Deck.Select(static c => c.RunCardId).Distinct().Count());
    }

    [Fact]
    public void ANewRunHoldsOnlyTheStartingRelic()
    {
        RelicDefId relic = Assert.Single(_run.Relics);
        Assert.Equal(VanguardWorld.StartingRelicId, relic);
    }
}
