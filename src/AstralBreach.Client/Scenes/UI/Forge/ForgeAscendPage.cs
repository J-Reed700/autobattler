using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// The Ascend Unit tab's page: Step 1's Forge tribute selector, Step 2's list of ascendable Unit cards priced
/// under the selected tribute, Step 3's dynamic sacrifice picker (or Salvage/Blood Tithe ledger), and the confirm bar.
/// </summary>
internal sealed class ForgeAscendPage
{
    private readonly ArtLibrary _art;
    private readonly ForgeAscendCallbacks _callbacks;
    private readonly HBoxContainer _tributesRow;
    private readonly Label _tributeHeader;
    private readonly Label _step3Header;
    private readonly VBoxContainer _targetsList;
    private readonly VBoxContainer _sacrificeList;
    private readonly ForgePicks<ForgeAscensionTributeKind> _tributePicks = new();
    private readonly ForgePicks<RunCardId> _targetPicks = new();
    private readonly ForgePicks<ForgeSacrifice> _sacrificePicks = new();
    private readonly ForgeConfirmBar _confirm;
    private ForgeAscensionModel? _shown;
    private ForgeAscensionTributeKind? _renderedTribute;
    private RunCardId? _renderedSacrificesForTarget;

    public ForgeAscendPage(
        ArtLibrary art,
        Control workspace,
        SegmentedTabs<ForgeTab> tabs,
        ForgeAscendCallbacks callbacks)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(workspace);
        ArgumentNullException.ThrowIfNull(tabs);
        ArgumentNullException.ThrowIfNull(callbacks);
        _callbacks = callbacks;

        var col = new VBoxContainer();
        col.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        col.AddThemeConstantOverride("separation", 10);
        workspace.AddChild(col);
        tabs.AddPage(ForgeTab.Ascend, col);

        (_tributeHeader, _tributesRow) = AddTributeSelector(col);

        var splitRow = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        splitRow.AddThemeConstantOverride("separation", 20);
        col.AddChild(splitRow);

        (_, _targetsList) = AddList(splitRow, ForgeAscensionText.TargetStepHeader);
        (_step3Header, _sacrificeList) = AddList(splitRow, ForgeAscensionText.DefaultSacrificeStepHeader);

        _confirm = new ForgeConfirmBar(col, string.Empty, ForgeAscensionText.AscendButtonLabel, callbacks.Apply);
    }

    public void Show(ForgeAscensionModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        _shown = model;
        _renderedTribute = null;
        _renderedSacrificesForTarget = null;
        NodeChildren.Clear(_tributesRow);
        NodeChildren.Clear(_targetsList);
        NodeChildren.Clear(_sacrificeList);
        _tributePicks.Clear();
        _targetPicks.Clear();
        _sacrificePicks.Clear();

        _tributeHeader.Text = model.TributeStepHeader;
        for (int i = 0; i < model.Offers.Count; i++)
        {
            ForgeAscendOfferModel offer = model.Offers[i];
            (PanelContainer card, Button select) = ForgeAscendTributeCard.Build(offer, i + 1, _callbacks.PickTribute);
            _tributesRow.AddChild(card);
            _tributePicks.Add(offer.Tribute, card, select);
        }
    }

    public void ShowPicks(ForgeSelection selection, ForgeConfirmModel confirm)
    {
        ArgumentNullException.ThrowIfNull(selection);
        _ = _shown ?? throw new InvalidOperationException("Picks were shown before the ascend page showed any offer.");
        if (selection.AscendTribute != _renderedTribute)
        {
            RebuildForTribute(selection.AscendTribute, selection.AscendTarget);
        }
        else if (selection.AscendTarget != _renderedSacrificesForTarget)
        {
            RebuildStep3(FindOffer(selection.AscendTribute), selection.AscendTarget);
        }

        _tributePicks.Show(key => key == selection.AscendTribute);
        _targetPicks.Show(key => key == selection.AscendTarget);
        _sacrificePicks.Show(key => key == selection.AscendSacrifice);
        _confirm.Show(confirm);
    }

    private void RebuildForTribute(ForgeAscensionTributeKind? tribute, RunCardId? selectedTarget)
    {
        _renderedTribute = tribute;
        NodeChildren.Clear(_targetsList);
        _targetPicks.Clear();

        ForgeAscendOfferModel? offer = FindOffer(tribute);
        if (offer is null)
        {
            _step3Header.Text = ForgeAscensionText.DefaultSacrificeStepHeader;
            RebuildStep3(offer: null, selectedTarget: null);
            return;
        }

        _step3Header.Text = offer.SacrificeStepHeader;
        if (offer.Choices.Targets.Count == 0)
        {
            AddNote(_targetsList, ForgeAscensionText.NoUnitToAscend);
        }

        foreach (ForgeAscendTargetModel target in offer.Choices.Targets)
        {
            (PanelContainer panel, Button select) = ForgeAscendTargetRow.Build(_art, target, _callbacks.PickTarget);
            _targetsList.AddChild(panel);
            _targetPicks.Add(target.Card.RunCardId, panel, select);
        }

        RebuildStep3(offer, selectedTarget);
    }

    private void RebuildStep3(ForgeAscendOfferModel? offer, RunCardId? selectedTarget)
    {
        _renderedSacrificesForTarget = selectedTarget;
        NodeChildren.Clear(_sacrificeList);
        _sacrificePicks.Clear();
        if (offer is null)
        {
            return;
        }

        ForgeAscendTargetModel? target = selectedTarget is { } id ? offer.TargetFor(id) : null;

        if (!offer.RequiresSacrificePick)
        {
            AddLedgerPanel(_sacrificeList, offer.LedgerFor(target));
            return;
        }

        IReadOnlyList<ForgeAscendSacrificeRowModel> rows = offer.SacrificesFor(target);
        if (rows.Count == 0)
        {
            bool awaitingTarget = offer.Sacrifice == ForgeSacrificeKind.Card && target is null;
            AddNote(_sacrificeList, awaitingTarget ? ForgeAscensionText.PickUnitForSacrifices : ForgeAscensionText.NoEligibleSacrifice);
            return;
        }

        foreach (ForgeAscendSacrificeRowModel row in rows)
        {
            (PanelContainer panel, Button select) = ForgeAscendSacrificeRow.Build(_art, row, _callbacks.PickSacrifice);
            _sacrificeList.AddChild(panel);
            _sacrificePicks.Add(row.Key, panel, select);
        }
    }

    /// <summary>The offer for the tribute picked, or none while no tribute is picked.</summary>
    private ForgeAscendOfferModel? FindOffer(ForgeAscensionTributeKind? tribute) =>
        tribute is { } kind ? (_shown ?? throw new InvalidOperationException("A tribute is picked before the ascend page shows any offer.")).OfferFor(kind) : null;

    private static (Label Header, HBoxContainer Row) AddTributeSelector(VBoxContainer parent)
    {
        var section = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        section.AddThemeConstantOverride("separation", 6);
        parent.AddChild(section);

        var header = new Label();
        AstralUiKit.StyleEyebrowLabel(header, AstralPalette.AccentBrass, 10);
        section.AddChild(header);

        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 10);
        section.AddChild(row);
        return (header, row);
    }

    private static (Label Header, VBoxContainer List) AddList(HBoxContainer splitRow, string step)
    {
        var side = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        side.AddThemeConstantOverride("separation", 8);
        splitRow.AddChild(side);

        var header = new Label { Text = step };
        AstralUiKit.StyleEyebrowLabel(header, AstralPalette.TextSecondary, 10);
        side.AddChild(header);

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        side.AddChild(scroll);

        var list = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        list.AddThemeConstantOverride("separation", 8);
        scroll.AddChild(list);
        return (header, list);
    }

    private static void AddLedgerPanel(VBoxContainer parent, string text)
    {
        var tray = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        tray.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, 3));
        parent.AddChild(tray);

        var pad = new MarginContainer();
        pad.AddThemeConstantOverride("margin_left", 14);
        pad.AddThemeConstantOverride("margin_right", 14);
        pad.AddThemeConstantOverride("margin_top", 12);
        pad.AddThemeConstantOverride("margin_bottom", 12);
        tray.AddChild(pad);

        var lbl = new Label { Text = text, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleMonoLabel(lbl, 12, AstralPalette.TextPrimary);
        pad.AddChild(lbl);
    }

    private static void AddNote(VBoxContainer parent, string text)
    {
        var note = new Label { Text = text, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleBodyLabel(note, 13, AstralPalette.TextMuted);
        parent.AddChild(note);
    }
}
