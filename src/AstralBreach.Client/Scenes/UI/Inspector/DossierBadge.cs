using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A clickable keyword micro-tag, which opens its entry in the Codex.</summary>
internal static class DossierBadge
{
    /// <summary>The button of <paramref name="badge"/>.</summary>
    public static Button Create(DossierBadgeModel badge)
    {
        var button = new Button
        {
            Text = badge.Text,
            FocusMode = Control.FocusModeEnum.None,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand,
            TooltipText = badge.Tooltip
        };

        StyleBoxFlat normal = Pill(badge.Accent, 0.14f);
        StyleBoxFlat hover = Pill(badge.Accent, 0.30f);
        hover.BorderColor = AstralPalette.HairlineStrong;
        hover.BgColor = AstralPalette.SurfaceHover;
        button.AddThemeStyleboxOverride("normal", normal);
        button.AddThemeStyleboxOverride("hover", hover);
        button.AddThemeStyleboxOverride("pressed", Pill(badge.Accent, 0.42f));
        button.AddThemeStyleboxOverride("focus", normal);

        Font? monoFont = ClientFonts.MonoBoldFont ?? ClientFonts.MonoFont;
        if (monoFont is not null)
        {
            button.AddThemeFontOverride("font", new FontVariation { BaseFont = monoFont, SpacingGlyph = 1 });
        }

        button.AddThemeFontSizeOverride("font_size", 9);
        button.AddThemeColorOverride("font_color", DossierPalette.AccentInk(badge.Accent));
        button.AddThemeColorOverride("font_hover_color", AstralPalette.TextPrimary);
        button.AddThemeColorOverride("font_pressed_color", AstralPalette.AccentBrass);
        string glossaryId = badge.GlossaryId;
        button.Pressed += () => GlossaryRequests.Open(button, glossaryId);
        return button;
    }

    private static StyleBoxFlat Pill(Color accent, float bgAlpha)
    {
        StyleBoxFlat pill = AstralUiKit.MakePillStyle(accent, bgAlpha, cornerRadius: 2);
        pill.ContentMarginLeft = 6;
        pill.ContentMarginRight = 6;
        pill.ContentMarginTop = 2;
        pill.ContentMarginBottom = 2;
        return pill;
    }
}
