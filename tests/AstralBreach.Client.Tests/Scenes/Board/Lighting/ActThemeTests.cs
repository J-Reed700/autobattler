using AstralBreach.Client.Scenes.Board.Lighting;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests.Scenes.Board.Lighting;

public sealed class ActThemeTests
{
    [Fact]
    public void EveryCampaignActHasATheme()
    {
        Assert.Equal(
            [ActTheme.AstralPerimeter, ActTheme.SunkenForgeSpire, ActTheme.SingularitySanctum, ActTheme.MythicBreach, ActTheme.VoidDimension],
            Enumerable.Range(RunActs.First, RunActs.Total).Select(ActTheme.For));
    }

    [Theory]
    [InlineData(RunActs.First - 1)]
    [InlineData(RunActs.Total + 1)]
    public void AnActWithNoThemeFailsLoudly(int actNumber)
    {
        ArgumentOutOfRangeException failure = Assert.Throws<ArgumentOutOfRangeException>(() => ActTheme.For(actNumber));

        Assert.Equal(actNumber, failure.ActualValue);
    }
}
