using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The card's footer row: the cue saying what playing it does, and the Ember it grants when it grants any.</summary>
internal sealed class CardFooterRow
{
    private readonly Label _footerLabel;
    private readonly PanelContainer _embersGrantedBadge;
    private readonly Label _embersGrantedLabel;

    /// <summary>Builds the row at the end of <paramref name="parent"/>, with the Ember granted tag hidden.</summary>
    public CardFooterRow(Container parent)
    {
        // Subtle mono footer cue + optional compact +✹N Ember Granted tag
        var footerRow = new HBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        footerRow.AddThemeConstantOverride("separation", 4);
        parent.AddChild(footerRow);

        _footerLabel = new Label
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            ClipText = true,
            TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        AstralUiKit.StyleMonoLabel(_footerLabel, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        footerRow.AddChild(_footerLabel);

        _embersGrantedBadge = CreateEmbersGrantedBadge();
        footerRow.AddChild(_embersGrantedBadge);
        _embersGrantedLabel = new Label
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(_embersGrantedLabel, 9, AstralPalette.ForgeMoltenGold, bold: true);
        _embersGrantedBadge.AddChild(_embersGrantedLabel);
    }

    /// <summary>Shows <paramref name="footer"/>. A card that grants no Stars hides the tag and leaves it as it was.</summary>
    public void Show(CardFooterLook footer)
    {
        _footerLabel.Text = footer.Cue.Text;
        _footerLabel.AddThemeColorOverride("font_color", footer.Cue.Ink);

        _embersGrantedBadge.Visible = footer.EmbersGranted is not null;
        if (footer.EmbersGranted is string embersGranted)
        {
            _embersGrantedLabel.Text = embersGranted;
        }
    }

    private static PanelContainer CreateEmbersGrantedBadge()
    {
        var embersGrantedBadge = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            Visible = false
        };
        StyleBoxFlat embersGrantedStyle = AstralUiKit.MakePillStyle(AstralPalette.ForgeMoltenGold, 0.22f, 2);
        embersGrantedStyle.ContentMarginLeft = 4.0f;
        embersGrantedStyle.ContentMarginRight = 4.0f;
        embersGrantedStyle.ContentMarginTop = 1.0f;
        embersGrantedStyle.ContentMarginBottom = 1.0f;
        embersGrantedBadge.AddThemeStyleboxOverride("panel", embersGrantedStyle);
        return embersGrantedBadge;
    }
}
