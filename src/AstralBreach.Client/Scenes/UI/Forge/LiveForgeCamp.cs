using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// The forge's built scene: its backdrop and panel, the header's readouts, and the four operations' pages under their
/// tabs. It shows what the forge's state holds, and turns the player's picks into the state's selection and the
/// forge's signals.
/// </summary>
internal sealed class LiveForgeCamp
{
    private readonly ForgeViewState _state;
    private readonly ForgeCampSignals _signals;
    private readonly ForgeCampHeader _header;
    private readonly Button _restTab;
    private readonly Button _ascendTab;
    private readonly ForgeRestPage _rest;
    private readonly ForgeUpgradePage _upgrade;
    private readonly ForgeEnchantPage _enchant;
    private readonly ForgeAscendPage _ascend;

    /// <summary>Builds the forge's scene into <paramref name="forge"/>, on the rest tab.</summary>
    public LiveForgeCamp(ArtLibrary art, Control forge, ForgeViewState state, ForgeCampSignals signals)
    {
        ArgumentNullException.ThrowIfNull(forge);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(signals);
        _state = state;
        _signals = signals;
        forge.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        forge.MouseFilter = Control.MouseFilterEnum.Stop;

        Control backdrop = AstralUiKit.CreateBackdropLayer(
            art,
            "bg_forge_camp",
            AstralPalette.VoidBg,
            scrimAlpha: 0.42f);
        forge.AddChild(backdrop);

        var panel = new HeaderedScreenPanel(horizontalMargin: 28, verticalMargin: 18, fill: ForgeCampPalette.PanelFill);
        forge.AddChild(panel.Root);

        var tabs = new SegmentedTabs<ForgeTab>();
        _header = new ForgeCampHeader(art, panel.HeaderRow);
        var frame = new ForgeCampFrame(panel.Column, tabs);
        _restTab = frame.RestTab;
        _ascendTab = frame.AscendTab;
        _rest = new ForgeRestPage(art, frame.Workspace, tabs, signals.Rest);
        _upgrade = new ForgeUpgradePage(art, frame.Workspace, tabs, PickUpgradeCard, ApplyUpgrade);
        _enchant = new ForgeEnchantPage(art, frame.Workspace, tabs, PickEnchantCard, PickEnchantment, ApplyEnchant);
        _ascend = new ForgeAscendPage(
            art,
            frame.Workspace,
            tabs,
            new ForgeAscendCallbacks(PickAscendTribute, PickAscendTarget, PickAscendSacrifice, ApplyAscend));
        tabs.Select(ForgeTab.Rest);
    }

    /// <summary>Shows what the state holds, with its picks.</summary>
    public void Show()
    {
        ForgeCampModel forge = _state.Shown;
        _header.Show(forge.Header);

        // 1. Rest Tab
        _restTab.TooltipText = forge.Rest.Tooltip;
        _rest.Show(forge.Rest);

        // 2. Upgrade Tab
        _upgrade.Show(forge.UpgradeTiles);
        ShowUpgradePicks();

        // 3. Enchant Tab
        _enchant.Show(forge.EnchantCards, forge.Enchantments);
        ShowEnchantPicks();

        // 4. Ascend Unit Tab
        _ascendTab.TooltipText = forge.Ascension.TabTooltip;
        _ascend.Show(forge.Ascension);
        ShowAscendPicks();
    }

    private void PickUpgradeCard(RunCardId runCardId)
    {
        _state.Selection.PickUpgradeCard(runCardId);
        ShowUpgradePicks();
    }

    private void PickEnchantCard(RunCardId runCardId)
    {
        _state.Selection.PickEnchantCard(runCardId);
        ShowEnchantPicks();
    }

    private void PickEnchantment(EnchantmentDefId enchantment)
    {
        _state.Selection.PickEnchantment(enchantment);
        ShowEnchantPicks();
    }

    private void PickAscendTribute(ForgeAscensionTributeKind tribute)
    {
        _state.Selection.PickAscendTribute(tribute);
        ShowAscendPicks();
    }

    private void PickAscendTarget(RunCardId runCardId)
    {
        _state.Selection.PickAscendTarget(runCardId);
        ShowAscendPicks();
    }

    private void PickAscendSacrifice(ForgeSacrifice key)
    {
        _state.Selection.PickAscendSacrifice(key);
        ShowAscendPicks();
    }

    private void ShowUpgradePicks() =>
        _upgrade.ShowPicks(_state.Selection, ForgeConfirmMapper.Upgrade(_state.Shown, _state.Selection));

    private void ShowEnchantPicks() =>
        _enchant.ShowPicks(_state.Selection, ForgeConfirmMapper.Enchant(_state.Shown, _state.Selection));

    private void ShowAscendPicks() =>
        _ascend.ShowPicks(_state.Selection, ForgeConfirmMapper.Ascend(_state.Shown, _state.Selection));

    // The confirm buttons are enabled only once their picks are made, so a confirmation without them is a wiring bug.
    private void ApplyUpgrade() => _signals.UpgradeCard(
        _state.Selection.UpgradeCard ?? throw new InvalidOperationException("The forge confirmed an upgrade with no card picked."));

    private void ApplyEnchant() => _signals.EnchantCard(
        _state.Selection.EnchantCard ?? throw new InvalidOperationException("The forge confirmed an enchantment with no card picked."),
        _state.Selection.Enchantment ?? throw new InvalidOperationException("The forge confirmed an enchantment with none picked."));

    private void ApplyAscend()
    {
        ForgeAscensionTributeKind tribute = _state.Selection.AscendTribute
            ?? throw new InvalidOperationException("The forge confirmed an ascension with no tribute picked.");
        RunCardId target = _state.Selection.AscendTarget
            ?? throw new InvalidOperationException("The forge confirmed an ascension with no target unit picked.");
        ForgeAscendOfferModel offer = _state.Shown.Ascension.OfferFor(tribute);
        _signals.AscendCard(target, offer.PaymentWith(_state.Selection.AscendSacrifice));
    }
}
