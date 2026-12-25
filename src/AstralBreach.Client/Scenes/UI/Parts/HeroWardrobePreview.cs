using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// Side-by-side live Commander wardrobe preview: 3D standee turntable above a 2D preview strip showing the styled
/// <see cref="CosmeticPortraitFrame"/>, miniature Heroic hand card bezel preview, and active cosmetic set tracker.
/// </summary>
internal sealed partial class HeroWardrobePreview : PanelContainer
{
    private readonly ArtLibrary _art;
    private readonly HeroWardrobePreviewStage _stage;
    private readonly CosmeticPortraitFrame _portraitFrame;
    private readonly PanelContainer _miniCardShell;
    private readonly ColorRect _miniCardStrip;
    private readonly TextureRect _miniCardBanner;
    private readonly Label _miniCardName;
    private readonly PanelContainer _setPanel;
    private readonly Label _setLabel;

    private readonly IContentCatalog _catalog;
    private CommanderDefinition? _commander;
    private CommanderCosmeticLook _equipped = CommanderCosmeticLook.Empty;

    public HeroWardrobePreview(ArtLibrary art, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(catalog);
        _art = art;
        _catalog = catalog;
        CustomMinimumSize = new Vector2(284.0f, 0.0f);
        SizeFlagsVertical = SizeFlags.ExpandFill;
        AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.EclipseViolet, cornerRadius: 2));

        VBoxContainer col = BuildColumn(this);
        _stage = new HeroWardrobePreviewStage(art, catalog);
        col.AddChild(_stage);
        col.AddChild(BuildDragHint());
        col.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.HairlineStrong, 0.55f));

        HBoxContainer strip = BuildStrip(col);
        _portraitFrame = new CosmeticPortraitFrame(64.0f, AstralPalette.HairlineStrong);
        strip.AddChild(_portraitFrame);
        (_miniCardShell, _miniCardStrip, _miniCardBanner, _miniCardName) = BuildMiniHeroicCard(strip);
        (_setPanel, _setLabel) = BuildSetTracker(col);
    }

    public void ShowCommander(CommanderDefinition commander, CommanderCosmeticLook equipped)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(equipped);
        _commander = commander;
        _equipped = equipped;

        Texture2D portrait = _art.GetUnitPortrait(commander.UnitDefId);
        _portraitFrame.SetPortrait(portrait);
        _miniCardBanner.Texture = ArtLibrary.WideVariant(portrait);
        _miniCardName.Text = commander.Name.ToUpperInvariant();
        _stage.SetCommander(commander, equipped);
        ApplyTwoDeeLook(equipped);
    }

    /// <summary>Shows the commander wearing <paramref name="cosmetic"/> over what it wears.</summary>
    /// <exception cref="InvalidOperationException">No commander is shown yet.</exception>
    public void TryOn(HeroCosmeticDefinition cosmetic, bool unlocked)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        if (_commander is null)
        {
            throw new InvalidOperationException("A cosmetic is tried on a commander, and none is shown yet.");
        }

        CommanderCosmeticLook shown = _equipped.WithPreview(cosmetic, _catalog);
        _stage.ShowCosmetics(shown, cosmetic, unlocked);
        ApplyTwoDeeLook(shown);
    }

    /// <summary>Shows the commander in what it wears; before a commander is shown, nothing is tried on to clear.</summary>
    public void ClearTryOn()
    {
        if (_commander is null)
        {
            return;
        }

        _stage.ShowCosmetics(_equipped, hovered: null, unlocked: false);
        ApplyTwoDeeLook(_equipped);
    }

    public void SetActive(bool active) => _stage.SetActive(active);

    private void ApplyTwoDeeLook(CommanderCosmeticLook look)
    {
        _portraitFrame.ApplyCosmetics(look);
        var heroic = new HeroicCardCosmetic(look.Frame, look.ActiveSet);
        _miniCardShell.AddThemeStyleboxOverride(
            "panel",
            CardFrameStyler.CreateCardShellStyle(AstralPalette.AccentBrass, AstralPalette.CardShellResting, isSelected: false, isHovered: false, isHeroic: true, heroic));
        _miniCardStrip.Color = CardFrameStyler.ResolveHeroicStripColor(AstralPalette.AccentBrass, isAffordable: true, isHeroic: true, heroic);
        CardBannerBuilder.ApplyBannerShader(_miniCardBanner, AstralPalette.AccentBrass, BannerBrightness.Lit, AstralPalette.SurfaceElevated);
        CardBannerBuilder.ApplyHeroicFoil(_miniCardBanner, look.Frame, look.ActiveSet);
        ApplySetTracker(look.ActiveSet);
    }

    private void ApplySetTracker(ActiveCosmeticSetSnapshot? activeSet)
    {
        if (activeSet is null)
        {
            _setLabel.Text = CosmeticText.SetStatusShort(null);
            _setLabel.AddThemeColorOverride("font_color", AstralPalette.TextDim);
            _setPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
            return;
        }

        Color setColor = CosmeticColor.ForSet(activeSet.SetId);
        _setLabel.Text = CosmeticText.SetResonanceLabel(activeSet);
        _setLabel.AddThemeColorOverride("font_color", activeSet.IsComplete ? AstralPalette.TierApexGold : setColor);
        _setPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(setColor, cornerRadius: 2));
    }

    private static VBoxContainer BuildColumn(PanelContainer root)
    {
        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 10);
        margin.AddThemeConstantOverride("margin_right", 10);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        root.AddChild(margin);

        var col = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        col.AddThemeConstantOverride("separation", 8);
        margin.AddChild(col);
        return col;
    }

    private static HBoxContainer BuildStrip(VBoxContainer col)
    {
        var strip = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        strip.AddThemeConstantOverride("separation", 10);
        col.AddChild(strip);
        return strip;
    }

    private static Label BuildDragHint()
    {
        var hint = new Label
        {
            Text = CosmeticText.PreviewControlsHint,
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(hint, 8, AstralPalette.TextDim, letterSpacing: 1);
        return hint;
    }

    private static (PanelContainer Shell, ColorRect Strip, TextureRect Banner, Label Name) BuildMiniHeroicCard(HBoxContainer strip)
    {
        var shell = new PanelContainer
        {
            CustomMinimumSize = new Vector2(180.0f, 64.0f),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            ClipChildren = ClipChildrenMode.AndDraw,
            MouseFilter = MouseFilterEnum.Ignore
        };
        strip.AddChild(shell);

        var vbox = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        vbox.AddThemeConstantOverride("separation", 0);
        shell.AddChild(vbox);

        ColorRect topStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 2.0f);
        vbox.AddChild(topStrip);

        var pad = new MarginContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        pad.AddThemeConstantOverride("margin_left", 6);
        pad.AddThemeConstantOverride("margin_right", 6);
        pad.AddThemeConstantOverride("margin_top", 4);
        pad.AddThemeConstantOverride("margin_bottom", 4);
        vbox.AddChild(pad);

        var inner = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        inner.AddThemeConstantOverride("separation", 2);
        pad.AddChild(inner);

        Label name = BuildMiniCardHeader(inner);

        var banner = new TextureRect
        {
            CustomMinimumSize = new Vector2(0.0f, 38.0f),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            MouseFilter = MouseFilterEnum.Ignore
        };
        inner.AddChild(banner);
        return (shell, topStrip, banner, name);
    }

    private static Label BuildMiniCardHeader(VBoxContainer inner)
    {
        var hdr = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        hdr.AddThemeConstantOverride("separation", 6);
        var eyebrow = new Label { Text = CosmeticText.HeroicCardEyebrow, MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(eyebrow, 8, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        hdr.AddChild(eyebrow);
        var name = new Label
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            HorizontalAlignment = HorizontalAlignment.Right,
            TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
            ClipText = true,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(name, 8, AstralPalette.TextPrimary, bold: true);
        hdr.AddChild(name);
        inner.AddChild(hdr);
        return name;
    }

    private static (PanelContainer Panel, Label Text) BuildSetTracker(VBoxContainer col)
    {
        var panel = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
        col.AddChild(panel);

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 8);
        margin.AddThemeConstantOverride("margin_right", 8);
        margin.AddThemeConstantOverride("margin_top", 5);
        margin.AddThemeConstantOverride("margin_bottom", 5);
        panel.AddChild(margin);

        var label = new Label { HorizontalAlignment = HorizontalAlignment.Center };
        AstralUiKit.StyleMonoLabel(label, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        margin.AddChild(label);
        return (panel, label);
    }
}
