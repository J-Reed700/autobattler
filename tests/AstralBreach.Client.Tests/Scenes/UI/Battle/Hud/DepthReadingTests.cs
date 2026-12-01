using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class DepthReadingTests
{
    [Fact]
    public void ARunAtNoDepthShowsNone()
    {
        Assert.Null(DepthReading.For(0));
    }

    [Fact]
    public void AShallowDepthReadsInBrassWithItsRules()
    {
        BreachDepthModifiers rules = BreachDepthModifiers.ForDepth(2);

        Assert.Equal(
            new DepthReading("2", BattleTone.AccentBrass, $"{rules.Title}: {string.Join(" ", rules.ActiveRuleSummaries)}"),
            DepthReading.For(2));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    public void FromDepthThreeTheDepthReadsInTheEnemysColor(int depth)
    {
        Assert.Equal(BattleTone.EnemyAccent, DepthReading.For(depth)?.Tone);
    }
}
