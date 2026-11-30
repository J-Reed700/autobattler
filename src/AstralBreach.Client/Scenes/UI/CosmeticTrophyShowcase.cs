using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// The Hero cosmetic a run just awarded, shown as the commander wears it, with a button that asks to put it on or take
/// it off. Hidden while there is no trophy to show.
/// </summary>
public sealed partial class CosmeticTrophyShowcase : VBoxContainer
{
    private HeroCosmeticDefinition? _trophy;
    private CommanderDefId _commanderId;

    public CosmeticTrophyShowcase()
    {
        SizeFlagsHorizontal = SizeFlags.ExpandFill;
        MouseFilter = MouseFilterEnum.Pass;
        Visible = false;
        AddThemeConstantOverride("separation", 8);
    }

    /// <summary>The caption above the trophy.</summary>
    public string HeaderLabel { get; set; } = string.Empty;

    /// <summary>Asks to dress the commander in the trophy, or (with null) to take it off, in the trophy's slot.</summary>
    public event Action<CommanderDefId, CosmeticSlot, CosmeticDefId?>? EquipCosmeticRequested;

    /// <summary>
    /// Shows the trophy <paramref name="trophyId"/> names as <paramref name="commanderId"/> wears it; hides the showcase
    /// when there is no trophy.
    /// </summary>
    public void ShowTrophy(CosmeticDefId? trophyId, CommanderDefId commanderId, IContentCatalog catalog, HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _trophy = trophyId is { } id ? catalog.Cosmetics[id] : null;
        _commanderId = commanderId;
        RefreshHeroCosmetics(cosmetics);
    }

    /// <summary>Redraws the trophy as the commander now wears it.</summary>
    public void RefreshHeroCosmetics(HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        foreach (Node child in GetChildren())
        {
            RemoveChild(child);
            child.QueueFree();
        }

        Visible = _trophy is not null;
        if (_trophy is null)
        {
            return;
        }

        HeroCosmeticDefinition trophy = _trophy;
        bool isEquipped = cosmetics.EquippedFor(_commanderId).TryGetValue(trophy.Slot, out CosmeticDefId worn) && worn == trophy.Id;
        AddChild(AstralUiKit.BuildCosmeticDropShowcase(
            cosmetic: trophy,
            isEquipped: isEquipped,
            headerLabel: HeaderLabel,
            onToggleEquip: () => EquipCosmeticRequested?.Invoke(_commanderId, trophy.Slot, isEquipped ? null : trophy.Id)));
    }
}
