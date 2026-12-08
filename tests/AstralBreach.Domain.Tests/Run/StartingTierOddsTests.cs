using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// The chance a drafted or sold card arrives promoted, seen through the offers a run makes: none in Act 1, only Unit
/// cards ever, more often each later act, and a promoted shop card costs more than any base-tier card of its rarity.
/// </summary>
public sealed class StartingTierOddsTests
{
    private const int Seeds = 400;

    private static readonly ImmutableArray<int> LaterActs = [2, 3, 4];

    private readonly CommanderDefinition _commander = VanguardWorld.Commander();
    private readonly IReadOnlyDictionary<CardDefId, CardDefinition> _cards;

    public StartingTierOddsTests() =>
        _cards = VanguardWorld.Content(_commander, TestMaps.Linear((MapNodeType.VoidMarket, null, null))).Cards;

    [Fact]
    public void ActOneNeverOffersAPromotedCard()
    {
        Assert.DoesNotContain(ShopOffers(actNumber: 1), static o => PromotionTiers.IsPromoted(o.StartingTier));
        Assert.DoesNotContain(RewardChoices(actNumber: 1), static c => PromotionTiers.IsPromoted(c.Tier));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void OnlyUnitCardsAreEverOfferedPromoted(int actNumber)
    {
        List<ShopCardOffer> promotedShop = [.. ShopOffers(actNumber).Where(static o => PromotionTiers.IsPromoted(o.StartingTier))];
        List<(CardDefId Card, int Tier)> promotedRewards = [.. RewardChoices(actNumber).Where(static c => PromotionTiers.IsPromoted(c.Tier))];

        Assert.NotEmpty(promotedShop);
        Assert.NotEmpty(promotedRewards);
        Assert.All(promotedShop, offer => Assert.Equal(CardType.Unit, _cards[offer.CardDefId].Play.CardType));
        Assert.All(promotedRewards, choice => Assert.Equal(CardType.Unit, _cards[choice.Card].Play.CardType));
    }

    [Fact]
    public void ThePromotedShareRisesWithEachLaterActAndStaysAMinority()
    {
        double[] shop = [.. LaterActs.Select(act => ShareOfUnitsPromoted(ShopOffers(act).Select(static o => (o.CardDefId, o.StartingTier))))];
        double[] rewards = [.. LaterActs.Select(act => ShareOfUnitsPromoted(RewardChoices(act)))];

        Assert.True(shop[0] > 0 && shop[0] < shop[1] && shop[1] < shop[2] && shop[2] < 0.5, string.Join(", ", shop));
        Assert.True(rewards[0] > 0 && rewards[0] < rewards[1] && rewards[1] < rewards[2] && rewards[2] < 0.7, string.Join(", ", rewards));
    }

    [Fact]
    public void ARewardDropsPromotedMoreOftenThanTheShopSellsThem()
    {
        foreach (int act in LaterActs)
        {
            Assert.True(
                ShareOfUnitsPromoted(RewardChoices(act)) > ShareOfUnitsPromoted(ShopOffers(act).Select(static o => (o.CardDefId, o.StartingTier))),
                $"Act {act}");
        }
    }

    /// <summary>
    /// What the run offers is promoted at the odds its source owns: the reward's offers at the reward odds and the shop's
    /// at the shop odds, which sit far enough apart in the last act to tell apart through the seeds sampled.
    /// </summary>
    [Fact]
    public void TheOffersArePromotedAtTheOddsOfTheirOwnSource()
    {
        const int act = RunActs.Total;
        double shop = ShareOfUnitsPromoted(ShopOffers(act).Select(static o => (o.CardDefId, o.StartingTier)));
        double reward = ShareOfUnitsPromoted(RewardChoices(act));
        double shopRolls = CardStartingTierRollTests.ShopCardsPromoted(act) / (double)CardStartingTierRollTests.Rolls;
        double rewardRolls = CardStartingTierRollTests.RewardsPromoted(act) / (double)CardStartingTierRollTests.Rolls;

        Assert.True(Math.Abs(shop - shopRolls) < Math.Abs(shop - rewardRolls), $"shop {shop}");
        Assert.True(Math.Abs(reward - rewardRolls) < Math.Abs(reward - shopRolls), $"reward {reward}");
    }

    /// <summary>A promoted card is marked up, and an unpromoted one is not, whatever its rarity.</summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void APromotedShopCardCostsMoreThanEveryBaseTierCardOfItsRarity(int actNumber)
    {
        List<ShopCardOffer> plain = [.. ShopOffers(actNumber).Where(static o => o.UpgradeLevel == 0)];
        int compared = 0;

        foreach (IGrouping<CardRarity, ShopCardOffer> rarity in plain.GroupBy(o => _cards[o.CardDefId].Rarity))
        {
            int[] promoted = [.. rarity.Where(static o => PromotionTiers.IsPromoted(o.StartingTier)).Select(static o => o.Price)];
            int[] baseTier = [.. rarity.Where(static o => !PromotionTiers.IsPromoted(o.StartingTier)).Select(static o => o.Price)];
            if (promoted.Length == 0 || baseTier.Length == 0)
            {
                continue;
            }

            compared++;
            Assert.True(promoted.Min() > baseTier.Max(), $"{rarity.Key}: promoted from {promoted.Min()}, base tier up to {baseTier.Max()}");
        }

        Assert.True(compared > 0);
    }

    private double ShareOfUnitsPromoted(IEnumerable<(CardDefId Card, int Tier)> offers)
    {
        (CardDefId Card, int Tier)[] units = [.. offers.Where(o => _cards[o.Card].Play.CardType == CardType.Unit)];
        return units.Count(static o => PromotionTiers.IsPromoted(o.Tier)) / (double)units.Length;
    }

    private IEnumerable<ShopCardOffer> ShopOffers(int actNumber)
    {
        ActMap map = TestMaps.Linear(actNumber, (MapNodeType.VoidMarket, null, null));
        TestContent content = VanguardWorld.Content(_commander, map);
        for (ulong seed = 1; seed <= Seeds; seed++)
        {
            RunAggregate run = Start(_commander, map, seed, content);
            Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
            foreach (ShopCardOffer offer in run.ActiveShop!.Cards)
            {
                yield return offer;
            }
        }
    }

    private IEnumerable<(CardDefId Card, int Tier)> RewardChoices(int actNumber)
    {
        ActMap map = TestMaps.Linear(
            actNumber,
            (MapNodeType.Skirmish, new EncounterDefId("e1"), null),
            (MapNodeType.Boss, new EncounterDefId("e2"), null));
        TestContent content = VanguardWorld.Content(_commander, map);
        for (ulong seed = 1; seed <= Seeds; seed++)
        {
            RunAggregate run = Start(_commander, map, seed, content);
            Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
            Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 90, NoCosmetics));
            CardDraft draft = run.PendingReward!.CardDraft;
            for (int i = 0; i < draft.Choices.Count; i++)
            {
                yield return (draft.Choices[i], draft.StartingTier(i));
            }
        }
    }
}
