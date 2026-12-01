using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>The sanctum vault's boss relic dossiers under the vault's status line, or a tray saying the vault is depleted.</summary>
internal sealed class TransitionRelicVault
{
    private readonly ArtLibrary _art;
    private readonly Action<RelicDefId> _claim;
    private readonly Label _status;
    private readonly HBoxContainer _relicColumns;

    /// <summary>Builds the vault into <paramref name="rootCol"/>; a dossier's CLAIM RELIC button calls <paramref name="claim"/>.</summary>
    public TransitionRelicVault(ArtLibrary art, VBoxContainer rootCol, Action<RelicDefId> claim)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(rootCol);
        ArgumentNullException.ThrowIfNull(claim);
        _claim = claim;

        // Boss Relic Vault Dossiers
        var vaultSection = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        vaultSection.AddThemeConstantOverride("separation", 12);
        rootCol.AddChild(vaultSection);

        _status = new Label
        {
            Text = "SANCTUM ARMORY  ·  SELECT ONE BOSS RELIC",
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_status, 11, AstralPalette.TextSecondary, bold: true, letterSpacing: 2);
        vaultSection.AddChild(_status);

        _relicColumns = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        _relicColumns.AddThemeConstantOverride("separation", 16);
        vaultSection.AddChild(_relicColumns);
    }

    /// <summary>Shows <paramref name="vault"/>.</summary>
    public void Show(TransitionVaultModel vault)
    {
        ArgumentNullException.ThrowIfNull(vault);
        _status.Text = vault.Status;
        _status.AddThemeColorOverride("font_color", ActTransitionPalette.Of(vault.StatusTone));

        NodeChildren.Clear(_relicColumns);
        if (vault.Depleted)
        {
            _relicColumns.AddChild(BuildDepletedTray());
            return;
        }

        foreach (RelicDossierModel dossier in vault.Dossiers)
        {
            _relicColumns.AddChild(RelicDossierCard.Build(_art, dossier, _claim));
        }
    }

    private static PanelContainer BuildDepletedTray()
    {
        var emptyTray = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        emptyTray.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 20);
        margin.AddThemeConstantOverride("margin_right", 20);
        margin.AddThemeConstantOverride("margin_top", 18);
        margin.AddThemeConstantOverride("margin_bottom", 18);
        emptyTray.AddChild(margin);

        var emptyLabel = new Label
        {
            Text = "All Boss Relics in this Sanctum Vault have already been acquired.",
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleBodyLabel(emptyLabel, 14, AstralPalette.TextMuted);
        margin.AddChild(emptyLabel);
        return emptyTray;
    }
}
