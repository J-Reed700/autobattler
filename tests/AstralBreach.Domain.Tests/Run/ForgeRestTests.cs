using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

public sealed class ForgeRestTests
{
    [Theory]
    [InlineData(100, 30)]
    [InlineData(70, 21)]
    [InlineData(72, 22)]
    [InlineData(40, 15)]
    public void ARestRepairsThirtyPercentOfMaxHpAndAtLeastFifteen(int maxHp, int heal)
    {
        Assert.Equal(heal, ForgeRest.Heal(maxHp));
    }

    [Theory]
    [InlineData(50, 100, 80)]
    [InlineData(90, 100, 100)]
    [InlineData(100, 100, 100)]
    public void ARestNeverRepairsPastMaxHp(int currentHp, int maxHp, int hpAfter)
    {
        Assert.Equal(hpAfter, ForgeRest.HpAfter(currentHp, maxHp));
    }
}
