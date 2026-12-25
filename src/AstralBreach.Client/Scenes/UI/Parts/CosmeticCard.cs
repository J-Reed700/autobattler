using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// A cosmetic's card on its slot's shelf: its dual-tone shader medallion badge, set tag, name and description,
/// dimmed while locked, with hover try-on callbacks and EQUIP or UNEQUIP once unlocked.
/// </summary>
internal static class CosmeticCard
{
    // Greys and fades a locked cosmetic's card.
    private static readonly Color LockedTint = AstralPalette.CosmeticLockedTint;

    /// <summary>
    /// Adds <paramref name="cosmetic"/>'s card to <paramref name="grid"/>; its button calls <paramref name="dress"/> with
    /// what the slot should wear, and pointer hover calls <paramref name="onHover"/>.
    /// </summary>
    public static void Add(
        GridContainer grid,
        CosmeticCardModel cosmetic,
        Action<CosmeticDefId?> dress,
        Action<CosmeticDefId, bool> onHover)
    {
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(cosmetic);
        ArgumentNullException.ThrowIfNull(dress);
        ArgumentNullException.ThrowIfNull(onHover);
        bool unlocked = cosmetic.Wear != WardrobeWear.Locked;
        bool isWorn = cosmetic.Wear == WardrobeWear.Worn;

        var card = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        card.Modulate = unlocked ? Colors.White : LockedTint;
        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                isWorn ? AstralPalette.AccentBrass : unlocked ? cosmetic.Look.PrimaryColor : AstralPalette.Hairline,
                cornerRadius: 2,
                borderWidth: 1,
                shadowSize: isWorn ? 10 : 4));
        grid.AddChild(card);

        HBoxContainer row = AddRow(card);
        AddFace(row, cosmetic, unlocked, isWorn);
        WireHover(card, cosmetic.Id, onHover);
        if (unlocked)
        {
            Button btn = CreateButton(isWorn, cosmetic.Request, dress);
            btn.MouseEntered += () => onHover(cosmetic.Id, true);
            btn.MouseExited += () => LeaveIfOutside(card, cosmetic.Id, onHover);
            row.AddChild(btn);
        }
    }

    private static void WireHover(PanelContainer card, CosmeticDefId id, Action<CosmeticDefId, bool> onHover)
    {
        card.MouseEntered += () => onHover(id, true);
        card.MouseExited += () => LeaveIfOutside(card, id, onHover);
    }

    private static void LeaveIfOutside(PanelContainer card, CosmeticDefId id, Action<CosmeticDefId, bool> onHover)
    {
        if (!card.GetGlobalRect().HasPoint(card.GetGlobalMousePosition()))
        {
            onHover(id, false);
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
        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 10);
        margin.AddThemeConstantOverride("margin_right", 10);
        margin.AddThemeConstantOverride("margin_top", 9);
        margin.AddThemeConstantOverride("margin_bottom", 9);
        card.AddChild(margin);

        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 10);
        margin.AddChild(row);
        return row;
    }

    private static void AddFace(HBoxContainer row, CosmeticCardModel cosmetic, bool unlocked, bool isWorn)
    {
        CosmeticCardLook look = cosmetic.Look;
        row.AddChild(CosmeticVisualBadge.Build(
            new CosmeticBadgeSpec(
                look.Slot,
                look.Style,
                look.PrimaryColor,
                look.SecondaryColor,
                look.Rarity,
                unlocked,
                isWorn),
            size: 38.0f));

        var textCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Ignore };
        textCol.AddThemeConstantOverride("separation", 2);
        row.AddChild(textCol);

        AddTagRow(textCol, cosmetic.Copy.SetLabel, CosmeticColor.ForSet(look.SetId), cosmetic.IsNew);

        var nameLbl = new Label { Text = cosmetic.Copy.Title, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleDisplayLabel(nameLbl, 13, unlocked ? AstralPalette.TextPrimary : AstralPalette.TextMuted, bold: true);
        textCol.AddChild(nameLbl);

        var descLbl = new Label
        {
            Text = cosmetic.Copy.Description,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleBodyLabel(descLbl, 11, unlocked ? AstralPalette.TextSecondary : AstralPalette.TextDim);
        textCol.AddChild(descLbl);
    }

    private static void AddTagRow(VBoxContainer textCol, string setLabel, Color setColor, bool isNew)
    {
        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 6);
        textCol.AddChild(row);

        var setLbl = new Label { Text = setLabel, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(setLbl, 9, setColor, bold: true, letterSpacing: 1);
        row.AddChild(setLbl);

        if (isNew)
        {
            var newLbl = new Label { Text = CosmeticText.NewMarker, MouseFilter = Control.MouseFilterEnum.Ignore };
            AstralUiKit.StyleMonoLabel(newLbl, 9, AstralPalette.TierApexGold, bold: true, letterSpacing: 1);
            row.AddChild(newLbl);
        }
    }
}
