using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A card in the run's deck: its content, what it costs to play now, what its upgrade would make it (null once it can
/// take none), and its upgrade level, enchantment and gear.
/// </summary>
public sealed record RunCardSnapshot(
    int RunCardId,
    CardDefinition Definition,
    EnergyCostSnapshot Cost,
    CardUpgradeSnapshot? Upgrade,
    int UpgradeLevel,
    CardEnchantmentDefinition? Enchantment,
    IReadOnlyList<ItemDefId> EquippedItemIds);
