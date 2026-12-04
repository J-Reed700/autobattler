using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>
/// The REPLICATE CARD tab's page: every deck card in a scrolling grid three wide, or a line saying the deck is empty.
/// </summary>
internal sealed class ArmoryReplicatePage
{
    private readonly Action<RunCardId> _replicate;
    private readonly Label _empty;
    private readonly GridContainer _grid;

    /// <summary>
    /// Adds the page to <paramref name="workspace"/> as the REPLICATE CARD tab's. A card's REPLICATE calls
    /// <paramref name="replicate"/> with the card's run card id.
    /// </summary>
    public ArmoryReplicatePage(Control workspace, SegmentedTabs<ArmoryTab> tabs, Action<RunCardId> replicate)
    {
        ArgumentNullException.ThrowIfNull(replicate);
        _replicate = replicate;
        (VBoxContainer page, _empty) = ArmoryTabPage.Create(
            workspace,
            tabs,
            ArmoryTab.ReplicateCard,
            "SELECT A SCHEMATIC IN YOUR DECK TO REPLICATE",
            "Your deck contains no schematics to replicate.");

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        page.AddChild(scroll);

        _grid = new GridContainer
        {
            Columns = 3,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        _grid.AddThemeConstantOverride("h_separation", 12);
        _grid.AddThemeConstantOverride("v_separation", 12);
        scroll.AddChild(_grid);
    }

    /// <summary>Replaces the deck cards on show with <paramref name="replicate"/>'s.</summary>
    public void Show(ArmoryReplicateModel replicate)
    {
        ArgumentNullException.ThrowIfNull(replicate);
        NodeChildren.Clear(_grid);
        _empty.Visible = replicate.Deck.Count == 0;
        foreach (ArmoryDeckCardModel card in replicate.Deck)
        {
            _grid.AddChild(ArmoryReplicateTile.Build(card, replicate.Enabled, () => _replicate(card.RunCardId)));
        }
    }
}
