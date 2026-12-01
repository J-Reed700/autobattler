using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// A cosmetic's card in the hero wardrobe: its color's swatch, name and rarity, what it is, and EQUIP or UNEQUIP once
/// it's unlocked; a locked one is dimmed and says where it drops. A drifted copy of the deck viewer's wardrobe card,
/// kept apart on purpose: the two have diverged, and unifying them is its own change.
/// </summary>
internal static class WardrobeCosmeticCard
{
    /// <summary>Adds <paramref name="cosmetic"/>'s card to its slot's <paramref name="grid"/>; its button calls <paramref name="dress"/>.</summary>
    public static void AddTo(GridContainer grid, WardrobeCosmeticModel cosmetic, Action<CosmeticSlot, CosmeticDefId?> dress)
    {
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(cosmetic);
        bool unlocked = cosmetic.Wear != WardrobeWear.Locked;
        bool isEq = cosmetic.Wear == WardrobeWear.Worn;
        Color primary = AstralUiKit.ParseHexSafe(cosmetic.PrimaryColorHex, AstralUiKit.ForCosmeticRarity(cosmetic.Rarity));

        var card = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        card.Modulate = unlocked ? Colors.White : TitlePalette.LockedTrophyTint;
        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                isEq ? AstralPalette.AccentBrass : unlocked ? primary : AstralPalette.Hairline,
                cornerRadius: 2,
                borderWidth: 1,
                shadowSize: isEq ? 8 : 3));
        grid.AddChild(card);

        HBoxContainer r = AddRow(card);
        r.AddChild(new ColorRect { Color = primary, CustomMinimumSize = new Vector2(6f, 36f), SizeFlagsVertical = Control.SizeFlags.ExpandFill });
        AddText(r, cosmetic, unlocked);
        if (unlocked)
        {
            r.AddChild(CreateButton(cosmetic, isEq, dress));
        }
    }

    private static HBoxContainer AddRow(PanelContainer card)
    {
        var m = new MarginContainer();
        m.AddThemeConstantOverride("margin_left", 10);
        m.AddThemeConstantOverride("margin_right", 10);
        m.AddThemeConstantOverride("margin_top", 8);
        m.AddThemeConstantOverride("margin_bottom", 8);
        card.AddChild(m);

        var r = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        r.AddThemeConstantOverride("separation", 10);
        m.AddChild(r);
        return r;
    }

    private static void AddText(HBoxContainer r, WardrobeCosmeticModel cosmetic, bool unlocked)
    {
        var col = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        col.AddThemeConstantOverride("separation", 2);
        r.AddChild(col);

        var nl = new Label { Text = cosmetic.Name };
        AstralUiKit.StyleDisplayLabel(nl, 12, unlocked ? AstralPalette.TextPrimary : AstralPalette.TextMuted, bold: true);
        col.AddChild(nl);

        var dl = new Label
        {
            Text = cosmetic.Text,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(dl, 10, unlocked ? AstralPalette.TextSecondary : AstralPalette.TextDim);
        col.AddChild(dl);
    }

    private static Button CreateButton(WardrobeCosmeticModel cosmetic, bool isEq, Action<CosmeticSlot, CosmeticDefId?> dress)
    {
        Button b = isEq
            ? AstralUiKit.CreateSecondaryButton("UNEQUIP", minHeight: 28f, fontSize: 10)
            : AstralUiKit.CreatePrimaryButton("EQUIP", minHeight: 28f, fontSize: 10);
        b.CustomMinimumSize = new Vector2(80f, 28f);
        b.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        CosmeticSlot slot = cosmetic.Slot;
        CosmeticDefId? request = cosmetic.Request;
        b.Pressed += () => dress(slot, request);
        return b;
    }
}
