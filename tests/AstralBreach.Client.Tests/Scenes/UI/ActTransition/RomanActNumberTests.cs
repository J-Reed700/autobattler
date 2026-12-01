using AstralBreach.Client.Scenes.UI.ActTransition;

namespace AstralBreach.Client.Tests.Scenes.UI.ActTransition;

public sealed class RomanActNumberTests
{
    [Theory]
    [InlineData(1, "I")]
    [InlineData(2, "II")]
    [InlineData(3, "III")]
    [InlineData(4, "IV")]
    [InlineData(5, "V")]
    [InlineData(6, "6")]
    [InlineData(0, "0")]
    public void ActsOneToFiveAreRomanAndTheRestAreDigits(int actNumber, string expected)
    {
        Assert.Equal(expected, RomanActNumber.For(actNumber));
    }
}
