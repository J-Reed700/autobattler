using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Barks;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.UI.Barks;

public sealed class BarkPaletteTests
{
    [Fact]
    public void TheToastsFillIsTheBaseSurfaceAlmostOpaque() => Assert.Equal(
        new Color(AstralPalette.SurfaceBase, 0.94f),
        BarkPalette.PanelFill(AstralPalette.SurfaceBase));

    [Fact]
    public void AFadeOnlyChangesTheToastsOpacity() => Assert.Equal(new Color(1.0f, 1.0f, 1.0f, 0.5f), BarkPalette.Fade(0.5f));
}
