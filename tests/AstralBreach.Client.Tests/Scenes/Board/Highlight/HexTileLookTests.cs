using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Highlight;

public sealed class HexTileLookTests
{
    private static readonly BattleBoardSnapshot Board = BattleFactory.BoardFor(BattlefieldLayout.Standard7x6);

    [Fact]
    public void AnUnconsecratedHexCarriesZeroConsecrationStrength()
    {
        HexTileLook look = HexTileLook.For(Board, new HexCoord(0, 0), HexHighlightKind.None, hovered: false, breachIncoming: false, colossalOccupied: false, HexConsecration.None);

        Assert.Equal(0.0f, look.Consecration.Strength);
        Assert.Equal(AstralPalette.PlayerAccent, look.Consecration.Color);
    }

    [Fact]
    public void AConsecratedCommanderHexCarriesCosmeticColorAndFullStrength()
    {
        var color = new Color(0.95f, 0.42f, 0.22f);
        HexTileLook look = HexTileLook.For(
            Board,
            new HexCoord(0, 0),
            HexHighlightKind.None,
            hovered: false,
            breachIncoming: false,
            colossalOccupied: false,
            new HexConsecration(color, 1.0f));

        Assert.Equal(1.0f, look.Consecration.Strength);
        Assert.Equal(color, look.Consecration.Color);
    }
}
