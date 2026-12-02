using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class SalvageAmountTextTests
{
    [Theory]
    [InlineData(0, "0 ◈")]
    [InlineData(80, "80 ◈")]
    [InlineData(1250, "1250 ◈")]
    public void AnAmountIsItsNumberThenTheSalvageGlyph(int salvage, string expected)
    {
        Assert.Equal(expected, SalvageAmountText.For(salvage));
    }

    [Theory]
    [InlineData(12, "+12 ◈")]
    [InlineData(-50, "-50 ◈")]
    [InlineData(0, "0 ◈")]
    public void AChangeIsSignedWhenItGrowsTheSalvage(int delta, string expected)
    {
        Assert.Equal(expected, SalvageAmountText.Delta(delta));
    }
}
