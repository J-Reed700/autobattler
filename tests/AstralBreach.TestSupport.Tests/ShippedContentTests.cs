namespace AstralBreach.TestSupport.Tests;

public sealed class ShippedContentTests
{
    [Fact]
    public void SourcesExposeLoadedContentSections()
    {
        Assert.NotEmpty(ShippedContent.Sources);
        Assert.Contains("Cards", ShippedContent.Sources.Keys);
        Assert.Contains("Commanders", ShippedContent.Sources.Keys);
    }
}
