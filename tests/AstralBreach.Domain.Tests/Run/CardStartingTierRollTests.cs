using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// The starting tier a card rolls: only a card that can ascend, with a chance to, ever consults the rng, and a reward
/// rolls at its own odds, the shop at its own. The odds are read from how often the rolls promote.
/// </summary>
public sealed class CardStartingTierRollTests
{
    private const ulong Seed = 7;
    internal const int Rolls = 2000;
    private const int FirstActWithOdds = RunActs.First + 1;

    private static readonly CardDefinition UnitCard = CardOf(CardType.Unit);
    private static readonly CardDefinition OrderCard = CardOf(CardType.Order);

    [Theory]
    [InlineData(FirstActWithOdds)]
    [InlineData(RunActs.Total)]
    public void ACardThatCannotAscendRollsBaseAndDrawsNothing(int actNumber)
    {
        var reward = new DeterministicRng(Seed);
        var shop = new DeterministicRng(Seed);

        Assert.Equal(PromotionTiers.Base, CardStartingTierOdds.RollForReward(OrderCard, actNumber, reward));
        Assert.Equal(PromotionTiers.Base, CardStartingTierOdds.RollForShop(OrderCard, actNumber, shop));
        Assert.Equal(new DeterministicRng(Seed).State, reward.State);
        Assert.Equal(new DeterministicRng(Seed).State, shop.State);
    }

    [Fact]
    public void TheFirstActRollsBaseAndDrawsNothing()
    {
        var reward = new DeterministicRng(Seed);
        var shop = new DeterministicRng(Seed);

        Assert.Equal(PromotionTiers.Base, CardStartingTierOdds.RollForReward(UnitCard, RunActs.First, reward));
        Assert.Equal(PromotionTiers.Base, CardStartingTierOdds.RollForShop(UnitCard, RunActs.First, shop));
        Assert.Equal(new DeterministicRng(Seed).State, reward.State);
        Assert.Equal(new DeterministicRng(Seed).State, shop.State);
    }

    [Fact]
    public void ACardThatCanAscendInAnActWithOddsDrawsFromTheRng()
    {
        var rng = new DeterministicRng(Seed);

        CardStartingTierOdds.RollForReward(UnitCard, RunActs.Total, rng);

        Assert.NotEqual(new DeterministicRng(Seed).State, rng.State);
    }

    [Fact]
    public void ARewardIsPromotedAtLeastAsOftenAsAShopCardInEveryActAndMoreOftenInEveryLaterAct()
    {
        Assert.Equal(0, RewardsPromoted(RunActs.First));
        Assert.Equal(0, ShopCardsPromoted(RunActs.First));
        for (int act = FirstActWithOdds; act <= RunActs.Total; act++)
        {
            Assert.True(RewardsPromoted(act) > ShopCardsPromoted(act), $"Act {act}: reward {RewardsPromoted(act)}, shop {ShopCardsPromoted(act)}");
            Assert.True(ShopCardsPromoted(act) > 0, $"Act {act}");
        }
    }

    [Fact]
    public void EachLaterActPromotesMoreOftenThanTheLast()
    {
        for (int act = FirstActWithOdds; act <= RunActs.Total; act++)
        {
            Assert.True(RewardsPromoted(act) > RewardsPromoted(act - 1), $"Act {act} rewards");
            Assert.True(ShopCardsPromoted(act) > ShopCardsPromoted(act - 1), $"Act {act} shop");
        }
    }

    [Fact]
    public void OnlyActsFourAndFiveRollApexAndActFiveRollsItMoreOften()
    {
        for (int act = RunActs.First; act <= RunActs.StandardFinal; act++)
        {
            Assert.Equal(0, RewardsApex(act));
            Assert.Equal(0, ShopCardsApex(act));
        }

        int act4RewardApex = RewardsApex(RunActs.MythicFinal);
        int act5RewardApex = RewardsApex(RunActs.Total);
        int act4ShopApex = ShopCardsApex(RunActs.MythicFinal);
        int act5ShopApex = ShopCardsApex(RunActs.Total);

        Assert.True(act4RewardApex > 0 && act5RewardApex > act4RewardApex, $"reward apex: {act4RewardApex} vs {act5RewardApex}");
        Assert.True(act4ShopApex > 0 && act5ShopApex > act4ShopApex, $"shop apex: {act4ShopApex} vs {act5ShopApex}");
        Assert.True(act4RewardApex > act4ShopApex && act5RewardApex > act5ShopApex);
    }

    /// <summary>How many of the rolls of a reward's Unit card promote it in <paramref name="act"/>.</summary>
    internal static int RewardsPromoted(int act) =>
        Count(seed => CardStartingTierOdds.RollForReward(UnitCard, act, new DeterministicRng(seed)));

    /// <summary>How many of the rolls of a shop's Unit card promote it in <paramref name="act"/>.</summary>
    internal static int ShopCardsPromoted(int act) =>
        Count(seed => CardStartingTierOdds.RollForShop(UnitCard, act, new DeterministicRng(seed)));

    private static int RewardsApex(int act) =>
        CountApex(seed => CardStartingTierOdds.RollForReward(UnitCard, act, new DeterministicRng(seed)));

    private static int ShopCardsApex(int act) =>
        CountApex(seed => CardStartingTierOdds.RollForShop(UnitCard, act, new DeterministicRng(seed)));

    private static int Count(Func<ulong, int> roll) =>
        Enumerable.Range(1, Rolls).Count(seed => PromotionTiers.IsPromoted(roll((ulong)seed)));

    private static int CountApex(Func<ulong, int> roll) =>
        Enumerable.Range(1, Rolls).Count(seed => PromotionTiers.IsApexTier(roll((ulong)seed)));

    private static CardDefinition CardOf(CardType type) =>
        new(new CardDefId($"card_net_{type}"), "Net Card", string.Empty, FactionTags.Neutral, new CardCost(1), new CardPlay(type, CardTargetRule.None));
}
