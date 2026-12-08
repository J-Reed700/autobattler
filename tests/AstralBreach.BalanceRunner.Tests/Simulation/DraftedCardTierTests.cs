using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

/// <summary>The runner drafts a card at the starting tier the run's own reward odds roll: none in the first act, a chance of one after.</summary>
public sealed class DraftedCardTierTests
{
    private const int Rolls = 400;

    private static readonly DraftRunSimulator Simulator = new(
        ShippedContent.Catalog,
        DraftWorld.Create(ShippedContent.Catalog),
        new DraftedCardLevels(ShippedContent.Catalog),
        new StarterKit(ShippedContent.Catalog));

    [Fact]
    public void ACardDraftedInTheFirstActIsNeverPromoted() =>
        Assert.DoesNotContain(TiersDrafted(CardOf(CardType.Unit), ActOneFight()), PromotionTiers.IsPromoted);

    [Fact]
    public void AUnitCardDraftedInALaterActIsSometimesPromotedAndSometimesNot()
    {
        int[] tiers = TiersDrafted(CardOf(CardType.Unit), LaterActFight());

        Assert.Contains(tiers, PromotionTiers.IsPromoted);
        Assert.Contains(tiers, tier => !PromotionTiers.IsPromoted(tier));
    }

    [Fact]
    public void ACardThatCannotAscendIsNeverPromoted() =>
        Assert.DoesNotContain(TiersDrafted(CardOf(CardType.Order), LaterActFight()), PromotionTiers.IsPromoted);

    [Fact]
    public void EveryFightDraftsAtTheTierTheRunsRewardRollGivesForItsAct()
    {
        for (int fight = 0; fight < DraftCampaign.Fights.Length; fight++)
        {
            CardDefinition card = ShippedContent.Catalog.GetCard(CardOf(CardType.Unit));
            int[] drafted = TiersDrafted(card.Id, fight);
            int[] expected =
            [
                .. Enumerable.Range(1, Rolls).Select(seed => CardStartingTierOdds.RollForReward(card, DraftCampaign.Fights[fight].Act, new DeterministicRng((ulong)seed)))
            ];

            Assert.Equal(expected, drafted);
        }
    }

    private static int ActOneFight() => 0;

    private static int LaterActFight() => DraftCampaign.Fights.Select(static (fight, index) => (fight, index)).First(pair => pair.fight.Act > 1).index;

    private static CardDefId CardOf(CardType type) => ShippedContent.Catalog.Cards.Values.First(card => card.Play.CardType == type && !card.IsStarter).Id;

    private static int[] TiersDrafted(CardDefId card, int fightIndex)
    {
        var drafted = new List<int>();
        for (ulong seed = 1; seed <= Rolls; seed++)
        {
            var run = new DraftRun([], [], maxHp: 1);
            Simulator.DraftCard(run, card, fightIndex, new DeterministicRng(seed));
            drafted.Add(run.Deck.Single().StartingTier);
        }

        return [.. drafted];
    }
}
