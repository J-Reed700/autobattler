using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>One segment of a run screen's tab strip, drawn unselected until <see cref="SegmentedTabs{TTab}"/> selects it.</summary>
public static class TabButton
{
    /// <summary>A tab labelled <paramref name="text"/> that fills its share of the strip at <paramref name="height"/>.</summary>
    public static Button Create(string text, string tooltip, float height)
    {
        var btn = new Button
        {
            Text = text,
            TooltipText = tooltip,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0f, height),
            FocusMode = Control.FocusModeEnum.None,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand
        };
        btn.AddThemeFontSizeOverride("font_size", 12);
        Font? font = ArtRegistry.MonoBoldFont ?? ArtRegistry.DisplayFont;
        if (font is not null)
        {
            btn.AddThemeFontOverride("font", new FontVariation { BaseFont = font, SpacingGlyph = 1 });
        }

        AstralUiKit.ApplySegmentedState(btn, false, AstralPalette.AccentBrass);
        return btn;
    }
}
