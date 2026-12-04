using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>The relics recovered: a header with the count, over a sideways-scrolling row of relic cards.</summary>
internal sealed class RunEndRelicShelf
{
    // The width a relic's card keeps on the sideways-scrolling shelf, where it would otherwise shrink to nothing.
    private const float CardWidth = 300f;

    private readonly ArtLibrary _art;
    private readonly Label _relicsCountLabel;
    private readonly HBoxContainer _relicsRow;

    /// <summary>Builds the shelf into <paramref name="rootCol"/>, empty until shown.</summary>
    public RunEndRelicShelf(ArtLibrary art, VBoxContainer rootCol)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(rootCol);
        _art = art;

        // Relics Recovered Strip
        var relicsBox = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        relicsBox.AddThemeConstantOverride("separation", 8);
        rootCol.AddChild(relicsBox);

        var relicsHdrRow = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        relicsHdrRow.AddThemeConstantOverride("separation", 10);
        relicsBox.AddChild(relicsHdrRow);

        var relicsHdr = new Label { Text = "RELICS RECOVERED" };
        AstralUiKit.StyleMonoLabel(relicsHdr, 10, AstralPalette.TextDim, bold: true, letterSpacing: 2);
        relicsHdrRow.AddChild(relicsHdr);

        _relicsCountLabel = new Label { Text = "0 TOTAL" };
        AstralUiKit.StyleMonoLabel(_relicsCountLabel, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        relicsHdrRow.AddChild(_relicsCountLabel);

        var relicsScroll = new ScrollContainer
        {
            CustomMinimumSize = new Vector2(0f, RelicCard.Height + 12f),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Auto,
            VerticalScrollMode = ScrollContainer.ScrollMode.Disabled
        };
        relicsBox.AddChild(relicsScroll);

        _relicsRow = new HBoxContainer();
        _relicsRow.AddThemeConstantOverride("separation", 10);
        relicsScroll.AddChild(_relicsRow);
    }

    /// <summary>Shows <paramref name="relics"/>: a card for each, or an empty tray when there are none.</summary>
    public void Show(RunEndRelicsModel relics)
    {
        ArgumentNullException.ThrowIfNull(relics);
        _relicsCountLabel.Text = relics.Count;
        NodeChildren.Clear(_relicsRow);
        if (relics.Relics.Count == 0)
        {
            _relicsRow.AddChild(EmptyTray());
            return;
        }

        foreach (RelicCardModel relic in relics.Relics)
        {
            PanelContainer card = RelicCard.Build(_art, relic);
            card.CustomMinimumSize = new Vector2(CardWidth, RelicCard.Height);
            _relicsRow.AddChild(card);
        }
    }

    private static PanelContainer EmptyTray()
    {
        var emptyTray = new PanelContainer
        {
            CustomMinimumSize = new Vector2(320f, 78f)
        };
        emptyTray.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));

        var emptyMargin = new MarginContainer();
        emptyMargin.AddThemeConstantOverride("margin_left", 16);
        emptyMargin.AddThemeConstantOverride("margin_right", 16);
        emptyMargin.AddThemeConstantOverride("margin_top", 12);
        emptyMargin.AddThemeConstantOverride("margin_bottom", 12);
        emptyTray.AddChild(emptyMargin);

        var noneLbl = new Label
        {
            Text = "No relics recovered during this expedition.",
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleBodyLabel(noneLbl, 13, AstralPalette.TextMuted);
        emptyMargin.AddChild(noneLbl);
        return emptyTray;
    }
}
