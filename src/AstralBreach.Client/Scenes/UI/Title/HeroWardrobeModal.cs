using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// The hero wardrobe: who is being dressed, a side-by-side live 3D/2D commander preview, and a shelf of trophy cards
/// for each cosmetic slot. It shows cosmetics, supports hover try-on, and offers to equip unlocked ones.
/// </summary>
internal sealed class HeroWardrobeModal
{
    private readonly ArtLibrary _art;
    private readonly TitleModal _modal;
    private readonly Label _subtitle;
    private readonly HBoxContainer _bodyRow;
    private readonly VBoxContainer _shelves;
    private readonly Action<CosmeticSlot, CosmeticDefId?> _dress;
    private HeroWardrobePreview? _preview;

    /// <summary>
    /// Builds the wardrobe, closed and empty, over <paramref name="title"/>. EQUIP calls <paramref name="dress"/> with
    /// its cosmetic's slot and the cosmetic, UNEQUIP with the slot and null.
    /// </summary>
    public HeroWardrobeModal(ArtLibrary art, Control title, Action<CosmeticSlot, CosmeticDefId?> dress)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(dress);
        _art = art;
        _dress = dress;
        _modal = new TitleModal(
            title,
            new TitleModalLook("HeroWardrobeOverlay", 52, 1080.0f, 600.0f, AstralPalette.EclipseViolet, AstralPalette.EclipseViolet, 12),
            "STRICTLY COSMETIC TROPHIES (0 STATS)",
            "HERO WARDROBE");
        VBoxContainer column = _modal.Column;

        _subtitle = new Label();
        AstralUiKit.StyleBodyLabel(_subtitle, 12, AstralPalette.TextSecondary);
        column.AddChild(_subtitle);
        column.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.EclipseViolet, 0.45f));

        _bodyRow = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        _bodyRow.AddThemeConstantOverride("separation", 14);
        column.AddChild(_bodyRow);

        _shelves = AddShelvesScroll(_bodyRow);
    }

    /// <summary>Whether the wardrobe is open over the title.</summary>
    public bool IsOpen => _modal.IsOpen;

    /// <summary>Opens the wardrobe over the title and activates its 3D preview.</summary>
    public void Open()
    {
        _preview?.SetActive(true);
        _modal.Open();
    }

    /// <summary>Closes the wardrobe and pauses its 3D preview.</summary>
    public void Close()
    {
        _preview?.PreviewCosmetic(null, unlocked: false);
        _preview?.SetActive(false);
        _modal.Close();
    }

    /// <summary>Redraws the wardrobe's subtitle, live preview, and shelves from <paramref name="wardrobe"/>.</summary>
    public void Show(HeroWardrobeModel wardrobe, IContentCatalog catalog, HeroCosmeticsSnapshot owned)
    {
        ArgumentNullException.ThrowIfNull(wardrobe);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(owned);
        HeroWardrobePreview preview = EnsurePreview(catalog);
        preview.ShowCommander(
            catalog.GetCommander(wardrobe.Commander),
            CommanderCosmeticLook.From(owned, wardrobe.Commander, catalog),
            catalog);
        preview.SetActive(IsOpen);

        NodeChildren.Clear(_shelves);
        _subtitle.Text = wardrobe.Subtitle;
        foreach (WardrobeSlotModel slot in wardrobe.Slots)
        {
            AddShelf(slot, catalog, owned);
        }
    }

    private HeroWardrobePreview EnsurePreview(IContentCatalog catalog)
    {
        if (_preview is not null)
        {
            return _preview;
        }

        _preview = new HeroWardrobePreview(_art, catalog) { Name = "WardrobePreview" };
        _bodyRow.AddChild(_preview);
        _bodyRow.MoveChild(_preview, 0);
        return _preview;
    }

    private void AddShelf(WardrobeSlotModel slot, IContentCatalog catalog, HeroCosmeticsSnapshot owned)
    {
        var hdr = new Label { Text = slot.Heading };
        AstralUiKit.StyleMonoLabel(hdr, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        _shelves.AddChild(hdr);

        var grid = new GridContainer { Columns = 2, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        grid.AddThemeConstantOverride("h_separation", 8);
        grid.AddThemeConstantOverride("v_separation", 8);
        _shelves.AddChild(grid);

        foreach (CosmeticCardModel cosmetic in slot.Cosmetics)
        {
            CosmeticCard.Add(
                grid,
                cosmetic,
                request => _dress(cosmetic.Look.Slot, request),
                (id, entered) => OnCardHover(catalog, owned, id, entered));
        }
    }

    private void OnCardHover(IContentCatalog catalog, HeroCosmeticsSnapshot owned, CosmeticDefId id, bool entered)
    {
        if (entered)
        {
            _preview?.PreviewCosmetic(catalog.GetCosmetic(id), owned.IsUnlocked(id));
        }
        else
        {
            _preview?.PreviewCosmetic(null, unlocked: false);
        }
    }

    private static VBoxContainer AddShelvesScroll(HBoxContainer bodyRow)
    {
        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        bodyRow.AddChild(scroll);

        var shelves = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        shelves.AddThemeConstantOverride("separation", 10);
        scroll.AddChild(shelves);
        return shelves;
    }
}
