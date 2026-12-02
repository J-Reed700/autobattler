using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// The act transition that follows Act 1's boss, and the run's move on to Act 2, saved and resumed. Each test resumes
/// its own copy of the save the <see cref="ActTransitionSaveFixture"/> made when the transition opened.
/// </summary>
public sealed class ActTransitionResumeTests : IClassFixture<ActTransitionSaveFixture>, IDisposable
{
    private readonly ActTransitionSaveFixture _atTransition;
    private readonly RealContentFixture _content;
    private readonly RunSaveFile _save = new();
    private readonly RunSession _resumed;

    public ActTransitionResumeTests(ActTransitionSaveFixture atTransition)
    {
        try
        {
            _atTransition = atTransition;
            _content = atTransition.Content;
            atTransition.CopySaveTo(_save.FilePath);
            _resumed = _content.Resume(_save.Reopen());
        }
        catch
        {
            _save.Dispose();
            throw;
        }
    }

    public void Dispose() => _save.Dispose();

    private ActTransitionSnapshot Pending
    {
        get
        {
            ActTransitionSnapshot? pending = _atTransition.Snapshot.PhaseState.PendingActTransition;
            Assert.NotNull(pending);
            return pending;
        }
    }

    [Fact]
    public void TheTransitionOpensOnceActOnesBossIsBeaten()
    {
        Assert.Equal(RunPhase.ActTransition, _atTransition.Snapshot.Phase);
        Assert.Equal(1, _atTransition.Snapshot.Progress.ActNumber);
        Assert.Equal(RunActs.Total, _atTransition.Snapshot.Progress.TotalActs);
    }

    [Fact]
    public void TheTransitionLeadsFromActOneToActTwo()
    {
        Assert.Equal(1, Pending.CompletedActNumber);
        Assert.Equal(2, Pending.NextActNumber);
    }

    [Fact]
    public void TheTransitionAwardsTenMaxHp()
    {
        Assert.Equal(10, Pending.Awards.MaxHpBonus);
    }

    [Fact]
    public void TheTransitionOffersRelicsAndNoneIsClaimedYet()
    {
        Assert.NotEmpty(Pending.RelicChoices);
        Assert.Null(Pending.ClaimedRelicId);
    }

    [Fact]
    public void TheTransitionIsSaved()
    {
        Assert.True(_save.Repository.Load().IsLoaded);
    }

    [Fact]
    public void TheTransitionResumesAsItWasSaved()
    {
        RunSnapshotAssertions.AssertEquivalent(_atTransition.Snapshot, _resumed.GetSnapshot());
    }

    [Fact]
    public void ClaimingARelicRecordsTheClaim()
    {
        RelicDefId offered = ClaimFirstOfferedRelic();

        Assert.Equal(offered, _resumed.GetSnapshot().PhaseState.PendingActTransition!.ClaimedRelicId);
    }

    [Fact]
    public void ClaimingARelicAddsItToTheRun()
    {
        RelicDefId offered = ClaimFirstOfferedRelic();

        Assert.Contains(_resumed.GetSnapshot().Inventory.Relics, r => r.Id == offered);
    }

    [Fact]
    public void ProceedingStartsActTwo()
    {
        RunSnapshot actTwo = ProceedToActTwo();

        Assert.Equal(2, actTwo.Progress.ActNumber);
        Assert.Equal(2, actTwo.Map.ActNumber);
        Assert.Equal(RunPhase.MapNavigation, actTwo.Phase);
    }

    [Fact]
    public void ActTwoStartsOnAFreshMap()
    {
        RunSnapshot actTwo = ProceedToActTwo();

        Assert.Null(actTwo.Map.Route.CurrentNodeId);
        Assert.Empty(actTwo.Map.Route.VisitedNodeIds);
        Assert.NotEmpty(actTwo.Map.Route.ReachableNodeIds);
    }

    [Fact]
    public void ProceedingClearsTheTransition()
    {
        RunSnapshot actTwo = ProceedToActTwo();

        Assert.Null(actTwo.PhaseState.PendingActTransition);
    }

    [Fact]
    public void ActTwoResumesAsItWasSaved()
    {
        RunSnapshot actTwo = ProceedToActTwo();

        RunSession reloaded = _content.Resume(_save.Reopen());

        RunSnapshotAssertions.AssertEquivalent(actTwo, reloaded.GetSnapshot());
    }

    private RelicDefId ClaimFirstOfferedRelic()
    {
        RelicDefId offered = Pending.RelicChoices[0];
        Assert.Equal(RunOperationError.None, _resumed.ClaimActTransitionRelic(offered).Error);
        return offered;
    }

    private RunSnapshot ProceedToActTwo()
    {
        ClaimFirstOfferedRelic();
        Assert.Equal(RunOperationError.None, _resumed.ProceedToNextAct().Error);
        return _resumed.GetSnapshot();
    }
}
