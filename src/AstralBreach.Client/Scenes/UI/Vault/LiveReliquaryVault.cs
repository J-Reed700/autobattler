using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>
/// The reliquary vault's built scene: its backdrop, the run's top bar, and the dossier whose three columns offer the
/// vault's spoils. It shows what the vault's state holds, and forwards the player's claim as the vault's signals.
/// </summary>
internal sealed class LiveReliquaryVault
{
    private readonly ReliquaryVaultState _state;
    private readonly ReliquaryVaultSignals _signals;
    private readonly RunTopBar _topBar;
    private readonly HBoxContainer _columnsRow;

    /// <summary>Builds the vault's scene into <paramref name="vault"/>.</summary>
    public LiveReliquaryVault(Control vault, ReliquaryVaultState state, ReliquaryVaultSignals signals)
    {
        ArgumentNullException.ThrowIfNull(vault);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(signals);
        _state = state;
        _signals = signals;
        VBoxContainer outerCol = AddBackdropAndColumn(vault);

        _topBar = new RunTopBar("RELIQUARY VAULT");
        outerCol.AddChild(_topBar.Panel);

        _columnsRow = VaultDossier.Create(outerCol);
    }

    /// <summary>Shows what the state holds.</summary>
    public void Show()
    {
        ReliquaryVaultModel vault = _state.Shown;
        _topBar.Show(_state.Run);

        NodeChildren.Clear(_columnsRow);
        _columnsRow.AddChild(vault.Gear is null
            ? VaultColumns.Closed(VaultClosedColumns.Gear)
            : VaultColumns.Gear(vault.Gear, _signals.ClaimItem));
        _columnsRow.AddChild(vault.Relic is null
            ? VaultColumns.Closed(VaultClosedColumns.Relic)
            : VaultColumns.Relic(vault.Relic, _signals.ClaimRelic));
        _columnsRow.AddChild(vault.Cache is null
            ? VaultColumns.Closed(VaultClosedColumns.Cache(vault.CacheEyebrow))
            : VaultColumns.Cache(vault.CacheEyebrow, vault.Cache, _signals.ClaimSalvageCache));
    }

    // The screen's backdrop, and over it the column the top bar and the dossier stack in.
    private static VBoxContainer AddBackdropAndColumn(Control vault)
    {
        vault.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        vault.MouseFilter = Control.MouseFilterEnum.Stop;

        Control backdrop = AstralUiKit.CreateBackdropLayer(
            "bg_anomaly_shrine",
            AstralPalette.VoidBg,
            scrimAlpha: 0.42f);
        vault.AddChild(backdrop);

        var outerCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        outerCol.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        outerCol.AddThemeConstantOverride("separation", 0);
        vault.AddChild(outerCol);
        return outerCol;
    }
}
