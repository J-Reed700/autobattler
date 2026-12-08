namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What the forge can do to a deck card: what its upgrade would make it (null once it can take none), whether an
/// enchantment can be bound to it, and whether it is a Unit card whose permanent starting tier can still ascend.
/// </summary>
public sealed record RunCardForgeSnapshot(CardUpgradeSnapshot? Upgrade, bool CanTakeEnchantment, bool CanAscend);
