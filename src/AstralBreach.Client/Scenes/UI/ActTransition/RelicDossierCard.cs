using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>
/// A boss relic's dossier in the sanctum vault: its emblem, rarity, name and description, and its claim button. An
/// offered dossier lights up under the pointer; the claimed one is marked CLAIMED; the rest dim once one is claimed.
/// </summary>
internal static class RelicDossierCard
{
    /// <summary>Builds <paramref name="relic"/>'s dossier, whose CLAIM RELIC button calls <paramref name="claim"/> with the relic's id.</summary>
    public static PanelContainer Build(ArtLibrary art, RelicDossierModel relic, Action<RelicDefId> claim)
    {
        ArgumentNullException.ThrowIfNull(relic);
        ArgumentNullException.ThrowIfNull(claim);
        bool claimed = relic.State == RelicDossierState.Claimed;
        bool dimmed = relic.State == RelicDossierState.Unavailable;

        StyleBoxFlat normalStyle = AstralUiKit.MakeTacticalPanel(
            claimed ? AstralPalette.SurfaceElevated : ActTransitionPalette.DossierFill,
            claimed ? AstralPalette.AccentBrass : AstralPalette.HairlineStrong,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: dimmed ? 4 : 14);

        var dossier = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(280f, 224f),
            MouseFilter = Control.MouseFilterEnum.Pass,
            Modulate = dimmed ? ActTransitionPalette.DimmedTint : Colors.White
        };
        dossier.AddThemeStyleboxOverride("panel", normalStyle);

        if (relic.State == RelicDossierState.Offered)
        {
            LightUnderPointer(dossier, normalStyle);
        }

        VBoxContainer col = AddShell(dossier, dimmed);
        AddHeaderRow(art, col, relic, claimed);
        AddNameAndDescription(col, relic);
        col.AddChild(BuildClaimButton(relic, claim));
        return dossier;
    }

    // An offered dossier lights up while the pointer is over it.
    private static void LightUnderPointer(PanelContainer dossier, StyleBoxFlat normalStyle)
    {
        StyleBoxFlat hoverStyle = AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceElevated,
            AstralPalette.AccentBrass,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 16);
        dossier.MouseEntered += () => dossier.AddThemeStyleboxOverride("panel", hoverStyle);
        dossier.MouseExited += () => dossier.AddThemeStyleboxOverride("panel", normalStyle);
    }

    private static VBoxContainer AddShell(PanelContainer dossier, bool dimmed)
    {
        var shell = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        shell.AddThemeConstantOverride("separation", 0);
        dossier.AddChild(shell);

        // Crisp 2px top brass bar
        Color topBarColor = dimmed ? AstralPalette.HairlineStrong : AstralPalette.AccentBrass;
        shell.AddChild(AstralUiKit.CreateAccentStrip(topBarColor, 2.0f));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        margin.AddThemeConstantOverride("margin_left", 18);
        margin.AddThemeConstantOverride("margin_right", 18);
        margin.AddThemeConstantOverride("margin_top", 14);
        margin.AddThemeConstantOverride("margin_bottom", 14);
        shell.AddChild(margin);

        var col = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        col.AddThemeConstantOverride("separation", 10);
        margin.AddChild(col);
        return col;
    }

    private static void AddHeaderRow(ArtLibrary art, VBoxContainer col, RelicDossierModel relic, bool claimed)
    {
        var headerRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        headerRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(headerRow);
        headerRow.AddChild(CardBannerBuilder.CreateEmblemBadge(art.GetCardArt(relic.ArtKind), AstralPalette.AccentBrass, 34f));
        var rarityLbl = new Label { Text = relic.RarityLabel, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, VerticalAlignment = VerticalAlignment.Center, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(rarityLbl, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        headerRow.AddChild(rarityLbl);

        if (claimed)
        {
            var claimedLbl = new Label
            {
                Text = "CLAIMED",
                MouseFilter = Control.MouseFilterEnum.Ignore
            };
            AstralUiKit.StyleMonoLabel(claimedLbl, 10, AstralPalette.HpGreen, bold: true, letterSpacing: 1);
            headerRow.AddChild(claimedLbl);
        }
    }

    private static void AddNameAndDescription(VBoxContainer col, RelicDossierModel relic)
    {
        var nameLabel = new Label
        {
            Text = relic.Name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(nameLabel, 18, AstralPalette.TextPrimary, bold: true);
        col.AddChild(nameLabel);

        var descText = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        descText.SetGlossaryText(relic.Description, fontSize: 13, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descText);
    }

    private static Button BuildClaimButton(RelicDossierModel relic, Action<RelicDefId> claim)
    {
        Button claimBtn;
        if (relic.State == RelicDossierState.Claimed)
        {
            claimBtn = AstralUiKit.CreateSecondaryButton("RELIC CLAIMED", minHeight: 38f, fontSize: 12);
            claimBtn.Disabled = true;
        }
        else if (relic.State == RelicDossierState.Unavailable)
        {
            claimBtn = AstralUiKit.CreateGhostButton("UNAVAILABLE", minHeight: 38f, fontSize: 11);
            claimBtn.Disabled = true;
        }
        else
        {
            claimBtn = AstralUiKit.CreatePrimaryButton("CLAIM RELIC", minHeight: 38f, fontSize: 12);
            RelicDefId capturedId = relic.Id;
            claimBtn.Pressed += () => claim(capturedId);
        }

        return claimBtn;
    }
}
