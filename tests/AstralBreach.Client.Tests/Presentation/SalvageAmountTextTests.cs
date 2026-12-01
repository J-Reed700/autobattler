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
}
