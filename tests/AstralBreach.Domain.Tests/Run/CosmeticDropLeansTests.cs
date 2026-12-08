using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Tests.Run;

public sealed class CosmeticDropLeansTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void AnApexEliteLeansMythicInEveryAct(int actNumber) =>
        Assert.Equal(CosmeticDropLean.Mythic, CosmeticDropLeans.For(CosmeticDropSource.ApexElite, actNumber));

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void AnOrdinaryEliteLeansMythicWhenDropsLeanRarer(int actNumber) =>
        Assert.Equal(
            RarerDrops.LeanIn(actNumber) ? CosmeticDropLean.Mythic : CosmeticDropLean.Ordinary,
            CosmeticDropLeans.For(CosmeticDropSource.Elite, actNumber));

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void ABossLeansMythicInTheActsARunCanBeWonIn(int actNumber) =>
        Assert.Equal(
            RunActs.CanWinIn(actNumber) ? CosmeticDropLean.Mythic : CosmeticDropLean.Ordinary,
            CosmeticDropLeans.For(CosmeticDropSource.ActBoss, actNumber));
}
