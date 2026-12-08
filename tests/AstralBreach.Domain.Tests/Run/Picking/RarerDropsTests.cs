using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Tests.Run.Picking;

public sealed class RarerDropsTests
{
    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(3, true)]
    [InlineData(4, true)]
    public void DropsLeanRarerFromTheSecondAct(int actNumber, bool leansRarer) =>
        Assert.Equal(leansRarer, RarerDrops.LeanIn(actNumber));
}
