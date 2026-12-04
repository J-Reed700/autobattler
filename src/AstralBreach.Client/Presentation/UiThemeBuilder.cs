using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Builds the root Godot theme for fonts, tooltips, scrollbars, and hairline separators.</summary>
internal static class UiThemeBuilder
{
    public static Theme BuildGlobalTheme()
    {
        var theme = new Theme();
        ApplyFonts(theme);
        ApplyTooltipStyle(theme);
        ApplyScrollbars(theme);
        ApplySeparators(theme);
        return theme;
    }

    private static void ApplyFonts(Theme theme)
    {
        Font bodyFont = ClientFonts.BodyFont;
        Font bodySemi = ClientFonts.BodySemiBoldFont;

        theme.DefaultFont = bodyFont;
        theme.DefaultFontSize = 13;
        theme.SetFont("font", "Label", bodyFont);
        theme.SetFont("font", "LineEdit", bodyFont);
        theme.SetFont("normal_font", "RichTextLabel", bodyFont);
        theme.SetFont("italics_font", "RichTextLabel", bodyFont);
        theme.SetFont("font", "TooltipLabel", bodyFont);
        theme.SetFont("bold_font", "RichTextLabel", bodySemi);
        theme.SetFont("bold_italics_font", "RichTextLabel", bodySemi);
        theme.SetFont("font", "Button", ClientFonts.DisplayFont);

        theme.SetColor("font_color", "Label", AstralPalette.TextPrimary);
        theme.SetColor("default_color", "RichTextLabel", AstralPalette.TextPrimary);
        theme.SetColor("font_color", "TooltipLabel", AstralPalette.TextPrimary);
        theme.SetFontSize("font_size", "TooltipLabel", 12);
    }

    private static void ApplyTooltipStyle(Theme theme)
    {
        StyleBoxFlat tooltipStyle = UiPanelStyles.MakeTacticalPanel(
            AstralPalette.SurfaceBase,
            AstralPalette.HairlineStrong,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 12);
        tooltipStyle.ContentMarginLeft = 10.0f;
        tooltipStyle.ContentMarginRight = 10.0f;
        tooltipStyle.ContentMarginTop = 6.0f;
        tooltipStyle.ContentMarginBottom = 6.0f;
        theme.SetStylebox("panel", "TooltipPanel", tooltipStyle);
    }

    private static void ApplyScrollbars(Theme theme)
    {
        StyleBoxFlat scrollTrack = MakeScrollBox(new Color(0.05f, 0.06f, 0.08f, 0.55f), margin: 3);
        StyleBoxFlat scrollGrabber = MakeScrollBox(new Color(0.24f, 0.28f, 0.36f, 0.85f), margin: 0);
        StyleBoxFlat scrollGrabberHover = MakeScrollBox(new Color(0.38f, 0.44f, 0.54f, 0.95f), margin: 0);

        foreach (string barType in new[] { "VScrollBar", "HScrollBar" })
        {
            theme.SetStylebox("scroll", barType, scrollTrack);
            theme.SetStylebox("grabber", barType, scrollGrabber);
            theme.SetStylebox("grabber_highlight", barType, scrollGrabberHover);
            theme.SetStylebox("grabber_pressed", barType, scrollGrabberHover);
        }
    }

    private static void ApplySeparators(Theme theme)
    {
        theme.SetStylebox("separator", "HSeparator", new StyleBoxLine { Color = AstralPalette.Hairline, Thickness = 1 });
        theme.SetStylebox("separator", "VSeparator", new StyleBoxLine { Color = AstralPalette.Hairline, Thickness = 1, Vertical = true });
    }

    private static StyleBoxFlat MakeScrollBox(Color bgColor, float margin)
    {
        var box = new StyleBoxFlat
        {
            BgColor = bgColor,
            CornerRadiusTopLeft = 2,
            CornerRadiusTopRight = 2,
            CornerRadiusBottomLeft = 2,
            CornerRadiusBottomRight = 2
        };
        if (margin > 0)
        {
            box.ContentMarginLeft = margin;
            box.ContentMarginRight = margin;
            box.ContentMarginTop = margin;
            box.ContentMarginBottom = margin;
        }

        return box;
    }
}
