using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>
/// The vault's dossier: a scrolling, centered panel under a brass strip, holding the vault's heading and the row its three
/// columns stand in.
/// </summary>
internal static class VaultDossier
{
    /// <summary>Adds the dossier to <paramref name="outerCol"/> and returns the row the columns stand in.</summary>
    public static HBoxContainer Create(VBoxContainer outerCol)
    {
        ArgumentNullException.ThrowIfNull(outerCol);
        VBoxContainer rootCol = AddPanel(AddCenter(outerCol));
        AddHeading(rootCol);

        var columnsRow = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        columnsRow.AddThemeConstantOverride("separation", 16);
        rootCol.AddChild(columnsRow);
        return columnsRow;
    }

    // The scroll the dossier sits in, padded, and the container that centers it.
    private static CenterContainer AddCenter(VBoxContainer outerCol)
    {
        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        outerCol.AddChild(scroll);

        var centerMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        centerMargin.AddThemeConstantOverride("margin_left", 40);
        centerMargin.AddThemeConstantOverride("margin_right", 40);
        centerMargin.AddThemeConstantOverride("margin_top", 28);
        centerMargin.AddThemeConstantOverride("margin_bottom", 32);
        scroll.AddChild(centerMargin);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        centerMargin.AddChild(center);
        return center;
    }

    // The panel, its brass strip and its padding, and the column the heading and columns stack in.
    private static VBoxContainer AddPanel(CenterContainer center)
    {
        var dossierPanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(980f, 0f)
        };
        dossierPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(ReliquaryVaultPalette.DossierFill, AstralPalette.HairlineStrong, 3, 1, 18));
        center.AddChild(dossierPanel);

        var shellCol = new VBoxContainer();
        shellCol.AddThemeConstantOverride("separation", 0);
        dossierPanel.AddChild(shellCol);

        shellCol.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2f));

        var innerMargin = new MarginContainer();
        innerMargin.AddThemeConstantOverride("margin_left", 28);
        innerMargin.AddThemeConstantOverride("margin_right", 28);
        innerMargin.AddThemeConstantOverride("margin_top", 24);
        innerMargin.AddThemeConstantOverride("margin_bottom", 28);
        shellCol.AddChild(innerMargin);

        var rootCol = new VBoxContainer();
        rootCol.AddThemeConstantOverride("separation", 16);
        innerMargin.AddChild(rootCol);
        return rootCol;
    }

    private static void AddHeading(VBoxContainer rootCol)
    {
        var eyebrowLbl = new Label { Text = "MID-ACT RELIQUARY CACHE" };
        AstralUiKit.StyleEyebrowLabel(eyebrowLbl, AstralPalette.AccentBrass, 10);
        rootCol.AddChild(eyebrowLbl);

        var titleLbl = new Label
        {
            Text = "RELIQUARY VAULT",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(titleLbl, 26, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        rootCol.AddChild(titleLbl);

        var subtitleLbl = new Label
        {
            Text = "Sealed pre-Breach vault unlocked. Choose ONE spoil to secure before advancing.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(subtitleLbl, 14, AstralPalette.TextSecondary);
        rootCol.AddChild(subtitleLbl);

        rootCol.AddChild(new HSeparator());
    }
}
