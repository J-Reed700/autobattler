using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// A commander's card on the title: the faction's strip, the portrait, name, title and stats, the description with its
/// glossary keywords, the starting relic's tray, and the button that selects the commander. Selection lights the card
/// in the faction's color.
/// </summary>
internal sealed class CommanderCard
{
    private readonly Color _factionColor;
    private readonly Button _selectButton;

    /// <summary>Builds the card, not yet lit either way, for <paramref name="card"/>; its button calls <paramref name="select"/>.</summary>
    public CommanderCard(ArtLibrary art, CommanderCardModel card, Action<CommanderDefId> select)
    {
        ArgumentNullException.ThrowIfNull(card);
        ArgumentNullException.ThrowIfNull(select);
        Id = card.Id;
        _factionColor = AstralPalette.ForFaction(card.Identity.FactionTag);
        Panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(290.0f, 252.0f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };

        VBoxContainer col = AddFrame(Panel, _factionColor);
        AddTopRow(art, col, card, _factionColor);
        AddDescription(col, card.Description);
        AddRelicTray(col, card.Relic);
        _selectButton = AddSelectButton(col, card.Id, select);
    }

    /// <summary>The commander the card shows.</summary>
    public CommanderDefId Id { get; }

    /// <summary>The card, for the grid to hold.</summary>
    public PanelContainer Panel { get; }

    /// <summary>Lights the card and its button as the selected commander's, or unlights them.</summary>
    public void ShowSelected(bool selected)
    {
        Panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeAccentCardStyle(_factionColor, selected));
        _selectButton.Text = CommanderCardMapper.SelectText(selected);
        AstralUiKit.ApplySegmentedState(_selectButton, selected, AstralPalette.AccentBrass);
    }

    private static VBoxContainer AddFrame(PanelContainer panel, Color factionColor)
    {
        var cardRoot = new VBoxContainer();
        cardRoot.AddThemeConstantOverride("separation", 0);
        panel.AddChild(cardRoot);

        // Razor-thin 2px faction accent strip at the very top of the card
        cardRoot.AddChild(AstralUiKit.CreateAccentStrip(factionColor, 2.0f));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        cardRoot.AddChild(margin);

        var col = new VBoxContainer();
        col.AddThemeConstantOverride("separation", 7);
        margin.AddChild(col);
        return col;
    }

    private static void AddTopRow(ArtLibrary art, VBoxContainer col, CommanderCardModel card, Color factionColor)
    {
        // Top row: Matte Dark Portrait + Studio Typography Meta
        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 10);
        col.AddChild(topRow);
        AddPortrait(art, topRow, card.Identity);

        var headerInfo = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        headerInfo.AddThemeConstantOverride("separation", 2);
        topRow.AddChild(headerInfo);
        AddFactionAndName(headerInfo, card.Identity, factionColor);
        AddCommanderTitle(headerInfo, card.Identity.Title);
        AddStatLine(headerInfo, card.Stats);
    }

    private static void AddPortrait(ArtLibrary art, HBoxContainer topRow, CommanderIdentityModel identity)
    {
        var portraitFrame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(64.0f, 64.0f),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        portraitFrame.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
        topRow.AddChild(portraitFrame);
        portraitFrame.AddChild(PortraitFace(art, identity));
    }

    // The unit's portrait, or the commander's initials where the unit has none.
    private static Control PortraitFace(ArtLibrary art, CommanderIdentityModel identity)
    {
        Texture2D? portrait = art.GetUnitPortrait(identity.Unit);
        if (portrait is not null)
        {
            return new TextureRect
            {
                Texture = portrait,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
                MouseFilter = Control.MouseFilterEnum.Ignore
            };
        }

        var fallbackLbl = new Label
        {
            Text = identity.Initials,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(fallbackLbl, 26, AstralPalette.TextSecondary, bold: true);
        return fallbackLbl;
    }

    private static void AddFactionAndName(VBoxContainer headerInfo, CommanderIdentityModel identity, Color factionColor)
    {
        var factionLbl = new Label
        {
            Text = AstralPalette.FormatFactionLabel(identity.FactionTag),
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(
            factionLbl,
            fontSize: 9,
            color: factionColor.Lerp(AstralPalette.TextSecondary, 0.25f),
            bold: true,
            letterSpacing: 2);
        headerInfo.AddChild(factionLbl);

        var nameLbl = new Label
        {
            Text = identity.Name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, fontSize: 17, color: AstralPalette.TextPrimary, bold: true);
        headerInfo.AddChild(nameLbl);
    }

    private static void AddCommanderTitle(VBoxContainer headerInfo, string title)
    {
        var titleLbl = new Label
        {
            Text = title,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        titleLbl.AddThemeFontSizeOverride("font_size", 12);
        titleLbl.AddThemeColorOverride("font_color", AstralPalette.TextSecondary);
        if (ClientFonts.BodyMediumFont is { } bodyMedFont)
        {
            titleLbl.AddThemeFontOverride("font", bodyMedFont);
        }
        headerInfo.AddChild(titleLbl);
    }

    private static void AddStatLine(VBoxContainer headerInfo, CommanderStatsModel stats)
    {
        var statLineRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        statLineRow.AddThemeConstantOverride("separation", 0);
        headerInfo.AddChild(statLineRow);

        var baseStatsLbl = new Label
        {
            Text = stats.Base,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(baseStatsLbl, fontSize: 10, color: AstralPalette.TextMuted);
        statLineRow.AddChild(baseStatsLbl);

        if (stats.Cleared is { } cleared)
        {
            var clearedLbl = new Label
            {
                Text = cleared,
                MouseFilter = Control.MouseFilterEnum.Ignore
            };
            AstralUiKit.StyleMonoLabel(clearedLbl, fontSize: 10, color: AstralPalette.AccentBrass, bold: true);
            statLineRow.AddChild(clearedLbl);
        }
    }

    private static void AddDescription(VBoxContainer col, string description)
    {
        // Commander Description (GlossaryRichText for clickable keywords)
        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(description, fontSize: 12, baseColor: AstralPalette.TextPrimary);
        col.AddChild(descRich);
    }

    private static void AddRelicTray(VBoxContainer col, CommanderRelicModel relic)
    {
        // Inset Starting Relic Tray (GlossaryRichText for clickable keywords)
        var relicPanel = new PanelContainer { SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        relicPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle());
        col.AddChild(relicPanel);

        var relicMargin = new MarginContainer();
        relicMargin.AddThemeConstantOverride("margin_left", 10);
        relicMargin.AddThemeConstantOverride("margin_right", 10);
        relicMargin.AddThemeConstantOverride("margin_top", 6);
        relicMargin.AddThemeConstantOverride("margin_bottom", 6);
        relicPanel.AddChild(relicMargin);

        var relicCol = new VBoxContainer();
        relicCol.AddThemeConstantOverride("separation", 2);
        relicMargin.AddChild(relicCol);
        AddRelicText(relicCol, relic);
    }

    private static void AddRelicText(VBoxContainer relicCol, CommanderRelicModel relic)
    {
        var relicEyebrow = new Label
        {
            Text = "STARTING RELIC",
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleEyebrowLabel(relicEyebrow, AstralPalette.TextDim, fontSize: 9);
        relicCol.AddChild(relicEyebrow);

        var relicHdr = new Label
        {
            Text = relic.Name,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(relicHdr, fontSize: 12, color: AstralPalette.AccentBrass, bold: false);
        relicCol.AddChild(relicHdr);

        var relicBodyRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        relicBodyRich.SetGlossaryText(relic.Description, fontSize: 11, baseColor: AstralPalette.TextSecondary);
        relicCol.AddChild(relicBodyRich);
    }

    private static Button AddSelectButton(VBoxContainer col, CommanderDefId commander, Action<CommanderDefId> select)
    {
        // Dedicated bottom select button so GlossaryRichText links remain unobstructed
        Button selectBtn = AstralUiKit.CreateSecondaryButton(CommanderCardMapper.SelectText(selected: false), minHeight: 30, fontSize: 11);
        selectBtn.Pressed += () => select(commander);
        col.AddChild(selectBtn);
        return selectBtn;
    }
}
