using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using AstralBreach.Domain.Primitives;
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

    [Fact]
    public void ARelicChipIsEdgedByTheHeadersOwnReadingOfRarity()
    {
        Assert.Equal(AstralPalette.EnemyAccent, ActMapPalette.RelicEdge(RelicRarity.Boss));
        Assert.Equal(AstralPalette.AccentBrass, ActMapPalette.RelicEdge(RelicRarity.Rare));
        Assert.Equal(AstralPalette.PlayerAccent, ActMapPalette.RelicEdge(RelicRarity.Common));
        Assert.Equal(AstralPalette.HairlineStrong, ActMapPalette.RelicEdge(RelicRarity.Starter));
    }

    [Fact]
    public void ARarityOfNoKnownKindHasNoEdge()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ActMapPalette.RelicEdge((RelicRarity)99));
    }
}
