using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Tests.Run.Picking;

/// <summary>The weight of each trophy rarity for each drop source and lean: these figures are the drop economy's rule.</summary>
public sealed class CosmeticDropWeightsTests
{
    [Theory]
    [InlineData(CosmeticDropSource.ActBoss, true, CosmeticRarity.Mythic, 8)]
    [InlineData(CosmeticDropSource.ActBoss, true, CosmeticRarity.Rare, 4)]
    [InlineData(CosmeticDropSource.ActBoss, true, CosmeticRarity.Uncommon, 1)]
    [InlineData(CosmeticDropSource.ActBoss, false, CosmeticRarity.Mythic, 4)]
    [InlineData(CosmeticDropSource.ActBoss, false, CosmeticRarity.Rare, 5)]
    [InlineData(CosmeticDropSource.ActBoss, false, CosmeticRarity.Uncommon, 2)]
    [InlineData(CosmeticDropSource.Elite, true, CosmeticRarity.Mythic, 5)]
    [InlineData(CosmeticDropSource.Elite, true, CosmeticRarity.Rare, 4)]
    [InlineData(CosmeticDropSource.Elite, true, CosmeticRarity.Uncommon, 1)]
    [InlineData(CosmeticDropSource.Elite, false, CosmeticRarity.Mythic, 2)]
    [InlineData(CosmeticDropSource.Elite, false, CosmeticRarity.Rare, 4)]
    [InlineData(CosmeticDropSource.Elite, false, CosmeticRarity.Uncommon, 5)]
    [InlineData(CosmeticDropSource.ApexElite, true, CosmeticRarity.Mythic, 5)]
    [InlineData(CosmeticDropSource.ApexElite, true, CosmeticRarity.Rare, 4)]
    [InlineData(CosmeticDropSource.ApexElite, true, CosmeticRarity.Uncommon, 1)]
    [InlineData(CosmeticDropSource.ApexElite, false, CosmeticRarity.Mythic, 2)]
    [InlineData(CosmeticDropSource.ApexElite, false, CosmeticRarity.Rare, 4)]
    [InlineData(CosmeticDropSource.ApexElite, false, CosmeticRarity.Uncommon, 5)]
    public void EachRarityWeighsWhatItsSourceAndLeanSay(CosmeticDropSource source, bool leansMythic, CosmeticRarity rarity, int weight) =>
        Assert.Equal(weight, CosmeticDropWeights.For(rarity, source, leansMythic ? CosmeticDropLean.Mythic : CosmeticDropLean.Ordinary));

    [Fact]
    public void UnknownSourcesLeansAndRaritiesAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticDropWeights.For(CosmeticRarity.Rare, (CosmeticDropSource)99, CosmeticDropLean.Ordinary));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticDropWeights.For(CosmeticRarity.Rare, CosmeticDropSource.Elite, (CosmeticDropLean)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticDropWeights.For((CosmeticRarity)99, CosmeticDropSource.Elite, CosmeticDropLean.Ordinary));
    }
}
