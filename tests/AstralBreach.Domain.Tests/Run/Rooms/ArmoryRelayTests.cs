using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>The armory relay of an act-two map, entered after its treasure vault's salvage cache is claimed.</summary>
public sealed class ArmoryRelayTests
{
    private readonly RunAggregate _run = VaultAndArmoryRun.Start();

    public ArmoryRelayTests()
    {
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, _run.ClaimVaultSalvageCache());
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(2)));
    }

    [Fact]
    public void EnteringAnArmoryOpensItWithGearAndRequisitionCardsOffered()
    {
        Assert.Equal(RunPhase.ArmoryRelay, _run.Phase);
        Assert.NotNull(_run.ActiveArmory);
        Assert.NotEmpty(_run.ActiveArmory!.GearChoices);
        Assert.NotEmpty(_run.ActiveArmory.RequisitionCards);
    }

    [Fact]
    public void AnActTwoArmoryRequisitionsCardsUpgradedOneLevel()
    {
        Assert.Equal(1, _run.ActiveArmory!.RequisitionUpgradeLevel); // Act 2 Armory offers +1 cards
    }

    [Fact]
    public void ARequisitionedCardJoinsTheDeckUnpromoted()
    {
        CardDefId requisitioned = _run.ActiveArmory!.RequisitionCards[0];

        Assert.Equal(RunOperationError.None, _run.ClaimArmoryCard(requisitioned));

        RunCardEntry joined = _run.Deck[^1];
        Assert.Equal(requisitioned, joined.CardDefId);
        Assert.False(PromotionTiers.IsPromoted(joined.StartingTier));
    }

    [Fact]
    public void ReplicatingADeckCardAddsACopyAndLeavesTheArmory()
    {
        int deckBefore = _run.Deck.Count;
        RunCardEntry cardToCopy = _run.Deck[0];

        Assert.Equal(RunOperationError.None, _run.ReplicateDeckCardAtArmory(cardToCopy.RunCardId));
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
        Assert.Equal(deckBefore + 1, _run.Deck.Count);
        Assert.Equal(cardToCopy.CardDefId, _run.Deck[^1].CardDefId);
    }
}
