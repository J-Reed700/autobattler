using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>
/// The card's body under its header: its name, its art banner, its gear and enchantment line, a divider and its
/// description.
/// </summary>
internal sealed class CardBodyStack
{
    private readonly ArtLibrary _art;
    private readonly Label _nameLabel;
    private readonly PanelContainer _portraitFrame;
    private readonly TextureRect _portraitRect;
    private readonly Label _enchantBadge;
    private readonly ColorRect _divider;
    private readonly RichTextLabel _descriptionLabel;

    /// <summary>Builds the body at the end of <paramref name="parent"/>, with the art and the loadout line hidden.</summary>
    public CardBodyStack(ArtLibrary art, Container parent)
    {
        _art = art;
        // Card Name (Chakra Petch SemiBold 12px)
        _nameLabel = CreateNameLabel();
        parent.AddChild(_nameLabel);

        // Inset art banner with crisp 1px hairline border + ClipChildren
        _portraitFrame = CreatePortraitFrame();
        parent.AddChild(_portraitFrame);
        _portraitRect = new TextureRect
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(0, 52),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered
        };
        _portraitFrame.AddChild(_portraitRect);

        // Optional Forge Enchantment & Equipped Gear micro-line
        _enchantBadge = CreateEnchantBadge();
        parent.AddChild(_enchantBadge);

        // Clean 1px architectural divider
        _divider = new ColorRect
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(0, 1.0f),
            Color = AstralPalette.Hairline
        };
        parent.AddChild(_divider);

        // Description (Barlow, keyword-highlighted BBCode, MouseFilter=Ignore)
        _descriptionLabel = CreateDescriptionLabel();
        parent.AddChild(_descriptionLabel);
    }

    /// <summary>
    /// Shows <paramref name="body"/>, with the art of <paramref name="card"/> drawn over <paramref name="frame"/>'s
    /// body. A card with no gear or enchantment hides the loadout line and leaves it as it was.
    /// </summary>
    public void Show(CardSnapshot card, CardFrameLook frame, CardBodyLook body) =>
        Show(card, frame, body, HeroicCardCosmetic.None);

    /// <summary>Shows <paramref name="body"/> with optional Heroic Commander cosmetic framing.</summary>
    public void Show(CardSnapshot card, CardFrameLook frame, CardBodyLook body, HeroicCardCosmetic heroicCosmetic)
    {
        _nameLabel.Text = body.Name;
        AstralUiKit.StyleDisplayLabel(_nameLabel, 12, AstralPalette.TextPrimary, bold: false, letterSpacing: 0);

        CardFrameStyler.ApplyCardArt(_art, _portraitFrame, _portraitRect, card, frame, heroicCosmetic);

        _enchantBadge.Visible = body.Loadout.HasValue;
        if (body.Loadout is CardLine loadout)
        {
            _enchantBadge.Text = loadout.Text;
            _enchantBadge.AddThemeColorOverride("font_color", loadout.Ink);
        }

        _divider.Color = AstralPalette.Hairline;

        SetDescriptionSize(_descriptionLabel, body.DescriptionSize);
        _descriptionLabel.AddThemeColorOverride("default_color", body.Description.Ink);
        _descriptionLabel.Text = body.Description.Text;
    }

    private static void SetDescriptionSize(RichTextLabel label, int size)
    {
        label.AddThemeFontSizeOverride("normal_font_size", size);
        label.AddThemeFontSizeOverride("bold_font_size", size);
        label.AddThemeFontSizeOverride("italics_font_size", size);
        label.AddThemeFontSizeOverride("bold_italics_font_size", size);
    }

    private static Label CreateNameLabel()
    {
        var nameLabel = new Label
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Left,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            CustomMinimumSize = new Vector2(0, 20)
        };
        AstralUiKit.StyleDisplayLabel(nameLabel, 12, AstralPalette.TextPrimary, bold: false, letterSpacing: 0);
        return nameLabel;
    }

    private static PanelContainer CreatePortraitFrame()
    {
        var portraitFrame = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            ClipChildren = CanvasItem.ClipChildrenMode.AndDraw,
            Visible = false
        };
        StyleBoxFlat portraitStyle = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        portraitStyle.ContentMarginLeft = 0.0f;
        portraitStyle.ContentMarginRight = 0.0f;
        portraitStyle.ContentMarginTop = 0.0f;
        portraitStyle.ContentMarginBottom = 0.0f;
        portraitFrame.AddThemeStyleboxOverride("panel", portraitStyle);
        return portraitFrame;
    }

    private static Label CreateEnchantBadge()
    {
        var enchantBadge = new Label
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Left,
            ClipText = true,
            TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
            Visible = false
        };
        AstralUiKit.StyleMonoLabel(enchantBadge, 9, AstralPalette.AccentBrass, bold: false);
        return enchantBadge;
    }

    private static RichTextLabel CreateDescriptionLabel()
    {
        var descriptionLabel = new RichTextLabel
        {
            BbcodeEnabled = true,
            ScrollActive = false,
            FitContent = false,
            ClipContents = true,
            SelectionEnabled = false,
            MetaUnderlined = false,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        descriptionLabel.AddThemeFontOverride("normal_font", ClientFonts.BodyFont);
        descriptionLabel.AddThemeFontOverride("italics_font", ClientFonts.BodyFont);
        descriptionLabel.AddThemeFontOverride("bold_font", ClientFonts.BodySemiBoldFont);
        descriptionLabel.AddThemeFontOverride("bold_italics_font", ClientFonts.BodySemiBoldFont);
        SetDescriptionSize(descriptionLabel, CardDescriptionSize.Regular);
        descriptionLabel.AddThemeColorOverride("default_color", AstralPalette.TextSecondary);
        return descriptionLabel;
    }
}
