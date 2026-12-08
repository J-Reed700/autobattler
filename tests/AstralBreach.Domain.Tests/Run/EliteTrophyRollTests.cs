using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

public sealed class EliteTrophyRollTests
{
    // The seeds' first draws, which is the roll an ordinary elite makes: 0.79999999 and 0.80000017. They pin the odds
    // to within a millionth, so no retune of the chance can pass unnoticed.
    private const ulong RollsJustUnderTheOdds = 760961UL;
    private const ulong RollsJustOverTheOdds = 1437557UL;

    [Theory]
    [InlineData(RollsJustUnderTheOdds, true)]
    [InlineData(RollsJustOverTheOdds, false)]
    public void AnOrdinaryEliteDropsATrophyOnFourRollsInFive(ulong seed, bool drops) =>
        Assert.Equal(drops, EliteTrophyRoll.Drops(CosmeticDropSource.Elite, new DeterministicRng(seed)));

    [Theory]
    [InlineData(RollsJustUnderTheOdds)]
    [InlineData(RollsJustOverTheOdds)]
    public void AnApexEliteAlwaysDropsATrophyAndDrawsNothing(ulong seed)
    {
        var rng = new DeterministicRng(seed);

        Assert.True(EliteTrophyRoll.Drops(CosmeticDropSource.ApexElite, rng));

        Assert.Equal(new DeterministicRng(seed).State, rng.State);
    }

    [Fact]
    public void ABossIsNotRolledForAndAnUnknownSourceIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EliteTrophyRoll.Drops(CosmeticDropSource.ActBoss, new DeterministicRng(1UL)));
        Assert.Throws<ArgumentOutOfRangeException>(() => EliteTrophyRoll.Drops((CosmeticDropSource)99, new DeterministicRng(1UL)));
    }
}
