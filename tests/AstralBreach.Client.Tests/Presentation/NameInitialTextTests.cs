using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class NameInitialTextTests
{
    [Theory]
    [InlineData("Vexis", "V")]
    [InlineData("x", "x")]
    [InlineData("", "?")]
    public void ShowsTheNamesFirstCharacterOrAQuestionMark(string name, string expected)
    {
        Assert.Equal(expected, NameInitialText.For(name));
    }
}
