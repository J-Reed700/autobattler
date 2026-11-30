using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Highlight;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Highlight;

public sealed class HexTileLookTests
{
    private static readonly Color Base = new(0.10f, 0.20f, 0.30f);
    private static readonly Color Edge = new(0.40f, 0.50f, 0.60f);
    private static readonly Color Highlight = new(0.90f, 0.10f, 0.50f);

    [Fact]
    public void APlainSlabShowsItsZonesFaceAndAFaintEdgeGlow()
    {
        HexTileLook look = Look(lit: false, hovered: false, breach: false);

        Assert.Equal(Base, look.FallbackAlbedo);
        Assert.Equal(Edge * 0.25f, look.FallbackEmission);
    }

    [Fact]
    public void ALitSlabBlendsTowardItsHighlightAndGlowsWithIt()
    {
        HexTileLook look = Look(lit: true, hovered: false, breach: false);

        Assert.Equal(Base.Lerp(Highlight, 0.32f), look.FallbackAlbedo);
        Assert.Equal(Highlight * 0.65f, look.FallbackEmission);
    }

    [Fact]
    public void AnIncomingBreachBlendsTowardTheWarningAndGlowsWithIt()
    {
        HexTileLook look = Look(lit: false, hovered: false, breach: true);

        Assert.Equal(Base.Lerp(AstralPalette.BreachWarning, 0.35f), look.FallbackAlbedo);
        Assert.Equal(AstralPalette.BreachWarning * 0.85f, look.FallbackEmission);
    }

    [Fact]
    public void AnIncomingBreachBlendsOverTheHighlightAndOutglowsIt()
    {
        HexTileLook look = Look(lit: true, hovered: false, breach: true);

        Assert.Equal(Base.Lerp(Highlight, 0.32f).Lerp(AstralPalette.BreachWarning, 0.35f), look.FallbackAlbedo);
        Assert.Equal(AstralPalette.BreachWarning * 0.85f, look.FallbackEmission);
    }

    [Fact]
    public void ThePointerWhitensAPlainSlabAndGlowsWithTheHoverOutline()
    {
        HexTileLook look = Look(lit: false, hovered: true, breach: false);

        Assert.Equal(Base.Lerp(Colors.White, 0.28f), look.FallbackAlbedo);
        Assert.Equal(AstralPalette.HoverOutline * 0.8f, look.FallbackEmission);
    }

    [Fact]
    public void ThePointerWhitensOverTheBreachAndTheHighlightAndOutglowsBoth()
    {
        HexTileLook look = Look(lit: true, hovered: true, breach: true);

        Color blended = Base.Lerp(Highlight, 0.32f).Lerp(AstralPalette.BreachWarning, 0.35f).Lerp(Colors.White, 0.28f);
        Assert.Equal(blended, look.FallbackAlbedo);
        Assert.Equal(AstralPalette.HoverOutline * 0.8f, look.FallbackEmission);
    }

    private static HexTileLook Look(bool lit, bool hovered, bool breach) =>
        new(Base, Edge, Highlight, lit ? 0.88f : 0.0f, hovered ? 1.0f : 0.0f, breach ? 1.0f : 0.0f);
}
