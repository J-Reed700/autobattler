using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// The hero wardrobe: who is being dressed, then a shelf of trophy cards for each cosmetic slot. It shows cosmetics
/// and offers to equip them; it never unlocks one.
/// </summary>
internal sealed class HeroWardrobeModal
{
    private readonly TitleModal _modal;
    private readonly Label _subtitle;
    private readonly VBoxContainer _shelves;
    private readonly Action<CosmeticSlot, CosmeticDefId?> _dress;

    /// <summary>
    /// Builds the wardrobe, closed and empty, over <paramref name="title"/>. EQUIP calls <paramref name="dress"/> with
    /// its cosmetic's slot and the cosmetic, UNEQUIP with the slot and null.
    /// </summary>
    public HeroWardrobeModal(Control title, Action<CosmeticSlot, CosmeticDefId?> dress)
    {
        ArgumentNullException.ThrowIfNull(dress);
        _dress = dress;
        _modal = new TitleModal(
            title,
            new TitleModalLook("HeroWardrobeOverlay", 52, 560.0f, AstralPalette.EclipseViolet, AstralPalette.EclipseViolet, 12),
            "STRICTLY COSMETIC TROPHIES (0 STATS)",
            "HERO WARDROBE");
        VBoxContainer column = _modal.Column;

        _subtitle = new Label
        {
            Text = "Elite & Boss trophy drops unlock permanently across runs."
        };
        AstralUiKit.StyleBodyLabel(_subtitle, 12, AstralPalette.TextSecondary);
        column.AddChild(_subtitle);

        column.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.EclipseViolet, 0.45f));

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        column.AddChild(scroll);

        _shelves = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _shelves.AddThemeConstantOverride("separation", 10);
        scroll.AddChild(_shelves);
    }

    /// <summary>Whether the wardrobe is open over the title.</summary>
    public bool IsOpen => _modal.IsOpen;

    /// <summary>Opens the wardrobe over the title.</summary>
    public void Open() => _modal.Open();

    /// <summary>Closes the wardrobe.</summary>
    public void Close() => _modal.Close();

    /// <summary>Redraws the wardrobe's subtitle and shelves from <paramref name="wardrobe"/>.</summary>
    public void Show(HeroWardrobeModel wardrobe)
    {
        ArgumentNullException.ThrowIfNull(wardrobe);
        NodeChildren.Clear(_shelves);
        _subtitle.Text = wardrobe.Subtitle;
        foreach (WardrobeSlotModel slot in wardrobe.Slots)
        {
            AddShelf(slot);
        }
    }

    private void AddShelf(WardrobeSlotModel slot)
    {
        var hdr = new Label { Text = slot.Heading };
        AstralUiKit.StyleMonoLabel(hdr, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        _shelves.AddChild(hdr);

        var grid = new GridContainer { Columns = 2, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        grid.AddThemeConstantOverride("h_separation", 8);
        grid.AddThemeConstantOverride("v_separation", 8);
        _shelves.AddChild(grid);

        foreach (WardrobeCosmeticModel cosmetic in slot.Cosmetics)
        {
            WardrobeCosmeticCard.AddTo(grid, cosmetic, _dress);
        }
    }
}
