using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

public sealed class EliteTrophyRollTests
{
    // Each seed's first draw is the roll: they land within a millionth of an elite's odds (0.24999975 and 0.25000047)
    // and of an apex elite's (0.59999999 and 0.60000026), so no retune of either chance can pass unnoticed.
    private const ulong JustUnderAnEliteRoll = 76793UL;
    private const ulong JustOverAnEliteRoll = 909755UL;
    private const ulong JustUnderAnApexRoll = 1521923UL;
    private const ulong JustOverAnApexRoll = 27005UL;

    [Theory]
    [InlineData(JustUnderAnEliteRoll, true)]
    [InlineData(JustOverAnEliteRoll, false)]
    public void AnOrdinaryEliteDropsATrophyOnOneRollInFour(ulong seed, bool drops) =>
        Assert.Equal(drops, EliteTrophyRoll.Drops(CosmeticDropSource.Elite, new DeterministicRng(seed)));

    [Theory]
    [InlineData(JustUnderAnApexRoll, true)]
    [InlineData(JustOverAnApexRoll, false)]
    public void AnApexEliteDropsATrophyOnThreeRollsInFive(ulong seed, bool drops) =>
        Assert.Equal(drops, EliteTrophyRoll.Drops(CosmeticDropSource.ApexElite, new DeterministicRng(seed)));

    [Fact]
    public void TheTwoOddsAreToldApartByTheirOwnRolls()
    {
        Assert.True(EliteTrophyRoll.Drops(CosmeticDropSource.ApexElite, new DeterministicRng(JustOverAnEliteRoll)));
        Assert.False(EliteTrophyRoll.Drops(CosmeticDropSource.Elite, new DeterministicRng(JustUnderAnApexRoll)));
    }

    [Fact]
    public void ABossIsNotRolledForAndAnUnknownSourceIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EliteTrophyRoll.Drops(CosmeticDropSource.ActBoss, new DeterministicRng(1UL)));
        Assert.Throws<ArgumentOutOfRangeException>(() => EliteTrophyRoll.Drops((CosmeticDropSource)99, new DeterministicRng(1UL)));
    }
}
