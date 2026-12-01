using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The Chassis Purge's deck picker under the market's offers: a scrolling grid of the deck's cards, and CANCEL.</summary>
internal sealed class PurgeDeckPicker
{
    private readonly ArtLibrary _art;
    private readonly PanelContainer _panel;
    private readonly GridContainer _grid;
    private readonly Action<int> _pick;

    /// <summary>Adds the picker, shut, to the market's <paramref name="body"/>.</summary>
    public PurgeDeckPicker(ArtLibrary art, VBoxContainer body, Action cancel, Action<int> pick)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(cancel);
        ArgumentNullException.ThrowIfNull(pick);
        _pick = pick;

        // Inline Scrollable Deck Picker for Card Purge
        _panel = new PanelContainer
        {
            Visible = false,
            CustomMinimumSize = new Vector2(0f, 260f)
        };
        _panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, 3));
        body.AddChild(_panel);

        var pickerMargin = new MarginContainer();
        pickerMargin.AddThemeConstantOverride("margin_left", 16);
        pickerMargin.AddThemeConstantOverride("margin_right", 16);
        pickerMargin.AddThemeConstantOverride("margin_top", 12);
        pickerMargin.AddThemeConstantOverride("margin_bottom", 12);
        _panel.AddChild(pickerMargin);

        var pickerCol = new VBoxContainer();
        pickerCol.AddThemeConstantOverride("separation", 10);
        pickerMargin.AddChild(pickerCol);

        pickerCol.AddChild(HeaderRow(cancel));
        _grid = AddDeckGrid(pickerCol);
    }

    public void Show(IReadOnlyList<PurgeDeckCardModel> deck)
    {
        ArgumentNullException.ThrowIfNull(deck);
        NodeChildren.Clear(_grid);
        foreach (PurgeDeckCardModel card in deck)
        {
            _grid.AddChild(DeckCard(card));
        }
    }

    public void ShowOpen(bool open) => _panel.Visible = open;

    private static HBoxContainer HeaderRow(Action cancel)
    {
        var pickerHdrRow = new HBoxContainer();

        var pickerTitle = new Label
        {
            Text = "SELECT A CARD TO PERMANENTLY PURGE",
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(pickerTitle, AstralPalette.EnemyAccent, 11);
        pickerHdrRow.AddChild(pickerTitle);

        Button cancelPickerBtn = AstralUiKit.CreateSecondaryButton("CANCEL", minHeight: 30f, fontSize: 11);
        cancelPickerBtn.CustomMinimumSize = new Vector2(96f, 30f);
        cancelPickerBtn.Pressed += cancel;
        pickerHdrRow.AddChild(cancelPickerBtn);
        return pickerHdrRow;
    }

    private static GridContainer AddDeckGrid(VBoxContainer pickerCol)
    {
        var pickerScroll = new ScrollContainer
        {
            CustomMinimumSize = new Vector2(0f, 200f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        pickerCol.AddChild(pickerScroll);

        var grid = new GridContainer
        {
            Columns = 4,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        grid.AddThemeConstantOverride("h_separation", 8);
        grid.AddThemeConstantOverride("v_separation", 8);
        pickerScroll.AddChild(grid);
        return grid;
    }

    private Button DeckCard(PurgeDeckCardModel card)
    {
        Button btn = AstralUiKit.CreateSecondaryButton(card.Label, minHeight: 70f, fontSize: 12);
        btn.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        btn.TooltipText = card.Tooltip;
        if (card.Portrait is UnitDefId deployUnitId)
        {
            Texture2D? icon = _art.GetUnitPortrait(deployUnitId);
            if (icon is not null)
            {
                btn.Icon = icon;
                btn.ExpandIcon = true;
            }
        }

        int runCardId = card.RunCardId;
        btn.Pressed += () => _pick(runCardId);
        return btn;
    }
}
