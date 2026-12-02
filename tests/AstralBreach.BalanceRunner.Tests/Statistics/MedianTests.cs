using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Tests.Statistics;

public sealed class MedianTests
{
    [Fact]
    public void AnOddCountGivesTheMiddleValueWhateverTheOrder()
    {
        Assert.Equal(5.0, Median.Of([9.0, 1.0, 5.0]));
    }

    [Fact]
    public void AnEvenCountGivesTheMeanOfTheTwoMiddleValues()
    {
        Assert.Equal(2.5, Median.Of([4.0, 1.0, 3.0, 2.0]));
    }

    [Fact]
    public void ASingleValueIsItsOwnMedian()
    {
        Assert.Equal(7.25, Median.Of([7.25]));
    }

    [Fact]
    public void AnEmptySetHasNoMedian()
    {
        Assert.Throws<InvalidOperationException>(() => Median.Of([]));
    }

    [Fact]
    public void ANullSetIsRejected()
    {
        Assert.Throws<ArgumentNullException>(() => Median.Of(null!));
    }
}
