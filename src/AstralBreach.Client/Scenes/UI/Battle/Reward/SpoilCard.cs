using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Reward;

/// <summary>
/// Builds a major spoil's card: its emblem, its kind and rarity over its name and description, and its claim button.
/// A claimed spoil's card is edged in brass, and a forfeited spoil's card is greyed out, flat and dim.
/// </summary>
internal static class SpoilCard
{
    /// <summary>
    /// Builds the card <paramref name="model"/> describes, in its rarity's <paramref name="rarityColor"/>, whose claim
    /// button calls <paramref name="onClaim"/>. The card is not added anywhere.
    /// </summary>
    public static PanelContainer Build(ArtLibrary art, SpoilCardModel model, Color rarityColor, Action onClaim)
    {
        bool forfeited = model.State == SpoilState.Forfeited;
        var panel = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            Modulate = forfeited ? BattleScreenPalette.ForfeitedSpoil : Colors.White
        };
        Frame(panel, model);

        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        panel.AddChild(margin);

        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        row.AddThemeConstantOverride("separation", 14);
        margin.AddChild(row);

        string artKey = CardArtResolver.ResolveSpoilKey(model.Eyebrow, model.Title, model.Description);
        row.AddChild(CardBannerBuilder.CreateEmblemBadge(art.GetCardArt(artKey), rarityColor, size: 44f));
        AddInfo(row, model, rarityColor);
        row.AddChild(ClaimButton(model, onClaim));
        return panel;
    }

    // The card lifts under the pointer while the spoil is open.
    private static void Frame(PanelContainer panel, SpoilCardModel model)
    {
        StyleBoxFlat normal = AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceElevated,
            model.State == SpoilState.Claimed ? AstralPalette.AccentBrass : AstralPalette.Hairline,
            3,
            1,
            model.State == SpoilState.Forfeited ? 0 : 8);
        var hover = (StyleBoxFlat)normal.Duplicate();
        hover.BorderColor = AstralPalette.HairlineStrong;
        hover.BgColor = AstralPalette.SurfaceHover;

        panel.AddThemeStyleboxOverride("panel", normal);
        if (!model.IsLocked)
        {
            panel.MouseEntered += () => panel.AddThemeStyleboxOverride("panel", hover);
            panel.MouseExited += () => panel.AddThemeStyleboxOverride("panel", normal);
        }
    }

    private static void AddInfo(HBoxContainer row, SpoilCardModel model, Color rarityColor)
    {
        var info = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        info.AddThemeConstantOverride("separation", 4);
        row.AddChild(info);

        var tags = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        tags.AddThemeConstantOverride("separation", 8);
        info.AddChild(tags);

        var eyebrow = new Label { Text = model.Eyebrow, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(eyebrow, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        tags.AddChild(eyebrow);

        tags.AddChild(AstralUiKit.CreateBadge(model.RarityText, rarityColor, 9));

        var name = new Label { Text = model.Title, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleDisplayLabel(name, 14, AstralPalette.TextPrimary, bold: false, letterSpacing: 0);
        info.AddChild(name);

        var description = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        description.SetGlossaryText(model.Description, 11, AstralPalette.TextSecondary);
        info.AddChild(description);
    }

    private static Button ClaimButton(SpoilCardModel model, Action onClaim)
    {
        Button button = model.IsLocked
            ? AstralUiKit.CreateSecondaryButton(model.ButtonText, minHeight: 38f, fontSize: 11)
            : AstralUiKit.CreatePrimaryButton(model.ButtonText, minHeight: 38f, fontSize: 12);
        button.CustomMinimumSize = new Vector2(148, 38);
        button.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        button.Disabled = model.IsLocked;
        button.Pressed += onClaim;
        return button;
    }
}
