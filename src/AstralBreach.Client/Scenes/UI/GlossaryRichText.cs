using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Reusable drop-in RichTextLabel that renders plain text with clickable,
/// color-coded glossary keyword links wired to <see cref="GlossaryHub"/>.
/// </summary>
public sealed partial class GlossaryRichText : RichTextLabel
{
    private bool _signalsWired;

    public GlossaryRichText()
    {
        BbcodeEnabled = true;
        FitContent = true;
        ScrollActive = false;
        SelectionEnabled = false;
        MetaUnderlined = false;
        MouseFilter = MouseFilterEnum.Pass;
        AutowrapMode = TextServer.AutowrapMode.WordSmart;
    }

    public override void _Ready()
    {
        if (!_signalsWired)
        {
            _signalsWired = true;
            MetaClicked += OnMetaClicked;
            MetaHoverStarted += OnMetaHoverStarted;
            MetaHoverEnded += OnMetaHoverEnded;
        }
    }

    public override void _ExitTree()
    {
        if (_signalsWired)
        {
            _signalsWired = false;
            MetaClicked -= OnMetaClicked;
            MetaHoverStarted -= OnMetaHoverStarted;
            MetaHoverEnded -= OnMetaHoverEnded;
        }
    }

    /// <summary>
    /// Converts plain text into clickable glossary BBCode and applies typography overrides.
    /// </summary>
    public void SetGlossaryText(
        string plainText,
        int fontSize = 12,
        Color? baseColor = null,
        string? excludeKeywordId = null,
        HorizontalAlignment align = HorizontalAlignment.Left)
    {
        Font? bodyFont = ArtRegistry.BodyFont;
        Font? boldFont = ArtRegistry.BodySemiBoldFont;
        if (bodyFont is not null)
        {
            AddThemeFontOverride("normal_font", bodyFont);
            AddThemeFontOverride("italics_font", bodyFont);
        }

        if (boldFont is not null)
        {
            AddThemeFontOverride("bold_font", boldFont);
            AddThemeFontOverride("bold_italics_font", boldFont);
        }

        AddThemeFontSizeOverride("normal_font_size", fontSize);
        AddThemeFontSizeOverride("bold_font_size", fontSize);
        AddThemeFontSizeOverride("italics_font_size", fontSize);
        AddThemeFontSizeOverride("bold_italics_font_size", fontSize);
        AddThemeColorOverride("default_color", baseColor ?? AstralPalette.TextPrimary);

        string bbcode = KeywordGlossary.ToClickableBbCode(plainText ?? string.Empty, excludeKeywordId);
        Text = align switch
        {
            HorizontalAlignment.Center => $"[center]{bbcode}[/center]",
            HorizontalAlignment.Right => $"[right]{bbcode}[/right]",
            HorizontalAlignment.Fill => $"[fill]{bbcode}[/fill]",
            _ => bbcode
        };
    }

    private static void OnMetaClicked(Variant meta)
    {
        string keywordId = meta.AsString();
        if (!string.IsNullOrWhiteSpace(keywordId))
        {
            GlossaryHub.Open(keywordId);
        }
    }

    private void OnMetaHoverStarted(Variant _)
    {
        MouseDefaultCursorShape = CursorShape.PointingHand;
    }

    private void OnMetaHoverEnded(Variant _)
    {
        MouseDefaultCursorShape = CursorShape.Arrow;
    }
}
