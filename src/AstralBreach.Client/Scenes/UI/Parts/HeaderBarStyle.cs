using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>The matte bar across the top of a run screen's panel, ruled off from the body by a hairline.</summary>
public static class HeaderBarStyle
{
    /// <summary>The bar's style, with <paramref name="verticalMargin"/> above and below its contents.</summary>
    public static StyleBoxFlat Create(float verticalMargin)
    {
        return new StyleBoxFlat
        {
            BgColor = AstralPalette.SurfaceElevated,
            BorderColor = AstralPalette.Hairline,
            BorderWidthBottom = 1,
            ContentMarginLeft = 24f,
            ContentMarginRight = 24f,
            ContentMarginTop = verticalMargin,
            ContentMarginBottom = verticalMargin,
            AntiAliasing = true,
            AntiAliasingSize = 1.0f
        };
    }
}
