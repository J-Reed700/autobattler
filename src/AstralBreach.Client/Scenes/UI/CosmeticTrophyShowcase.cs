using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Hero cosmetics a run or victory awarded, shown as the commander wears them, with buttons that ask to put them on
/// or take them off. Hidden while there are no trophies to show.
/// </summary>
public sealed partial class CosmeticTrophyShowcase : VBoxContainer
{
    private readonly ArtLibrary _art;
    private readonly string _headerLabel;
    private IReadOnlyList<HeroCosmeticDefinition> _trophies = [];
    private CommanderDefinition? _commander;
    private IContentCatalog? _catalog;

    /// <summary>Builds a showcase captioned <paramref name="headerLabel"/> above its trophies, hidden until given one.</summary>
    public CosmeticTrophyShowcase(ArtLibrary art, string headerLabel)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentException.ThrowIfNullOrWhiteSpace(headerLabel);
        _art = art;
        _headerLabel = headerLabel;
        SizeFlagsHorizontal = SizeFlags.ExpandFill;
        MouseFilter = MouseFilterEnum.Pass;
        Visible = false;
        AddThemeConstantOverride("separation", 8);
    }

    /// <summary>Asks to dress the commander in the trophy, or (with null) to take it off, in the trophy's slot.</summary>
    public event Action<CommanderDefId, CosmeticSlot, CosmeticDefId?>? EquipCosmeticRequested;

    /// <summary>
    /// Shows the trophy <paramref name="trophyId"/> names as <paramref name="commanderId"/> wears it; hides the showcase
    /// when there is no trophy.
    /// </summary>
    public void ShowTrophy(CosmeticDefId? trophyId, CommanderDefId commanderId, IContentCatalog catalog, HeroCosmeticsSnapshot cosmetics) =>
        ShowTrophies(trophyId is { } id ? [id] : [], commanderId, catalog, cosmetics);

    /// <summary>Shows all <paramref name="trophyIds"/> as <paramref name="commanderId"/> wears them; hides when empty.</summary>
    public void ShowTrophies(
        IReadOnlyList<CosmeticDefId> trophyIds,
        CommanderDefId commanderId,
        IContentCatalog catalog,
        HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(trophyIds);
        ArgumentNullException.ThrowIfNull(catalog);
        _trophies = [.. trophyIds.Select(catalog.GetCosmetic)];
        _commander = catalog.GetCommander(commanderId);
        _catalog = catalog;
        RefreshHeroCosmetics(cosmetics);
    }

    /// <summary>Redraws the trophies as the commander now wears them.</summary>
    public void RefreshHeroCosmetics(HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        NodeChildren.Clear(this);

        Visible = _trophies.Count > 0 && _commander is not null && _catalog is not null;
        if (!Visible)
        {
            return;
        }

        CommanderDefinition commander = _commander!;
        IContentCatalog catalog = _catalog!;
        foreach (HeroCosmeticDefinition trophy in _trophies)
        {
            CosmeticDefId? worn = cosmetics.EquippedFor(commander.Id).TryGetValue(trophy.Slot, out CosmeticDefId id) ? id : null;
            WardrobeWear wear = WardrobeShelf.Wear(trophy, cosmetics, worn);
            var model = new CosmeticDropShowcaseModel(trophy, commander, cosmetics, catalog, _headerLabel);
            AddChild(AstralUiKit.BuildCosmeticDropShowcase(
                _art,
                model,
                () => EquipCosmeticRequested?.Invoke(commander.Id, trophy.Slot, WardrobeShelf.Request(trophy, wear))));
        }
    }
}
