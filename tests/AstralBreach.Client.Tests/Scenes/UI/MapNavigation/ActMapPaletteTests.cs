using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

public sealed class ActMapPaletteTests
{
    [Fact]
    public void EveryNodeStatusHasItsOwnInk()
    {
        Color[] inks = [.. Enum.GetValues<ChartNodeStatus>().Select(ActMapPalette.Status)];

        Assert.Equal(4, inks.Distinct().Count());
        Assert.Equal(AstralPalette.AccentBrass, ActMapPalette.Status(ChartNodeStatus.Enterable));
        Assert.Equal(AstralPalette.HpGreen, ActMapPalette.Status(ChartNodeStatus.Cleared));
    }

    [Fact]
    public void AStatusThatIsNoneOfThemIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ActMapPalette.Status((ChartNodeStatus)99));
    }
}
