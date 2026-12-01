using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// A cosmetic's card on its slot's shelf: its swatch, name and description, dimmed while it is locked, with EQUIP or
/// UNEQUIP once it is unlocked. The title screen's wardrobe card differs from it; the two are kept apart.
/// </summary>
internal static class WardrobeTrophyCard
{
    /// <summary>
    /// Adds <paramref name="trophy"/>'s card to <paramref name="grid"/>; its button calls <paramref name="dress"/> with
    /// what the slot should wear.
    /// </summary>
    public static void Add(GridContainer grid, WardrobeTrophyModel trophy, Action<CosmeticDefId?> dress)
    {
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(trophy);
        ArgumentNullException.ThrowIfNull(dress);
        bool unlocked = trophy.Wear != WardrobeWear.Locked;
        bool isEq = trophy.Wear == WardrobeWear.Worn;
        Color primary = AstralUiKit.ParseHexSafe(trophy.ColorHex, AstralUiKit.ForCosmeticRarity(trophy.Rarity));

        var card = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        card.Modulate = unlocked ? Colors.White : DeckViewerPalette.LockedTrophyTint;
        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                isEq ? AstralPalette.AccentBrass : unlocked ? primary : AstralPalette.Hairline,
                cornerRadius: 2,
                borderWidth: 1,
                shadowSize: isEq ? 10 : 4));
        grid.AddChild(card);

        HBoxContainer row = AddRow(card);
        AddFace(row, trophy, primary, unlocked);
        if (unlocked)
        {
            Button btn = isEq
                ? AstralUiKit.CreateSecondaryButton("UNEQUIP", minHeight: 32f, fontSize: 10)
                : AstralUiKit.CreatePrimaryButton("EQUIP", minHeight: 32f, fontSize: 10);
            btn.CustomMinimumSize = new Vector2(92f, 32f);
            btn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
            CosmeticDefId? request = trophy.Request;
            btn.Pressed += () => dress(request);
            row.AddChild(btn);
        }
    }

    private static HBoxContainer AddRow(PanelContainer card)
    {
        var cMargin = new MarginContainer();
        cMargin.AddThemeConstantOverride("margin_left", 12);
        cMargin.AddThemeConstantOverride("margin_right", 12);
        cMargin.AddThemeConstantOverride("margin_top", 10);
        cMargin.AddThemeConstantOverride("margin_bottom", 10);
        card.AddChild(cMargin);

        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 10);
        cMargin.AddChild(row);
        return row;
    }

    // The swatch of the cosmetic's color, beside its name and description.
    private static void AddFace(HBoxContainer row, WardrobeTrophyModel trophy, Color primary, bool unlocked)
    {
        var swatch = new ColorRect
        {
            Color = primary,
            CustomMinimumSize = new Vector2(8f, 44f),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        row.AddChild(swatch);

        var textCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        textCol.AddThemeConstantOverride("separation", 3);
        row.AddChild(textCol);

        var nameLbl = new Label { Text = trophy.Title };
        AstralUiKit.StyleDisplayLabel(nameLbl, 13, unlocked ? AstralPalette.TextPrimary : AstralPalette.TextMuted, bold: true);
        textCol.AddChild(nameLbl);

        var descLbl = new Label
        {
            Text = trophy.Description,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(descLbl, 11, unlocked ? AstralPalette.TextSecondary : AstralPalette.TextDim);
        textCol.AddChild(descLbl);
    }
}
