using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Glossary;

/// <summary>Creates chip, pill, and close buttons and manages recursive pointer filtering for glossary cards.</summary>
internal static class GlossaryWidgets
{
    public static Button MakeRelatedChip(GlossaryEntry entry)
    {
        var btn = new Button
        {
            Text = entry.Title,
            FocusMode = Control.FocusModeEnum.None,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand
        };
        StyleChipButton(btn, AstralPalette.HairlineStrong, GlossaryPalette.ChipBgColor, AstralPalette.GlossaryLink, fontSize: 11);
        return btn;
    }

    public static Button MakeBreadcrumbPill(string title, bool isCurrent)
    {
        var btn = new Button
        {
            Text = title,
            FocusMode = Control.FocusModeEnum.None,
            Disabled = isCurrent,
            MouseDefaultCursorShape = isCurrent ? Control.CursorShape.Arrow : Control.CursorShape.PointingHand
        };

        Color bg = isCurrent ? AstralPalette.SurfaceElevated : GlossaryPalette.ChipBgColor;
        Color border = isCurrent ? AstralPalette.AccentBrass : AstralPalette.Hairline;
        Color fg = isCurrent ? AstralPalette.TextPrimary : AstralPalette.TextSecondary;
        StyleChipButton(btn, border, bg, fg, fontSize: 11);
        return btn;
    }

    public static Button MakeCloseAllButton(string text)
    {
        var btn = new Button
        {
            Text = text,
            FocusMode = Control.FocusModeEnum.None,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand
        };
        StyleChipButton(btn, AstralPalette.HairlineStrong, GlossaryPalette.ChipBgColor, AstralPalette.TextSecondary, fontSize: 10);
        return btn;
    }

    public static Button MakeCardCloseButton()
    {
        var btn = new Button
        {
            Text = "✕",
            CustomMinimumSize = new Vector2(28.0f, 28.0f),
            SizeFlagsVertical = Control.SizeFlags.ShrinkBegin,
            FocusMode = Control.FocusModeEnum.None,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand
        };
        StyleChipButton(btn, AstralPalette.HairlineStrong, AstralPalette.SurfaceInset, AstralPalette.TextSecondary, fontSize: 12);
        return btn;
    }

    public static void SetMouseFilterRecursive(Control control, Control.MouseFilterEnum filter)
    {
        control.MouseFilter = filter;
        foreach (Node child in control.GetChildren())
        {
            if (child is Control childControl)
            {
                SetMouseFilterRecursive(childControl, filter);
            }
        }
    }

    private static void StyleChipButton(Button btn, Color border, Color bg, Color textColor, int fontSize)
    {
        StyleBoxFlat normal = MakeChipStyle(bg, border);
        StyleBoxFlat hover = MakeChipStyle(AstralPalette.SurfaceHover, AstralPalette.AccentBrass);

        btn.AddThemeStyleboxOverride("normal", normal);
        btn.AddThemeStyleboxOverride("hover", hover);
        btn.AddThemeStyleboxOverride("pressed", hover);
        btn.AddThemeStyleboxOverride("disabled", normal);
        btn.AddThemeStyleboxOverride("focus", normal);
        btn.AddThemeFontSizeOverride("font_size", fontSize);
        btn.AddThemeFontOverride("font", ClientFonts.MonoFont);
        btn.AddThemeColorOverride("font_color", textColor);
        btn.AddThemeColorOverride("font_hover_color", AstralPalette.TextPrimary);
        btn.AddThemeColorOverride("font_pressed_color", AstralPalette.AccentBrassBright);
        btn.AddThemeColorOverride("font_disabled_color", textColor);
    }

    private static StyleBoxFlat MakeChipStyle(Color bg, Color border)
    {
        StyleBoxFlat box = AstralUiKit.MakeTacticalPanel(bg, border, cornerRadius: 2, borderWidth: 1, shadowSize: 0);
        box.ContentMarginLeft = 9;
        box.ContentMarginRight = 9;
        box.ContentMarginTop = 4;
        box.ContentMarginBottom = 4;
        return box;
    }
}
