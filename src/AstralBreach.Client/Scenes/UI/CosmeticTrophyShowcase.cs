using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// The Hero cosmetic a run just awarded, shown as the commander wears it, with a button that asks to put it on or take
/// it off. Whether it is worn, and what its button asks for, it reads from <see cref="WardrobeShelf"/> as the wardrobes
/// do. Hidden while there is no trophy to show.
/// </summary>
public sealed partial class CosmeticTrophyShowcase : VBoxContainer
{
    private readonly string _headerLabel;
    private HeroCosmeticDefinition? _trophy;
    private CommanderDefId _commanderId;

    /// <summary>Builds a showcase captioned <paramref name="headerLabel"/> above its trophy, hidden until it has one.</summary>
    public CosmeticTrophyShowcase(string headerLabel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(headerLabel);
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
    public void ShowTrophy(CosmeticDefId? trophyId, CommanderDefId commanderId, IContentCatalog catalog, HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _trophy = trophyId is { } id ? catalog.GetCosmetic(id) : null;
        _commanderId = commanderId;
        RefreshHeroCosmetics(cosmetics);
    }

    /// <summary>Redraws the trophy as the commander now wears it.</summary>
    public void RefreshHeroCosmetics(HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        NodeChildren.Clear(this);

        Visible = _trophy is not null;
        if (_trophy is null)
        {
            return;
        }

        HeroCosmeticDefinition trophy = _trophy;
        CosmeticDefId? worn = cosmetics.EquippedFor(_commanderId).TryGetValue(trophy.Slot, out CosmeticDefId id) ? id : null;
        WardrobeWear wear = WardrobeShelf.Wear(trophy, cosmetics, worn);
        AddChild(AstralUiKit.BuildCosmeticDropShowcase(
            cosmetic: trophy,
            isEquipped: wear == WardrobeWear.Worn,
            headerLabel: _headerLabel,
            onToggleEquip: () => EquipCosmeticRequested?.Invoke(_commanderId, trophy.Slot, WardrobeShelf.Request(trophy, wear))));
    }
}
