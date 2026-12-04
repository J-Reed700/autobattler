using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// A cosmetic's card on its slot's shelf: its swatch, name and description, dimmed while it is locked, with EQUIP or
/// UNEQUIP once it is unlocked.
/// </summary>
internal static class CosmeticCard
{
    // Greys and fades a locked cosmetic's card.
    private static readonly Color LockedTint = new(0.68f, 0.70f, 0.76f, 0.72f);

    /// <summary>
    /// Adds <paramref name="cosmetic"/>'s card to <paramref name="grid"/>; its button calls <paramref name="dress"/> with
    /// what the slot should wear.
    /// </summary>
    public static void Add(GridContainer grid, CosmeticCardModel cosmetic, Action<CosmeticDefId?> dress)
    {
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(cosmetic);
        ArgumentNullException.ThrowIfNull(dress);
        bool unlocked = cosmetic.Wear != WardrobeWear.Locked;
        bool isWorn = cosmetic.Wear == WardrobeWear.Worn;
        Color primary = AstralUiKit.ParseHexSafe(cosmetic.ColorHex, AstralUiKit.ForCosmeticRarity(cosmetic.Rarity));

        var card = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        card.Modulate = unlocked ? Colors.White : LockedTint;
        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                isWorn ? AstralPalette.AccentBrass : unlocked ? primary : AstralPalette.Hairline,
                cornerRadius: 2,
                borderWidth: 1,
                shadowSize: isWorn ? 10 : 4));
        grid.AddChild(card);

        HBoxContainer row = AddRow(card);
        AddFace(row, cosmetic, primary, unlocked);
        if (unlocked)
        {
            row.AddChild(CreateButton(isWorn, cosmetic.Request, dress));
        }
    }

    private static Button CreateButton(bool isWorn, CosmeticDefId? request, Action<CosmeticDefId?> dress)
    {
        Button button = isWorn
            ? AstralUiKit.CreateSecondaryButton("UNEQUIP", minHeight: 32f, fontSize: 10)
            : AstralUiKit.CreatePrimaryButton("EQUIP", minHeight: 32f, fontSize: 10);
        button.CustomMinimumSize = new Vector2(92f, 32f);
        button.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        button.Pressed += () => dress(request);
        return button;
    }

    private static HBoxContainer AddRow(PanelContainer card)
    {
        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        card.AddChild(margin);

        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 10);
        margin.AddChild(row);
        return row;
    }

    // The swatch of the cosmetic's color, beside its name and description.
    private static void AddFace(HBoxContainer row, CosmeticCardModel cosmetic, Color primary, bool unlocked)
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

        var nameLbl = new Label { Text = cosmetic.Title };
        AstralUiKit.StyleDisplayLabel(nameLbl, 13, unlocked ? AstralPalette.TextPrimary : AstralPalette.TextMuted, bold: true);
        textCol.AddChild(nameLbl);

        var descLbl = new Label
        {
            Text = cosmetic.Description,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(descLbl, 11, unlocked ? AstralPalette.TextSecondary : AstralPalette.TextDim);
        textCol.AddChild(descLbl);
    }
}
