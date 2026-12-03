using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class DisplayServersTests
{
    [Theory]
    [InlineData("headless", true)]
    [InlineData("Headless", true)]
    [InlineData("macos", false)]
    public void OnlyTheWindowlessServerIsHeadless(string name, bool headless) =>
        Assert.Equal(headless, DisplayServers.IsHeadless(name));
}
