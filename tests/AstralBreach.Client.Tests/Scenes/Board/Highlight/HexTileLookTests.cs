using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Highlight;

public sealed class HexTileLookTests
{
    [Fact]
    public void AnUnconsecratedHexCarriesZeroConsecrationStrength()
    {
        HexTileLook look = HexTileLook.For(new HexCoord(0, 0), HexHighlightKind.None, hovered: false, breachIncoming: false, HexConsecration.None);

        Assert.Equal(0.0f, look.Consecration.Strength);
        Assert.Equal(AstralPalette.PlayerAccent, look.Consecration.Color);
    }

    [Fact]
    public void AConsecratedCommanderHexCarriesCosmeticColorAndFullStrength()
    {
        var color = new Color(0.95f, 0.42f, 0.22f);
        HexTileLook look = HexTileLook.For(
            new HexCoord(0, 0),
            HexHighlightKind.None,
            hovered: false,
            breachIncoming: false,
            new HexConsecration(color, 1.0f));

        Assert.Equal(1.0f, look.Consecration.Strength);
        Assert.Equal(color, look.Consecration.Color);
    }
}
