using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CardNameTextTests
{
    [Theory]
    [InlineData(0, "Railgunner")]
    [InlineData(1, "Railgunner +1")]
    [InlineData(2, "Railgunner +2")]
    public void WritesTheUpgradeLevelTheSnapshotCarriesAfterTheName(int upgradeLevel, string expected)
    {
        Assert.Equal(expected, CardNameText.WithUpgrade("Railgunner", upgradeLevel));
    }
}
