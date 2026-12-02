using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Transitions;

/// <summary>Advancing a run from an act transition onto the next act's map.</summary>
public sealed class ActAdvanceTests
{
    [Fact]
    public void AnActMapOfTheWrongNumberIsRejected()
    {
        RunAggregate run = CampaignRun.StartAfterClaimingTheFirstRelic();

        Assert.Equal(RunOperationError.InvalidNextAct, run.AdvanceToNextAct(TestMaps.Campaign(3)));
        Assert.Equal(RunPhase.ActTransition, run.Phase);
    }

    [Fact]
    public void AdvancingToActTwoStartsItsMapFresh()
    {
        // Advance to Act 2 resets node/visited/pending state and sets ActNumber = 2.
        RunAggregate run = CampaignRun.StartAfterClaimingTheFirstRelic();
        ActMap act2Map = TestMaps.Campaign(2);

        Assert.Equal(RunOperationError.None, run.AdvanceToNextAct(act2Map));
        Assert.Equal(2, run.ActNumber);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
        Assert.Null(run.CurrentNodeId);
        Assert.Empty(run.VisitedNodeIds);
        Assert.Null(run.PendingActTransition);
        Assert.Same(act2Map, run.Map);
    }

    [Fact]
    public void AdvancingToActThreeWithoutClaimingARelicIsAllowed()
    {
        // Advance to Act 3 without claiming a relic is allowed.
        RunAggregate run = CampaignRun.StartInActThree();

        Assert.Equal(3, run.ActNumber);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
    }
}
