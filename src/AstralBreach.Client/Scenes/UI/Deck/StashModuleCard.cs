using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>A module's card in the stash: its rarity, name, description and stats, and the button that arms or disarms it.</summary>
internal static class StashModuleCard
{
    /// <summary>Builds <paramref name="module"/>'s card, whose button calls <paramref name="toggle"/> with the module.</summary>
    public static PanelContainer Build(StashModuleModel module, Action<StashPick> toggle)
    {
        ArgumentNullException.ThrowIfNull(module);
        ArgumentNullException.ThrowIfNull(toggle);
        Color rarityColor = AstralUiKit.ForItemRarity(module.Rarity);
        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0f, 126f)
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                module.Armed ? AstralPalette.AccentBrass : AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 8));

        var shell = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        shell.AddThemeConstantOverride("separation", 0);
        panel.AddChild(shell);
        shell.AddChild(AstralUiKit.CreateAccentStrip(module.Armed ? AstralPalette.AccentBrass : rarityColor, 2.0f));

        VBoxContainer col = AddColumn(shell);
        AddTopRow(col, module, rarityColor);
        AddDetails(col, module);

        Button actionBtn = module.Armed
            ? AstralUiKit.CreatePrimaryButton("SELECTED — CLICK TO CANCEL", minHeight: 30f, fontSize: 11)
            : AstralUiKit.CreateSecondaryButton("SELECT TO EQUIP", minHeight: 30f, fontSize: 11);
        StashPick pick = module.Pick;
        actionBtn.Pressed += () => toggle(pick);
        col.AddChild(actionBtn);
        return panel;
    }

    private static VBoxContainer AddColumn(VBoxContainer shell)
    {
        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        shell.AddChild(margin);

        var col = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        col.AddThemeConstantOverride("separation", 6);
        margin.AddChild(col);
        return col;
    }

    // The rarity's badge, with ARMED at its end while the module is armed.
    private static void AddTopRow(VBoxContainer col, StashModuleModel module, Color rarityColor)
    {
        var topRow = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        topRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(topRow);

        var rarityLbl = new Label
        {
            Text = module.RarityBadge,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        AstralUiKit.StyleMonoLabel(rarityLbl, 10, rarityColor, bold: true, letterSpacing: 1);
        topRow.AddChild(rarityLbl);

        if (module.Armed)
        {
            var armedLbl = new Label { Text = "ARMED" };
            AstralUiKit.StyleMonoLabel(armedLbl, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
            topRow.AddChild(armedLbl);
        }
    }

    private static void AddDetails(VBoxContainer col, StashModuleModel module)
    {
        var nameLbl = new Label
        {
            Text = module.Name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        col.AddChild(nameLbl);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(
            module.Description,
            fontSize: 12,
            baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        if (module.Stats is { } stats)
        {
            var statsLbl = new Label
            {
                Text = stats,
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            AstralUiKit.StyleMonoLabel(statsLbl, 10, AstralPalette.TextMuted);
            col.AddChild(statsLbl);
        }
    }
}
