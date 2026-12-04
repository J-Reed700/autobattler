using AstralBreach.Domain.Content;

namespace AstralBreach.Application.Snapshots;

/// <summary>How the run has built up a deck card: its upgrade level, the enchantment bound to it, and its gear.</summary>
public sealed record RunCardLoadoutSnapshot(int UpgradeLevel, CardEnchantmentDefinition? Enchantment, RunCardGearSnapshot Gear);
