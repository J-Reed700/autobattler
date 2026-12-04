using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The card's footer row: the cue saying what playing it does, and the Stars it grants when it grants any.</summary>
internal sealed class CardFooterRow
{
    private readonly Label _footerLabel;
    private readonly PanelContainer _starsGrantedBadge;
    private readonly Label _starsGrantedLabel;

    /// <summary>Builds the row at the end of <paramref name="parent"/>, with the Stars granted tag hidden.</summary>
    public CardFooterRow(Container parent)
    {
        // Subtle mono footer cue + optional compact +★N Stars Granted tag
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

        _starsGrantedBadge = CreateStarsGrantedBadge();
        footerRow.AddChild(_starsGrantedBadge);
        _starsGrantedLabel = new Label
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(_starsGrantedLabel, 9, AstralPalette.ForgeMoltenGold, bold: true);
        _starsGrantedBadge.AddChild(_starsGrantedLabel);
    }

    /// <summary>Shows <paramref name="footer"/>. A card that grants no Stars hides the tag and leaves it as it was.</summary>
    public void Show(CardFooterLook footer)
    {
        _footerLabel.Text = footer.Cue.Text;
        _footerLabel.AddThemeColorOverride("font_color", footer.Cue.Ink);

        _starsGrantedBadge.Visible = footer.StarsGranted is not null;
        if (footer.StarsGranted is string starsGranted)
        {
            _starsGrantedLabel.Text = starsGranted;
        }
    }

    private static PanelContainer CreateStarsGrantedBadge()
    {
        var starsGrantedBadge = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            Visible = false
        };
        StyleBoxFlat starsGrantedStyle = AstralUiKit.MakePillStyle(AstralPalette.ForgeMoltenGold, 0.22f, 2);
        starsGrantedStyle.ContentMarginLeft = 4.0f;
        starsGrantedStyle.ContentMarginRight = 4.0f;
        starsGrantedStyle.ContentMarginTop = 1.0f;
        starsGrantedStyle.ContentMarginBottom = 1.0f;
        starsGrantedBadge.AddThemeStyleboxOverride("panel", starsGrantedStyle);
        return starsGrantedBadge;
    }
}
