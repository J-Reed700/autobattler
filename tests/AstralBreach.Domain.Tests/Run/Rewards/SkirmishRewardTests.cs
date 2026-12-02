using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Rewards;

/// <summary>The reward a won skirmish opens: its salvage, its card choices, and claiming one card before returning to the map.</summary>
public sealed class SkirmishRewardTests
{
    private readonly RunAggregate _run;

    public SkirmishRewardTests()
    {
        ActMap map = TestMaps.SkirmishEliteBoss();
        _run = Start(VanguardWorld.Commander(), map, 777UL, VanguardWorld.Content(VanguardWorld.Commander(), map));
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, _run.CompleteBattle(BattleOutcome.Victory, 85, NoCosmetics));
    }

    [Fact]
    public void AWonSkirmishOpensTheRewardAndPaysItsSalvage()
    {
        Assert.Equal(RunPhase.BattleReward, _run.Phase);
        Assert.Equal(85, _run.CurrentHp);
        Assert.Equal(80 + BattleSalvage.SkirmishReward, _run.Salvage);
        Assert.Equal(1, _run.BattlesWon);
        Assert.Equal(0, _run.ElitesDefeated);
    }

    [Fact]
    public void AWonSkirmishOffersThreeCardsAndNoRelic()
    {
        Assert.NotNull(_run.PendingReward);
        Assert.Equal(3, _run.PendingReward.CardDraft.Choices.Count);
        Assert.Null(_run.PendingReward.MajorSpoils.Relic);
    }

    [Fact]
    public void ACardTheRewardDidNotOfferCannotBeClaimed()
    {
        Assert.Equal(RunOperationError.CardNotOffered, _run.ClaimRewardCard(new CardDefId("nonexistent")));
    }

    [Fact]
    public void ARelicCannotBeClaimedWhenNoneWasOffered()
    {
        Assert.Equal(RunOperationError.RelicRewardUnavailable, _run.ClaimRewardRelic());
    }

    [Fact]
    public void AnOfferedCardIsClaimedIntoTheDeck()
    {
        CardDefId chosenCard = _run.PendingReward!.CardDraft.Choices[0];
        int deckCountBefore = _run.Deck.Count;

        Assert.Equal(RunOperationError.None, _run.ClaimRewardCard(chosenCard));
        Assert.Equal(deckCountBefore + 1, _run.Deck.Count);
        Assert.Equal(chosenCard, _run.Deck[^1].CardDefId);
        Assert.True(_run.PendingReward.CardDraft.Claimed);
    }

    [Fact]
    public void OnlyOneCardCanBeClaimedFromAReward()
    {
        CardDefId chosenCard = _run.PendingReward!.CardDraft.Choices[0];
        Assert.Equal(RunOperationError.None, _run.ClaimRewardCard(chosenCard));
        int deckCountAfterClaim = _run.Deck.Count;

        Assert.Equal(RunOperationError.CardAlreadyClaimed, _run.ClaimRewardCard(chosenCard));
        Assert.Equal(deckCountAfterClaim, _run.Deck.Count);
    }

    [Fact]
    public void FinishingTheRewardReturnsToTheMap()
    {
        Assert.Equal(RunOperationError.None, _run.ClaimRewardCard(_run.PendingReward!.CardDraft.Choices[0]));

        Assert.Equal(RunOperationError.None, _run.FinishRewardAndReturnToMap());
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
        Assert.Null(_run.PendingReward);
    }

    [Fact]
    public void AFinishedRewardCannotBeFinishedAgain()
    {
        Assert.Equal(RunOperationError.None, _run.ClaimRewardCard(_run.PendingReward!.CardDraft.Choices[0]));
        Assert.Equal(RunOperationError.None, _run.FinishRewardAndReturnToMap());

        Assert.Equal(RunOperationError.WrongPhase, _run.FinishRewardAndReturnToMap());
    }
}
