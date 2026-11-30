using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>A unit portrait inside a hairline inset tray, kept to its aspect ratio within the frame.</summary>
public static class FramedPortrait
{
    /// <summary>
    /// The framed <paramref name="texture"/>, at least <paramref name="minSize"/>, sized in its container by
    /// <paramref name="horizontal"/> and <paramref name="vertical"/>. The frame ignores the mouse so the tile it sits on
    /// keeps its hover and clicks.
    /// </summary>
    public static PanelContainer Create(Texture2D texture, Vector2 minSize, Control.SizeFlags horizontal, Control.SizeFlags vertical)
    {
        var frame = new PanelContainer
        {
            CustomMinimumSize = minSize,
            SizeFlagsHorizontal = horizontal,
            SizeFlagsVertical = vertical,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        frame.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 2));

        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 4);
        margin.AddThemeConstantOverride("margin_right", 4);
        margin.AddThemeConstantOverride("margin_top", 4);
        margin.AddThemeConstantOverride("margin_bottom", 4);
        frame.AddChild(margin);

        var rect = new TextureRect
        {
            Texture = texture,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        margin.AddChild(rect);
        return frame;
    }
}
