using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class PromotionCueTextTests
{
    [Fact]
    public void TheApexCueReadsAsItAlwaysHas()
    {
        Assert.Equal("★★★ APEX OVERDRIVE", PromotionCueText.ApexOverdrive);
    }
}
