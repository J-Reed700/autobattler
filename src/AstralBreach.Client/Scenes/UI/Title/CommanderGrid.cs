using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The title's commander picker: a heading over a grid of the commanders' cards, three to a row.</summary>
internal sealed class CommanderGrid
{
    private readonly ArtLibrary _art;
    private readonly GridContainer _grid;
    private readonly Action<CommanderDefId> _select;
    private readonly List<CommanderCard> _cards = [];

    /// <summary>
    /// Builds the picker, with no cards yet, into the title's <paramref name="page"/>. A card's select button calls
    /// <paramref name="select"/> with its commander.
    /// </summary>
    public CommanderGrid(ArtLibrary art, VBoxContainer page, Action<CommanderDefId> select)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(select);
        _select = select;

        // Commander Selection Header & 3x2 Grid
        var sectionLbl = new Label
        {
            Text = "SELECT YOUR COMMANDER",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(sectionLbl, AstralPalette.TextDim, fontSize: 10);
        page.AddChild(sectionLbl);

        _grid = new GridContainer
        {
            Columns = 3,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        _grid.AddThemeConstantOverride("h_separation", 12);
        _grid.AddThemeConstantOverride("v_separation", 12);
        page.AddChild(_grid);
    }

    /// <summary>Replaces the grid's cards with <paramref name="cards"/>, in order, and lights <paramref name="selected"/>'s.</summary>
    public void Show(IReadOnlyList<CommanderCardModel> cards, CommanderDefId selected)
    {
        ArgumentNullException.ThrowIfNull(cards);
        NodeChildren.Clear(_grid);
        _cards.Clear();
        foreach (CommanderCardModel model in cards)
        {
            var card = new CommanderCard(_art, model, _select);
            _grid.AddChild(card.Panel);
            _cards.Add(card);
        }

        ShowSelected(selected);
    }

    /// <summary>Lights <paramref name="selected"/>'s card and unlights the others.</summary>
    public void ShowSelected(CommanderDefId selected)
    {
        foreach (CommanderCard card in _cards)
        {
            card.ShowSelected(card.Id == selected);
        }
    }

    /// <summary>Refreshes every commander card's portrait cosmetics.</summary>
    public void RefreshCosmetics(IContentCatalog catalog, HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(cosmetics);
        foreach (CommanderCard card in _cards)
        {
            card.ShowCosmetics(CommanderCosmeticLook.From(cosmetics, card.Id, catalog));
        }
    }
}
