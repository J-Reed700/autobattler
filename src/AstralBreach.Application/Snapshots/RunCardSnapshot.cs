using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A card in the run's deck: its content, what it costs to play now, what the forge can do to it, and its upgrade
/// level, enchantment and gear.
/// </summary>
public sealed record RunCardSnapshot(
    int RunCardId,
    CardDefinition Definition,
    EnergyCostSnapshot Cost,
    RunCardForgeSnapshot Forge,
    int UpgradeLevel,
    CardEnchantmentDefinition? Enchantment,
    IReadOnlyList<ItemDefId> EquippedItemIds);
