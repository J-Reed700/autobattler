using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class HullReadoutTextTests
{
    [Fact]
    public void TheReadoutIsTheHullLeftOutOfItsMax()
    {
        Assert.Equal("62/88", HullReadoutText.For(62, 88));
    }
}
