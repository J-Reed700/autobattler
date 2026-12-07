using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// The Ascend Unit tab's page: Step 1's 3-option Forge tribute selector, Step 2's list of ascendable Unit cards priced
/// under the selected tribute, Step 3's dynamic sacrifice picker (or Salvage/Blood Tithe ledger), and the confirm bar.
/// </summary>
internal sealed class ForgeAscendPage
{
    private readonly ArtLibrary _art;
    private readonly ForgeAscendCallbacks _callbacks;
    private readonly HBoxContainer _tributesRow;
    private readonly Label _step3Header;
    private readonly VBoxContainer _targetsList;
    private readonly VBoxContainer _sacrificeList;
    private readonly ForgePicks<ForgeAscensionTributeKind> _tributePicks = new();
    private readonly ForgePicks<RunCardId> _targetPicks = new();
    private readonly ForgePicks<ForgeAscendSacrificeKey> _sacrificePicks = new();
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

        _tributesRow = AddTributeSelector(col);

        var splitRow = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        splitRow.AddThemeConstantOverride("separation", 20);
        col.AddChild(splitRow);

        (_, _targetsList) = AddList(splitRow, "STEP 2: PICK A UNIT CARD TO ASCEND");
        (_step3Header, _sacrificeList) = AddList(splitRow, "STEP 3: CHOOSE TRIBUTE SACRIFICE");

        _confirm = new ForgeConfirmBar(col, string.Empty, ForgeAscensionText.AscendButtonLabel, callbacks.Apply);
    }

    public void Show(ForgeAscensionModel? model)
    {
        _shown = model;
        _renderedTribute = null;
        _renderedSacrificesForTarget = null;
        NodeChildren.Clear(_tributesRow);
        NodeChildren.Clear(_targetsList);
        NodeChildren.Clear(_sacrificeList);
        _tributePicks.Clear();
        _targetPicks.Clear();
        _sacrificePicks.Clear();

        if (model is null)
        {
            return;
        }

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
        if (_shown is not null && selection.AscendTribute != _renderedTribute)
        {
            RebuildForTribute(selection.AscendTribute, selection.AscendTarget);
        }
        else if (_shown is not null && selection.AscendTarget != _renderedSacrificesForTarget)
        {
            RebuildStep3(FindOffer(selection.AscendTribute), selection.AscendTarget);
        }

        _tributePicks.Show(selection.AscendTribute);
        _targetPicks.Show(selection.AscendTarget);
        _sacrificePicks.Show(selection.AscendSacrifice);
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
            _step3Header.Text = "STEP 3: CHOOSE TRIBUTE SACRIFICE";
            RebuildStep3(offer: null, selectedTarget: null);
            return;
        }

        _step3Header.Text = offer.SacrificeStepHeader;
        if (offer.Choices.Targets.Count == 0)
        {
            AddNote(_targetsList, "Every Unit card in your deck is already at ★★★ Apex.");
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

        ForgeAscendTargetModel? target = selectedTarget is { } id
            ? offer.Choices.Targets.FirstOrDefault(t => t.Card.RunCardId == id)
            : null;

        if (!offer.RequiresSacrificePick)
        {
            AddLedgerPanel(_sacrificeList, target?.Options.LedgerNote ?? offer.Choices.SharedSacrifices.DefaultLedgerNote);
            return;
        }

        IReadOnlyList<ForgeAscendSacrificeRowModel> rows = offer.Choices.SharedSacrifices.Items.Count > 0
            ? offer.Choices.SharedSacrifices.Items
            : target?.Options.CardSacrifices ?? [];

        if (rows.Count == 0)
        {
            string empty = selectedTarget is null && offer.Choices.SharedSacrifices.Items.Count == 0
                ? "Pick a Unit card in Step 2 to view eligible sacrifices."
                : "No eligible sacrifice available for this tribute.";
            AddNote(_sacrificeList, empty);
            return;
        }

        foreach (ForgeAscendSacrificeRowModel row in rows)
        {
            (PanelContainer panel, Button select) = ForgeAscendSacrificeRow.Build(_art, row, _callbacks.PickSacrifice);
            _sacrificeList.AddChild(panel);
            _sacrificePicks.Add(row.Key, panel, select);
        }
    }

    private ForgeAscendOfferModel? FindOffer(ForgeAscensionTributeKind? tribute) =>
        _shown is not null && tribute is { } kind
            ? _shown.Offers.FirstOrDefault(o => o.Tribute == kind)
            : null;

    private static HBoxContainer AddTributeSelector(VBoxContainer parent)
    {
        var section = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        section.AddThemeConstantOverride("separation", 6);
        parent.AddChild(section);

        var header = new Label { Text = "STEP 1: PICK 1 OF 3 FORGE TRIBUTE OPTIONS" };
        AstralUiKit.StyleEyebrowLabel(header, AstralPalette.AccentBrass, 10);
        section.AddChild(header);

        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 10);
        section.AddChild(row);
        return row;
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
