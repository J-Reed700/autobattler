using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>Upgrading a card at a forge camp, once, on two forge camps in a row.</summary>
public sealed class ForgeCampUpgradeTests
{
    private readonly RunAggregate _run = ForgeCampRun.Start(
        TestMaps.Linear((MapNodeType.ForgeCamp, null, null), (MapNodeType.ForgeCamp, null, null)), 99UL);

    [Fact]
    public void AnUpgradeRaisesTheCardsLevelAndLeavesTheForge()
    {
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));

        Assert.Equal(RunOperationError.None, _run.UseForgeUpgrade(_run.Deck[0].RunCardId));
        Assert.Equal(1, _run.Deck[0].UpgradeLevel);
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
    }

    [Fact]
    public void AnUpgradedCardCannotBeUpgradedAgain()
    {
        RunCardId unitRunCardId = _run.Deck[0].RunCardId;
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, _run.UseForgeUpgrade(unitRunCardId));
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(2)));

        Assert.Equal(RunOperationError.CardAlreadyUpgraded, _run.UseForgeUpgrade(unitRunCardId));
        Assert.Equal(RunPhase.ForgeCamp, _run.Phase);
    }
}
