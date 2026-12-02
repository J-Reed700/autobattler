using AstralBreach.Application.Services;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>A run saved while a battle is under way, picked up from its save file: the run and the battle come back as they were.</summary>
public sealed class RunResumeTests : IClassFixture<RealContentFixture>, IDisposable
{
    private readonly RunSaveFile _save = new();
    private readonly RunSession _original;
    private readonly RunSession _resumed;

    public RunResumeTests(RealContentFixture content)
    {
        try
        {
            _original = content.StartRun(_save.Repository, seed: 987654321UL);
            MapNodeId firstFloorNode = _original.GetSnapshot().Map.Route.ReachableNodeIds[0];
            Assert.Equal(RunOperationError.None, _original.SelectMapNode(firstFloorNode).Error);
            Assert.NotNull(_original.ActiveBattle);

            _resumed = content.Resume(_save.Reopen());
            Assert.NotNull(_resumed.ActiveBattle);
        }
        catch
        {
            _save.Dispose();
            throw;
        }
    }

    public void Dispose() => _save.Dispose();

    [Fact]
    public void TheResumedRunIsTheSavedRun()
    {
        RunSnapshotAssertions.AssertEquivalent(_original.GetSnapshot(), _resumed.GetSnapshot());
    }

    [Fact]
    public void TheResumedBattleHasTheSavedBattlesStateHash()
    {
        Assert.Equal(_original.ActiveBattle!.ComputeStateHash(), _resumed.ActiveBattle!.ComputeStateHash());
    }

    [Fact]
    public void TheResumedBattleDealsTheSameHand()
    {
        Assert.Equal(
            _original.ActiveBattle!.GetSnapshot().Deck.Hand.Select(c => c.DefId).ToList(),
            _resumed.ActiveBattle!.GetSnapshot().Deck.Hand.Select(c => c.DefId).ToList());
    }

    [Fact]
    public void TheResumedBattleKeepsTheHandsCardInstances()
    {
        Assert.Equal(
            _original.ActiveBattle!.GetSnapshot().Deck.Hand.Select(c => c.InstanceId).ToList(),
            _resumed.ActiveBattle!.GetSnapshot().Deck.Hand.Select(c => c.InstanceId).ToList());
    }
}
