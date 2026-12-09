using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>When a run is at a forge camp: entering one opens it, and its actions are refused anywhere else.</summary>
public sealed class ForgeCampPhaseTests
{
    private readonly RunAggregate _run = ForgeCampRun.Start(TestMaps.Linear((MapNodeType.ForgeCamp, null, null)), 55UL);

    [Fact]
    public void EnteringAForgeCampOpensTheForgePhase()
    {
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));

        Assert.Equal(RunPhase.ForgeCamp, _run.Phase);
    }

    [Fact]
    public void ForgeActionsAreRejectedOutsideAForgeCamp()
    {
        Assert.Equal(RunOperationError.WrongPhase, _run.UseForgeRest());
        Assert.Equal(RunOperationError.WrongPhase, _run.UseForgeUpgrade(_run.Deck[0].RunCardId));
        Assert.Equal(RunOperationError.WrongPhase, _run.UseForgeEnchant(_run.Deck[0].RunCardId, VanguardWorld.EnchantmentId));
        Assert.Equal(
            RunOperationError.WrongPhase,
            _run.UseForgeAscend(_run.Deck[0].RunCardId, ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.AstralBullion)));
    }
}
