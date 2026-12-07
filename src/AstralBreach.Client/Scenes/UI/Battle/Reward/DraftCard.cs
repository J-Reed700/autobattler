using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Reward;

/// <summary>
/// Builds a card on offer in the reward's draft, under an accent strip in its type's color: its cost, type and rarity,
/// its art, its name and description, and the button that adds it to the deck. Once the player has drafted a card,
/// every offer is dimmed and its button disabled.
/// </summary>
internal static class DraftCard
{
    /// <summary>
    /// Adds the card <paramref name="card"/> describes to <paramref name="row"/>, then builds it there; its button calls
    /// <paramref name="onPick"/> unless the player has <paramref name="drafted"/> a card.
    /// </summary>
    public static void AddTo(ArtLibrary art, HBoxContainer row, DraftCardModel card, bool drafted, Action onPick)
    {
        Color typeColor = AstralPalette.ForCardType(card.Definition.Play.CardType);
        var panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(236, 224),
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        Frame(panel, drafted);
        row.AddChild(panel);

        var outer = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        outer.AddThemeConstantOverride("separation", 0);
        panel.AddChild(outer);

        outer.AddChild(AstralUiKit.CreateAccentStrip(typeColor, thickness: 2.0f));

        VBoxContainer column = AddColumn(outer);
        AddBadges(column, card, typeColor);

        // Full-bleed banner artwork for every reward card (Units, Orders & Augments)
        Texture2D banner = art.ResolveCardArtwork(
            card.Definition.Play.CardType,
            card.Definition.Play.DeployUnitDefId,
            null,
            card.Definition.Name,
            card.Definition.Description,
            card.StartingStage);
        column.AddChild(CardBannerBuilder.CreateArtBanner(banner, typeColor, 60f, drafted ? BannerBrightness.Dimmed : BannerBrightness.Lit, AstralPalette.SurfaceElevated));

        AddText(column, card);
        column.AddChild(PickButton(drafted, onPick));
    }

    // The card lifts under the pointer until a card is drafted.
    private static void Frame(PanelContainer panel, bool drafted)
    {
        StyleBoxFlat normal = AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceElevated,
            AstralPalette.Hairline,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 8);
        normal.ContentMarginLeft = 1.0f;
        normal.ContentMarginRight = 1.0f;
        normal.ContentMarginTop = 1.0f;
        normal.ContentMarginBottom = 1.0f;
        var hover = (StyleBoxFlat)normal.Duplicate();
        hover.BorderColor = AstralPalette.HairlineStrong;
        panel.AddThemeStyleboxOverride("panel", normal);
        panel.MouseEntered += () =>
        {
            if (!drafted)
            {
                panel.AddThemeStyleboxOverride("panel", hover);
            }
        };
        panel.MouseExited += () => panel.AddThemeStyleboxOverride("panel", normal);
    }

    private static VBoxContainer AddColumn(VBoxContainer outer)
    {
        var margin = new MarginContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        outer.AddChild(margin);

        var column = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        column.AddThemeConstantOverride("separation", 6);
        margin.AddChild(column);
        return column;
    }

    // The cost square, then the type and rarity pushed to the right.
    private static void AddBadges(VBoxContainer column, DraftCardModel card, Color typeColor)
    {
        var badges = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        badges.AddThemeConstantOverride("separation", 6);
        column.AddChild(badges);

        AddCost(badges, card.CostText);

        badges.AddChild(new Control { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Ignore });

        var type = new Label
        {
            Text = card.TypeText,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(
            type,
            9,
            card.IsHero ? AstralPalette.AccentBrass : BattleScreenPalette.DraftTypeLine(typeColor),
            bold: true,
            letterSpacing: 1);
        badges.AddChild(type);
    }

    private static void AddCost(HBoxContainer badges, string costText)
    {
        var box = new PanelContainer
        {
            CustomMinimumSize = new Vector2(22, 22),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        StyleBoxFlat style = AstralUiKit.MakeTacticalPanel(AstralPalette.AccentBrass, AstralPalette.AccentBrass, 2, 0, 0);
        style.ContentMarginLeft = 2.0f;
        style.ContentMarginRight = 2.0f;
        style.ContentMarginTop = 0.0f;
        style.ContentMarginBottom = 0.0f;
        box.AddThemeStyleboxOverride("panel", style);
        badges.AddChild(box);

        var cost = new Label
        {
            Text = costText,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(cost, 12, AstralPalette.TextOnBrass, bold: true);
        box.AddChild(cost);
    }

    private static void AddText(VBoxContainer column, DraftCardModel card)
    {
        var name = new Label
        {
            Text = card.Name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(
            name,
            14,
            card.IsUpgraded ? AstralPalette.AccentBrassBright : AstralPalette.TextPrimary,
            bold: card.IsUpgraded,
            letterSpacing: 0);
        column.AddChild(name);

        // Clickable glossary description
        var description = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        description.SetGlossaryText(card.Definition.Description, 11, AstralPalette.TextSecondary);
        column.AddChild(description);
    }

    private static Button PickButton(bool drafted, Action onPick)
    {
        Button button = drafted
            ? AstralUiKit.CreateSecondaryButton("DRAFTED", minHeight: 34f, fontSize: 11)
            : AstralUiKit.CreatePrimaryButton("ADD TO DECK", minHeight: 34f, fontSize: 12);
        button.Disabled = drafted;
        button.Pressed += onPick;
        return button;
    }
}
