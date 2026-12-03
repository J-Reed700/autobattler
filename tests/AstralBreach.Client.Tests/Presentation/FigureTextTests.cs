using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class FigureTextTests
{
    [Theory]
    [InlineData(1.2, "20")]
    [InlineData(1.45, "45")]
    [InlineData(1.0, "0")]
    public void AMultiplierAboveOneReadsAsThePercentItAdds(double multiplier, string expected) =>
        Assert.Equal(expected, FigureText.PercentOver(multiplier));

    [Fact]
    public void AMultiplierBelowOneReadsAsThePercentItTakes() => Assert.Equal("35", FigureText.PercentUnder(0.65));

    [Fact]
    public void AFractionReadsAsAPercent() => Assert.Equal("18", FigureText.Percent(0.18));

    [Fact]
    public void AFigureThatIsNoWholePercentIsRefusedRatherThanRounded()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FigureText.Percent(0.123));
        Assert.Throws<ArgumentOutOfRangeException>(() => FigureText.PercentOver(1.234));
    }

    [Fact]
    public void SecondsKeepOneDecimal() => Assert.Equal("1.5", FigureText.Seconds(1.5));

    [Fact]
    public void ASpanThatIsNoWholeTenthIsRefusedRatherThanRounded() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FigureText.Seconds(0.25));

    [Fact]
    public void AHalfShareReadsAsHalvedAndAnyOtherIsRefused()
    {
        Assert.Equal("halved", FigureText.Halved(0.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => FigureText.Halved(0.4));
    }

    [Fact]
    public void AnAmountIsWrittenWithoutCultureSeparators() => Assert.Equal("12345", FigureText.Amount(12345));
}
