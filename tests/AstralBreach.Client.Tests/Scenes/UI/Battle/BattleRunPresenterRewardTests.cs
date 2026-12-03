using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle;

// The run stands at the reward of a won skirmish that dropped a relic and gear, only one of which the player may take.
public sealed class BattleRunPresenterRewardTests
{
    private static readonly RelicDefId Relic = new("void_reaper");
    private static readonly ItemDefId Gear = new("item_vampiric_fang");
    private static readonly CardDefId Card = new("card_mana_relay");

    private readonly List<string> _reported = [];
    private readonly RunSession _run;
    private readonly BattleRunPresenter _presenter;

    public BattleRunPresenterRewardTests()
    {
        var spoils = new MajorSpoils(Relic, RelicClaimed: false, Gear, ItemClaimed: false, AllowBoth: false);
        _run = TestRuns.AtReward(ShippedContent.Catalog, spoils, [Card]);
        _presenter = new BattleRunPresenter(_run, () => new RunOperationResult(RunOperationError.None), _reported.Add);
    }

    [Fact]
    public void ClaimingTheRelicGivesItToTheRun()
    {
        Assert.DoesNotContain(Relic, RelicsHeld());

        Assert.True(_presenter.ClaimRelic());

        Assert.Contains(Relic, RelicsHeld());
        Assert.True(Reward().MajorSpoils.Relic?.Claimed);
        Assert.Empty(_reported);
    }

    [Fact]
    public void ClaimingTheGearPutsItInTheStash()
    {
        Assert.DoesNotContain(Gear, Inventory().ItemStash);

        Assert.True(_presenter.ClaimItem());

        Assert.Contains(Gear, Inventory().ItemStash);
        Assert.True(Reward().MajorSpoils.Item?.Claimed);
        Assert.Empty(_reported);
    }

    [Fact]
    public void OnceOneSpoilIsTakenTheOtherIsRefusedAndReported()
    {
        _presenter.ClaimRelic();

        Assert.False(_presenter.ClaimItem());

        Assert.DoesNotContain(Gear, Inventory().ItemStash);
        Assert.Equal(
            "The run refused to give the reward's gear (MajorSpoilAlreadyChosen), so the battle screen stays as it was.",
            Assert.Single(_reported));
    }

    [Fact]
    public void ClaimingTheDraftedCardAddsItToTheDeck()
    {
        int copies = CopiesOfTheCardInTheDeck();

        Assert.True(_presenter.ClaimCard(Card));

        Assert.Equal(copies + 1, CopiesOfTheCardInTheDeck());
        Assert.True(Reward().CardClaimed);
        Assert.Empty(_reported);
    }

    [Fact]
    public void FinishingTheRewardTakesTheRunBackToItsStarChart()
    {
        Assert.True(_presenter.FinishReward());

        Assert.Equal(RunPhase.MapNavigation, _run.GetSnapshot().Phase);
        Assert.Null(_run.GetSnapshot().PhaseState.PendingReward);
        Assert.Empty(_reported);
    }

    private RunInventorySnapshot Inventory() => _run.GetSnapshot().Inventory;

    private IEnumerable<RelicDefId> RelicsHeld() => Inventory().Relics.Select(relic => relic.Id);

    private int CopiesOfTheCardInTheDeck() => Inventory().Deck.Count(card => card.Definition.Id == Card);

    private BattleRewardSnapshot Reward() =>
        _run.GetSnapshot().PhaseState.PendingReward ?? throw new InvalidOperationException("The run has no reward pending.");
}
